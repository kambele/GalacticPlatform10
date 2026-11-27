using System.Data;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using ApiLayerApp.ModelView;
using Dapper;

namespace ApiLayerApp.Services
{
	public class PayloadService : IPayloadService
	{
		private readonly IDbConnection _db;
		private readonly IRoutingService _routingService;
		private readonly IDeliveryService _deliveryService;
		private readonly INotificationService _notificationService;
		private readonly IAmlService _amlService;
		private readonly ILogger<PayloadService> _logger;

		public PayloadService(
			IDbConnection db,
			IRoutingService routingService,
			IDeliveryService deliveryService,
			INotificationService notificationService,
			IAmlService amlService,
			ILogger<PayloadService> logger)
		{
			_db = db;
			_routingService = routingService;
			_deliveryService = deliveryService;
			_notificationService = notificationService;
			_amlService = amlService;
			_logger = logger;
		}

		public async Task<IngestResult> IngestAsync(
			PaymentIngestDto dto,
			HttpContext context,
			CancellationToken cancellationToken = default)
		{
			var correlationId = Guid.NewGuid().ToString("N");
			var traceId = context.TraceIdentifier;

			var authenticatedProviderEndpointId = TryGetLong(context.Items, "AuthenticatedProviderEndpointId");
			var authenticatedProviderId = TryGetGuid(context.Items, "AuthenticatedProviderId");
			var authenticatedProviderEndpointCode = TryGetString(context.Items, "AuthenticatedProviderEndpointCode");

			if (!authenticatedProviderEndpointId.HasValue || !authenticatedProviderId.HasValue)
			{
				return Reject("Authenticated provider endpoint context is missing.", correlationId);
			}

			if (dto == null)
				return Reject("Invalid payload format.", correlationId);

			if (string.IsNullOrWhiteSpace(dto.EventId))
				return Reject("Missing eventId.", correlationId);

			if (string.IsNullOrWhiteSpace(dto.AccountIdentifier))
				return Reject("Missing accountIdentifier.", correlationId);

			var rawBody = JsonSerializer.Serialize(dto);
			var payloadBytes = Encoding.UTF8.GetBytes(rawBody);
			var payloadHash = ComputeSha256Base64(payloadBytes);
			var payloadSize = payloadBytes.Length;
			var systemEventId = await GenerateUniqueSystemEventIdAsync(cancellationToken);

			var headersJson = JsonSerializer.Serialize(
				context.Request.Headers.ToDictionary(h => h.Key, h => h.Value.ToString())
			);

			var normalizedEventType = NormalizeIncomingEventType(dto.EventType);

			Guid? paymentEventTypeId = null;
			if (!string.IsNullOrWhiteSpace(normalizedEventType))
			{
				paymentEventTypeId = await _db.QueryFirstOrDefaultAsync<Guid?>(
					new CommandDefinition(@"
SELECT TOP 1
    pet.id
FROM payment_event_types pet
WHERE (
        pet.code = @EventType
        OR pet.reference = @EventType
        OR pet.name = @EventType
      )
  AND ISNULL(pet.is_deleted, 0) = 0
  AND ISNULL(pet.is_active, 1) = 1
ORDER BY pet.id
", new
					{
						EventType = normalizedEventType
					}, cancellationToken: cancellationToken));
			}

			if (!paymentEventTypeId.HasValue)
			{
				return Reject($"Unknown eventType '{dto.EventType}'.", correlationId);
			}

			// Lookup: client account
			var clientAccount = await _db.QueryFirstOrDefaultAsync<ClientAccountLookup>(
				new CommandDefinition(@"
SELECT TOP 1
    ca.id AS ClientAccountId,
    ca.client AS ClientId,
    ca.financial_provider AS FinancialProviderId,
    ca.account_identifier AS AccountIdentifier,
    ca.account_name AS AccountName,
    ca.curreny_code AS CurrencyCode
FROM client_accounts ca
WHERE ca.account_identifier = @AccountIdentifier
  AND ISNULL(ca.is_deleted, 0) = 0
  AND ISNULL(ca.is_active, 1) = 1
ORDER BY ca.id DESC
", new
				{
					AccountIdentifier = dto.AccountIdentifier
				}, cancellationToken: cancellationToken));

			// Lookup: currency id
			long? currencyId = null;
			if (!string.IsNullOrWhiteSpace(dto.Transaction?.Currency))
			{
				currencyId = await _db.QueryFirstOrDefaultAsync<long?>(
					new CommandDefinition(@"
SELECT TOP 1
    c.id
FROM currencies c
WHERE c.code = @Code
  AND ISNULL(c.is_deleted, 0) = 0
  AND ISNULL(c.is_active, 1) = 1
ORDER BY c.id DESC
", new
					{
						Code = dto.Transaction.Currency
					}, cancellationToken: cancellationToken));
			}

			// Fallback currency lookup from client account currency code if transaction currency not resolved
			if (!currencyId.HasValue && !string.IsNullOrWhiteSpace(clientAccount?.CurrencyCode))
			{
				currencyId = await _db.QueryFirstOrDefaultAsync<long?>(
					new CommandDefinition(@"
SELECT TOP 1
    c.id
FROM currencies c
WHERE c.code = @Code
  AND ISNULL(c.is_deleted, 0) = 0
  AND ISNULL(c.is_active, 1) = 1
ORDER BY c.id DESC
", new
					{
						Code = clientAccount.CurrencyCode
					}, cancellationToken: cancellationToken));
			}

			// Lookup: payment channel
			Guid? paymentChannelId = null;
			if (!string.IsNullOrWhiteSpace(dto.Metadata?.Channel))
			{
				paymentChannelId = await _db.QueryFirstOrDefaultAsync<Guid?>(
					new CommandDefinition(@"
SELECT TOP 1
    pc.id
FROM payment_channels pc
WHERE (
        pc.channel_code = @Channel
        OR pc.reference = @Channel
        OR pc.channel_name = @Channel
      )
  AND ISNULL(pc.is_deleted, 0) = 0
  AND ISNULL(pc.is_active, 1) = 1
  AND (
        pc.financial_provider = @ProviderId
        OR pc.financial_provider IS NULL
      )
ORDER BY
    CASE WHEN pc.financial_provider = @ProviderId THEN 0 ELSE 1 END,
    pc.id DESC
", new
					{
						Channel = dto.Metadata.Channel,
						ProviderId = authenticatedProviderId.Value
					}, cancellationToken: cancellationToken));
			}

			var duplicateId = await _db.ExecuteScalarAsync<long?>(
				new CommandDefinition(@"
SELECT TOP 1
    rn.id
FROM raw_notifications rn
WHERE rn.provider = @ProviderId
  AND rn.provider_event_id = @ProviderEventId
  AND ISNULL(rn.is_deleted, 0) = 0
ORDER BY rn.id DESC
", new
				{
					ProviderId = authenticatedProviderId.Value,
					ProviderEventId = dto.EventId
				}, cancellationToken: cancellationToken));

			var isDuplicate = duplicateId.HasValue;

			var rawId = await _db.ExecuteScalarAsync<long>(
				new CommandDefinition(@"
INSERT INTO raw_notifications (
    provider_endpoint,
    received_at,
    http_method,
    content_type,
    source_ip,
    headers,
    payload_body,
    payload_hash,
    payload_size_bytes,
    signature_valid,
    signature_error,
    ip_validation_passed,
    schema_validation_passed,
    correlation_id,
    trace_id,
    provider_event_id,
    external_reference,
    institution_reference,
    amount,
    currency,
    event_date,
    processing_status,
    validation_status,
    error_message,
    is_duplicate,
    duplicate_of,
    created_at,
    description,
    provider
)
VALUES (
    @ProviderEndpoint,
    GETDATE(),
    @HttpMethod,
    @ContentType,
    @SourceIp,
    @Headers,
    @PayloadBody,
    @PayloadHash,
    @PayloadSizeBytes,
    1,
    '',
    1,
    1,
    @CorrelationId,
    @TraceId,
    @ProviderEventId,
    @ExternalReference,
    @InstitutionReference,
    @Amount,
    @Currency,
    @EventDate,
    @ProcessingStatus,
    @ValidationStatus,
    @ErrorMessage,
    @IsDuplicate,
    @DuplicateOf,
    GETDATE(),
    @Description,
    @ProviderId
);
SELECT CAST(SCOPE_IDENTITY() AS BIGINT);
", new
				{
					// provider_endpoint is now a UNIQUEIDENTIFIER in the database, while
					// the authenticated endpoint context still exposes the numeric
					// provider_endpoints.id. Until a GUID endpoint key is introduced in
					// the auth pipeline, keep the column null and preserve the endpoint
					// code in the description/audit trail.
					ProviderEndpoint = (Guid?)null,
					HttpMethod = context.Request.Method,
					ContentType = context.Request.ContentType ?? "application/json",
					SourceIp = context.Connection.RemoteIpAddress?.ToString(),
					Headers = headersJson,
					PayloadBody = rawBody,
					PayloadHash = payloadHash,
					PayloadSizeBytes = payloadSize,
					CorrelationId = correlationId,
					TraceId = traceId,
					ProviderEventId = dto.EventId,
					ExternalReference = dto.Transaction?.ExternalReference,
					InstitutionReference = dto.Transaction?.Reference,
					Amount = dto.Transaction?.Amount,
					Currency = dto.Transaction?.Currency,
					EventDate = dto.Transaction?.PaymentDate,
					ProcessingStatus = isDuplicate ? "DUPLICATE" : "RECEIVED",
					ValidationStatus = "VALID",
					ErrorMessage = string.Empty,
					IsDuplicate = isDuplicate,
					DuplicateOf = duplicateId,
					Description = $"Ingested for accountIdentifier={dto.AccountIdentifier}; providerEndpoint={authenticatedProviderEndpointCode}",
					ProviderId = authenticatedProviderId.Value
				}, cancellationToken: cancellationToken));

			if (isDuplicate)
			{
				return new IngestResult
				{
					Status = "DUPLICATE",
					Message = "Event already processed",
					CorrelationId = correlationId,
					RawId = rawId,
					EventId = dto.EventId,
					AccountIdentifier = dto.AccountIdentifier,
					ClientAccountId = clientAccount?.ClientAccountId
				};
			}

			var paymentEventId = await _db.ExecuteScalarAsync<long>(
				new CommandDefinition(@"
INSERT INTO payment_events (
    event_id,
    raw_notification,
    provider_event_id,
    channel,
    event_type,
    amount,
    currency,
    currency_id,
    client_account,
    payment_channel,
    value_date,
    posted_at,
    external_reference,
    institution_reference,
    narration,
    payer_name,
    payer_account_masked,
    payer_bank_code,
    payee_name,
    payee_account_masked,
    risk_score,
    risk_flags,
    status,
    status_reason,
    route_status,
    delivery_status,
    is_reversed,
    reversal_reference,
    is_reconciled,
    correlation_id,
    trace_id,
    created_at,
    updated_at,
    description,
    provider,
    client
)
VALUES (
    @EventId,
    @RawNotification,
    @ProviderEventId,
    @Channel,
    @EventType,
    @Amount,
    @Currency,
    @CurrencyId,
    @ClientAccountId,
    @PaymentChannelId,
    @ValueDate,
    @PostedAt,
    @ExternalReference,
    @InstitutionReference,
    @Narration,
    @PayerName,
    @PayerAccountMasked,
    @PayerBankCode,
    @PayeeName,
    @PayeeAccountMasked,
    0,
    '',
    @Status,
    '',
    'PENDING',
    'PENDING',
    0,
    '',
    0,
    @CorrelationId,
    @TraceId,
    GETDATE(),
    GETDATE(),
    @Description,
    @ProviderId,
    @ClientId
);
SELECT CAST(SCOPE_IDENTITY() AS BIGINT);
", new
				{
					EventId = systemEventId,
					RawNotification = rawId,
					ProviderEventId = dto.EventId,
					Channel = dto.Metadata?.Channel,
					EventType = paymentEventTypeId.Value,
					Amount = dto.Transaction?.Amount,
					Currency = dto.Transaction?.Currency,
					CurrencyId = currencyId,
					ClientAccountId = clientAccount?.ClientAccountId,
					PaymentChannelId = paymentChannelId,
					ValueDate = dto.Transaction?.PaymentDate,
					PostedAt = dto.Transaction?.PaymentDate,
					ExternalReference = dto.Transaction?.ExternalReference,
					InstitutionReference = dto.Transaction?.Reference,
					Narration = dto.Metadata?.Remarks,
					PayerName = dto.Payer?.Name,
					PayerAccountMasked = MaskAccount(dto.Payer?.AccountNumber),
					PayerBankCode = dto.Payer?.Bank ?? dto.Metadata?.BranchCode,
					PayeeName = clientAccount?.AccountName ?? dto.AccountIdentifier,
					PayeeAccountMasked = MaskAccount(dto.AccountIdentifier),
					Status = dto.Transaction?.Status ?? "RECEIVED",
					CorrelationId = correlationId,
					TraceId = traceId,
					Description = BuildPaymentEventDescription(
						dto.AccountIdentifier,
						clientAccount?.ClientAccountId,
						currencyId,
						paymentChannelId,
						authenticatedProviderEndpointCode),
					ProviderId = authenticatedProviderId.Value,
					ClientId = clientAccount?.ClientId
				}, cancellationToken: cancellationToken));

			var amlResult = await _amlService.ProcessPaymentEventAsync(
				paymentEventId,
				"ON_PAYMENT_INGESTED",
				null,
				null,
				cancellationToken);

			_logger.LogInformation(
				"AML processing finished after ingest. PaymentEventId: {PaymentEventId}, Status: {Status}, Message: {Message}, RiskScore: {RiskScore}, RiskRating: {RiskRating}, ScreeningRequestCount: {ScreeningRequestCount}, MatchCount: {MatchCount}, AlertCount: {AlertCount}, CaseCount: {CaseCount}, ShouldBlock: {ShouldBlock}",
				paymentEventId,
				amlResult.Status,
				amlResult.Message,
				amlResult.RiskScore,
				amlResult.RiskRating,
				amlResult.ScreeningRequestCount,
				amlResult.MatchCount,
				amlResult.AlertCount,
				amlResult.CaseCount,
				amlResult.ShouldBlockProcessing);

			await _db.ExecuteAsync(
				new CommandDefinition(@"
UPDATE raw_notifications
SET processing_status = 'PROCESSED'
WHERE id = @Id
", new { Id = rawId }, cancellationToken: cancellationToken));

			if (amlResult.ShouldBlockProcessing)
			{
				return new IngestResult
				{
					Status = "AML_REVIEW",
					Message = amlResult.Message,
					CorrelationId = correlationId,
					RawId = rawId,
					PaymentEventId = paymentEventId,
					EventId = systemEventId,
					AccountIdentifier = dto.AccountIdentifier,
					ClientAccountId = clientAccount?.ClientAccountId,
					Aml = amlResult
				};
			}

			var ingestNotificationResult = await _notificationService.ProcessPaymentEventAsync(
				paymentEventId,
				"ON_PAYMENT_INGESTED",
				null,
				null,
				cancellationToken);

			LogNotificationResult("INGESTED", paymentEventId, ingestNotificationResult);

			var routingResult = await _routingService.RouteEventAsync(
				paymentEventId: paymentEventId,
				accountIdentifier: dto.AccountIdentifier,
				providerEndpointId: authenticatedProviderEndpointId,
				paymentChannelId: paymentChannelId,
				currencyId: currencyId,
				cancellationToken: cancellationToken);

			if (string.Equals(routingResult.Status, "ROUTED", StringComparison.OrdinalIgnoreCase))
			{
				var routedNotificationResult = await _notificationService.ProcessPaymentEventAsync(
					paymentEventId,
					"ON_PAYMENT_ROUTED",
					routingResult.RouteId,
					null,
					cancellationToken);

				LogNotificationResult("ROUTED", paymentEventId, routedNotificationResult);
			}

			DeliveryResult? deliveryResult = null;

			if (string.Equals(routingResult.Status, "ROUTED", StringComparison.OrdinalIgnoreCase))
			{
				deliveryResult = await _deliveryService.DeliverEventAsync(
					paymentEventId,
					cancellationToken);
			}

			return new IngestResult
			{
				Status = "ACCEPTED",
				Message = "Payment notification received",
				CorrelationId = correlationId,
				RawId = rawId,
				PaymentEventId = paymentEventId,
				EventId = systemEventId,
				AccountIdentifier = dto.AccountIdentifier,
				ClientAccountId = clientAccount?.ClientAccountId,
				Aml = amlResult,
				Routing = routingResult,
				Delivery = deliveryResult
			};
		}

		private static long? TryGetLong(IDictionary<object, object?> items, string key)
		{
			if (!items.TryGetValue(key, out var value) || value == null)
				return null;

			return value switch
			{
				long l => l,
				int i => i,
				short s => s,
				decimal d => (long)d,
				string str when long.TryParse(str, out var parsed) => parsed,
				_ => null
			};
		}

		private static Guid? TryGetGuid(IDictionary<object, object?> items, string key)
		{
			if (!items.TryGetValue(key, out var value) || value == null)
				return null;

			return value switch
			{
				Guid g => g,
				string str when Guid.TryParse(str, out var parsed) => parsed,
				_ => null
			};
		}

		private static string? TryGetString(IDictionary<object, object?> items, string key)
		{
			if (!items.TryGetValue(key, out var value) || value == null)
				return null;

			return value.ToString();
		}

		private static string ComputeSha256Base64(byte[] data)
		{
			using var sha = SHA256.Create();
			return Convert.ToBase64String(sha.ComputeHash(data));
		}

		private async Task<string> GenerateUniqueSystemEventIdAsync(CancellationToken cancellationToken)
		{
			for (var attempt = 0; attempt < 10; attempt++)
			{
				var candidate = BuildSystemEventIdCandidate();
				var exists = await _db.ExecuteScalarAsync<int>(
					new CommandDefinition(@"
SELECT COUNT(1)
FROM payment_events
WHERE event_id = @EventId
  AND ISNULL(is_deleted, 0) = 0
", new
					{
						EventId = candidate
					}, cancellationToken: cancellationToken));

				if (exists == 0)
				{
					return candidate;
				}
			}

			throw new InvalidOperationException("Could not generate a unique system payment event reference.");
		}

		private static string BuildSystemEventIdCandidate()
		{
			var timestamp = DateTime.UtcNow.ToString("yyyyMMddHHmmssfff");
			var randomBuffer = new byte[4];
			RandomNumberGenerator.Fill(randomBuffer);
			var randomValue = BitConverter.ToUInt32(randomBuffer, 0) % 1679616U;
			var suffix = ToBase36(randomValue).PadLeft(4, '0');
			return $"PE{timestamp}{suffix}";
		}

		private static string ToBase36(uint value)
		{
			const string alphabet = "0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZ";

			if (value == 0)
			{
				return "0";
			}

			var chars = new Stack<char>();
			while (value > 0)
			{
				chars.Push(alphabet[(int)(value % 36)]);
				value /= 36;
			}

			return new string(chars.ToArray());
		}

		private static string NormalizeIncomingEventType(string? eventType)
		{
			var value = (eventType ?? string.Empty).Trim().ToUpperInvariant();

			return value switch
			{
				"PAYMENT_RECEIVED" => "CREDIT",
				"PAYMENT_SENT" => "DEBIT",
				"DEPOSIT" => "CREDIT",
				"WITHDRAWAL" => "DEBIT",
				_ => value
			};
		}

		private static string? MaskAccount(string? accountNumber)
		{
			if (string.IsNullOrWhiteSpace(accountNumber))
				return null;

			var trimmed = accountNumber.Trim();
			if (trimmed.Length <= 4)
				return new string('*', trimmed.Length);

			return new string('*', trimmed.Length - 4) + trimmed[^4..];
		}

		private static string BuildPaymentEventDescription(
			string? accountIdentifier,
			Guid? clientAccountId,
			long? currencyId,
			Guid? paymentChannelId,
			string? providerEndpointCode)
		{
			return string.Join("; ", new[]
			{
				$"accountIdentifier={accountIdentifier}",
				$"clientAccountId={clientAccountId}",
				$"currencyId={currencyId}",
				$"paymentChannelId={paymentChannelId}",
				$"providerEndpointCode={providerEndpointCode}"
			});
		}

		private void LogNotificationResult(
			string stage,
			long paymentEventId,
			NotificationProcessingResult result)
		{
			_logger.LogInformation(
				"Notification post-processing finished. Stage: {Stage}, PaymentEventId: {PaymentEventId}, Status: {Status}, Message: {Message}, MatchedRuleCount: {MatchedRuleCount}, DeliveryCount: {DeliveryCount}, SentCount: {SentCount}, FailedCount: {FailedCount}",
				stage,
				paymentEventId,
				result.Status,
				result.Message,
				result.MatchedRuleCount,
				result.DeliveryCount,
				result.SentCount,
				result.FailedCount);
		}

		private static IngestResult Reject(string message, string correlationId)
		{
			return new IngestResult
			{
				Status = "REJECTED",
				Message = message,
				CorrelationId = correlationId
			};
		}

		private sealed class ClientAccountLookup
		{
			public Guid ClientAccountId { get; set; }
			public Guid? ClientId { get; set; }
			public Guid? FinancialProviderId { get; set; }
			public string? AccountIdentifier { get; set; }
			public string? AccountName { get; set; }
			public string? CurrencyCode { get; set; }
		}
	}
}
