using System.Data;
using System.Net.Http.Headers;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using ApiLayerApp.ModelView;
using ApiLayerApp.Services.Logging;
using Dapper;
using Microsoft.Extensions.Logging;

namespace ApiLayerApp.Services
{
	public class DeliveryService : IDeliveryService
	{
		private const string EndpointTypeDirectApi = "DIRECT_API";
		private const string EndpointTypeL3Relay = "L3_RELAY";
		private const string EndpointTypeInternalApi = "INTERNAL_API";
		private const string EndpointTypeWebhook = "WEBHOOK";
		private const string EndpointTypeSftp = "SFTP";
		private const string EndpointTypeQueue = "QUEUE";
		private const string L3RelayRelativePath = "api/v1/relay";

		private readonly IDbConnection _db;
		private readonly IHttpClientFactory _httpClientFactory;
		private readonly IPayloadRendererService _payloadRendererService;
		private readonly ILogger<DeliveryService> _logger;
		private readonly ICommissionService _commissionService;
		private readonly INotificationService _notificationService;
		private readonly IAmlService _amlService;

		public DeliveryService(
			IDbConnection db,
			IHttpClientFactory httpClientFactory,
			IPayloadRendererService payloadRendererService,
			ILogger<DeliveryService> logger,
			ICommissionService commissionService,
			INotificationService notificationService,
			IAmlService amlService)
		{
			_db = db;
			_httpClientFactory = httpClientFactory;
			_payloadRendererService = payloadRendererService;
			_logger = logger;
			_commissionService = commissionService;
			_notificationService = notificationService;
			_amlService = amlService;
		}

		public async Task<DeliveryResult> DeliverEventAsync(
			long paymentEventId,
			CancellationToken cancellationToken = default)
		{
			var paymentEvent = await _db.QueryFirstOrDefaultAsync<PaymentEventDeliveryContext>(
				new CommandDefinition(@"
SELECT TOP 1
    pe.id AS Id,
    pe.event_id AS EventId,
    pe.provider_event_id AS ProviderEventId,
    pe.event_type AS EventType,
    pe.amount AS Amount,
    pe.currency AS Currency,
    pe.value_date AS ValueDate,
    pe.posted_at AS PostedAt,
    pe.external_reference AS ExternalReference,
    pe.institution_reference AS InstitutionReference,
    pe.narration AS Narration,
    pe.payer_name AS PayerName,
    pe.payer_account_masked AS PayerAccountMasked,
    pe.payer_bank_code AS PayerBankCode,
    pe.payee_name AS PayeeName,
    pe.payee_account_masked AS PayeeAccountMasked,
    pe.status AS Status,
    pe.status_reason AS StatusReason,
    pe.route_status AS RouteStatus,
    pe.delivery_status AS DeliveryStatus,
    pe.correlation_id AS CorrelationId,
    pe.trace_id AS TraceId,
    pe.client AS Client,
    pe.provider AS Provider
FROM payment_events pe
WHERE pe.id = @Id
", new { Id = paymentEventId }, cancellationToken: cancellationToken));

			if (paymentEvent == null)
			{
				return new DeliveryResult
				{
					Status = "FAILED",
					Message = "Payment event not found.",
					PaymentEventId = paymentEventId
				};
			}

			var route = await _db.QueryFirstOrDefaultAsync<EventRouteDeliveryContext>(
				new CommandDefinition(@"
SELECT TOP 1
    er.id AS Id,
    er.payment_event AS PaymentEvent,
    er.client_endpoint AS ClientEndpoint,
    er.client AS Client,
    er.route_mode AS RouteMode,
    er.route_status AS RouteStatus,
    er.is_selected AS IsSelected
FROM event_routes er
WHERE er.payment_event = @PaymentEvent
  AND ISNULL(er.is_selected, 0) = 1
ORDER BY er.id DESC
", new { PaymentEvent = paymentEventId }, cancellationToken: cancellationToken));

			if (route == null)
			{
				await UpdatePaymentDeliveryStatus(paymentEventId, "FAILED", "No selected route found.", cancellationToken);

				return new DeliveryResult
				{
					Status = "FAILED",
					Message = "No selected route found for payment event.",
					PaymentEventId = paymentEventId
				};
			}

			var endpoint = await _db.QueryFirstOrDefaultAsync<ClientEndpointDeliveryContext>(
				new CommandDefinition(@"
SELECT TOP 1
    ce.id AS Id,
    ce.client AS Client,
    ce.code AS Code,
    ce.name AS Name,
    ce.endpoint_type AS EndpointType,
    ce.base_url AS BaseUrl,
    ce.path AS Path,
    ce.http_method AS HttpMethod,
    ce.content_type AS ContentType,
    ce.timeout_seconds AS TimeoutSeconds,
    ce.key_vault_item AS KeyVaultItem,
    ce.retry_policy AS RetryPolicy,
    ce.secure_channel AS SecureChannel
FROM client_endpoints ce
WHERE ce.id = @Id
  AND ISNULL(ce.is_deleted, 0) = 0
", new { Id = route.ClientEndpoint }, cancellationToken: cancellationToken));

			if (endpoint == null)
			{
				await UpdatePaymentDeliveryStatus(paymentEventId, "FAILED", "Client endpoint not found.", cancellationToken);

				return new DeliveryResult
				{
					Status = "FAILED",
					Message = "Client endpoint not found.",
					PaymentEventId = paymentEventId,
					RouteId = route.Id
				};
			}

			RetryPolicyContext? retryPolicy = null;

			if (endpoint.RetryPolicy.HasValue)
			{
				retryPolicy = await _db.QueryFirstOrDefaultAsync<RetryPolicyContext>(
					new CommandDefinition(@"
SELECT TOP 1 *
FROM retry_policies
WHERE id = @Id
  AND ISNULL(is_active, 0) = 1
", new { Id = endpoint.RetryPolicy.Value }, cancellationToken: cancellationToken));
			}

			SecureChannelContext? secureChannel = null;
			if (IsL3Relay(endpoint.EndpointType))
			{
				if (!endpoint.SecureChannel.HasValue)
				{
					await UpdatePaymentDeliveryStatus(paymentEventId, "FAILED", "Secure channel not configured for L3 relay endpoint.", cancellationToken);

					return new DeliveryResult
					{
						Status = "FAILED",
						Message = "Secure channel not configured for L3 relay endpoint.",
						PaymentEventId = paymentEventId,
						RouteId = route.Id,
						ClientEndpointId = endpoint.Id
					};
				}

				secureChannel = await _db.QueryFirstOrDefaultAsync<SecureChannelContext>(
					new CommandDefinition(@"
SELECT TOP 1
    sc.id AS Id,
    sc.name AS Name,
    sc.code AS Code,
    sc.base_url AS BaseUrl,
    sc.port AS Port,
    sc.transport_mode AS TransportMode,
    sc.status AS Status,
    sc.is_active AS IsActive
FROM secure_channels sc
WHERE sc.id = @Id
  AND ISNULL(sc.is_deleted, 0) = 0
", new { Id = endpoint.SecureChannel.Value }, cancellationToken: cancellationToken));

				if (secureChannel == null || !secureChannel.IsActive)
				{
					await UpdatePaymentDeliveryStatus(paymentEventId, "FAILED", "Secure channel is missing or inactive.", cancellationToken);

					return new DeliveryResult
					{
						Status = "FAILED",
						Message = "Secure channel is missing or inactive.",
						PaymentEventId = paymentEventId,
						RouteId = route.Id,
						ClientEndpointId = endpoint.Id
					};
				}
			}

			var rendered = await _payloadRendererService.RenderAsync(
				paymentEventId,
				endpoint.Id,
				cancellationToken);

			var payloadHash = ComputeSha256Base64(Encoding.UTF8.GetBytes(rendered.Body));
			var requestUrl = ResolveRequestUrl(endpoint, secureChannel);
			var requestMethod = ResolveRequestMethod(endpoint);
			var resolvedContentType = ResolveContentType(endpoint.ContentType, rendered.ContentType);
			var deliveryMode = ResolveDeliveryMode(route.RouteMode, endpoint.EndpointType);
			var attemptDescription = ResolveDeliveryDescription(endpoint.EndpointType);

			var client = _httpClientFactory.CreateClient("delivery");
			client.Timeout = TimeSpan.FromSeconds(endpoint.TimeoutSeconds ?? 30);

			var attemptNumber = await _db.ExecuteScalarAsync<int>(
				new CommandDefinition(@"
SELECT ISNULL(MAX(attempt_number), 0) + 1
FROM delivery_attempts
WHERE payment_event = @PaymentEvent
", new { PaymentEvent = paymentEventId }, cancellationToken: cancellationToken));

			using var request = new HttpRequestMessage(requestMethod, requestUrl);

			if (AllowsRequestBody(requestMethod.Method))
			{
				request.Content = BuildHttpContent(rendered.Body, resolvedContentType);
			}

			foreach (var header in rendered.Headers)
			{
				if (string.Equals(header.Key, "Content-Type", StringComparison.OrdinalIgnoreCase))
					continue;

				if (!request.Headers.TryAddWithoutValidation(header.Key, header.Value))
					request.Content?.Headers.TryAddWithoutValidation(header.Key, header.Value);
			}

			await ApplyRequestAuthenticationAsync(
				request,
				endpoint,
				secureChannel,
				cancellationToken);

			_logger.LogInformation(
				"ApiLayerApp delivery outbound request. PaymentEventId: {PaymentEventId}, RouteId: {RouteId}, ClientEndpointId: {ClientEndpointId}, EndpointType: {EndpointType}, DeliveryMode: {DeliveryMode}, Url: {Url}, Method: {Method}, ContentType: {ContentType}, HeaderCount: {HeaderCount}, BodyLength: {BodyLength}, Headers: {@Headers}, Body: {Body}",
				paymentEventId,
				route.Id,
				endpoint.Id,
				endpoint.EndpointType,
				deliveryMode,
				requestUrl,
				requestMethod.Method,
				request.Content?.Headers.ContentType?.ToString(),
				SerializeHeaders(request.Headers, request.Content?.Headers).Count,
				rendered.Body?.Length ?? 0,
				LogSanitizer.SanitizeHeaders(SerializeHeaders(request.Headers, request.Content?.Headers)),
				LogSanitizer.SummarizeBody(rendered.Body));

			var requestHeadersJson = JsonSerializer.Serialize(
				SerializeHeaders(request.Headers, request.Content?.Headers));

			string responseHeadersJson = string.Empty;
			string responseBody = string.Empty;
			object? responseObject = null;
			int? responseStatusCode = null;
			bool succeeded = false;
			string errorCode = string.Empty;
			string errorMessage = string.Empty;
			var startedAt = DateTime.UtcNow;
			var attemptedAt = startedAt;
			DateTime? nextRetryAt = null;

			try
			{
				using var response = await SendByEndpointTypeAsync(
					client,
					endpoint,
					request,
					cancellationToken);

				responseStatusCode = (int)response.StatusCode;

				responseHeadersJson = JsonSerializer.Serialize(
					SerializeHeaders(response.Headers, response.Content.Headers));

				responseBody = await response.Content.ReadAsStringAsync(cancellationToken);
				responseObject = NormalizeResponseBody(responseBody);

				_logger.LogInformation(
					"ApiLayerApp delivery outbound response. PaymentEventId: {PaymentEventId}, RouteId: {RouteId}, ClientEndpointId: {ClientEndpointId}, StatusCode: {StatusCode}, HeaderCount: {HeaderCount}, BodyLength: {BodyLength}, Headers: {@Headers}, Body: {Body}",
					paymentEventId,
					route.Id,
					endpoint.Id,
					responseStatusCode,
					SerializeHeaders(response.Headers, response.Content.Headers).Count,
					responseBody?.Length ?? 0,
					LogSanitizer.SanitizeHeaders(SerializeHeaders(response.Headers, response.Content.Headers)),
					LogSanitizer.SummarizeBody(responseBody));

				succeeded = response.IsSuccessStatusCode;

				if (!succeeded)
				{
					errorCode = $"HTTP_{responseStatusCode}";
					errorMessage = $"Endpoint returned HTTP {(int)response.StatusCode}.";
				}
			}
			catch (TaskCanceledException ex)
			{
				_logger.LogWarning(
					ex,
					"ApiLayerApp delivery timeout. PaymentEventId: {PaymentEventId}, RouteId: {RouteId}, ClientEndpointId: {ClientEndpointId}, Url: {Url}",
					paymentEventId,
					route.Id,
					endpoint.Id,
					requestUrl);

				succeeded = false;
				errorCode = "TIMEOUT";
				errorMessage = ex.Message;
			}
			catch (NotSupportedException ex)
			{
				_logger.LogWarning(
					ex,
					"ApiLayerApp delivery endpoint type not supported. PaymentEventId: {PaymentEventId}, RouteId: {RouteId}, ClientEndpointId: {ClientEndpointId}, EndpointType: {EndpointType}",
					paymentEventId,
					route.Id,
					endpoint.Id,
					endpoint.EndpointType);

				succeeded = false;
				errorCode = "ENDPOINT_TYPE_NOT_SUPPORTED";
				errorMessage = ex.Message;
			}
			catch (Exception ex)
			{
				_logger.LogError(
					ex,
					"ApiLayerApp delivery failed. PaymentEventId: {PaymentEventId}, RouteId: {RouteId}, ClientEndpointId: {ClientEndpointId}, Url: {Url}",
					paymentEventId,
					route.Id,
					endpoint.Id,
					requestUrl);

				succeeded = false;
				errorCode = "DELIVERY_ERROR";
				errorMessage = ex.Message;
			}

			var durationMs = (int)(DateTime.UtcNow - startedAt).TotalMilliseconds;

			var responseBodyHash = string.IsNullOrWhiteSpace(responseBody)
				? string.Empty
				: ComputeSha256Base64(Encoding.UTF8.GetBytes(responseBody));

			var retryEligible = !succeeded && IsRetryEligible(responseStatusCode, errorCode, retryPolicy);

			if (retryEligible)
				nextRetryAt = ComputeNextRetryAt(attemptNumber, retryPolicy);

			var deliveryAttemptId = await _db.ExecuteScalarAsync<long>(
				new CommandDefinition(@"
INSERT INTO delivery_attempts (
    payment_event,
    event_route,
    client_endpoint,
    attempt_number,
    delivery_mode,
    request_url,
    request_method,
    request_headers,
    request_body,
    request_body_hash,
    response_status_code,
    response_headers,
    response_body,
    response_body_hash,
    duration_ms,
    succeeded,
    error_code,
    error_message,
    retry_eligible,
    next_retry_at,
    correlation_id,
    trace_id,
    attempted_at,
    description,
    client,
    date_created
)
VALUES (
    @PaymentEvent,
    @EventRoute,
    @ClientEndpoint,
    @AttemptNumber,
    @DeliveryMode,
    @RequestUrl,
    @RequestMethod,
    @RequestHeaders,
    @RequestBody,
    @RequestBodyHash,
    @ResponseStatusCode,
    @ResponseHeaders,
    @ResponseBody,
    @ResponseBodyHash,
    @DurationMs,
    @Succeeded,
    @ErrorCode,
    @ErrorMessage,
    @RetryEligible,
    @NextRetryAt,
    @CorrelationId,
    @TraceId,
    @AttemptedAt,
    @Description,
    @Client,
    GETDATE()
);
SELECT CAST(SCOPE_IDENTITY() AS BIGINT);
", new
				{
					PaymentEvent = paymentEventId,
					EventRoute = route.Id,
					ClientEndpoint = endpoint.Id,
					AttemptNumber = attemptNumber,
					DeliveryMode = deliveryMode,
					RequestUrl = requestUrl,
					RequestMethod = requestMethod.Method,
					RequestHeaders = requestHeadersJson,
					RequestBody = rendered.Body,
					RequestBodyHash = payloadHash,
					ResponseStatusCode = responseStatusCode,
					ResponseHeaders = responseHeadersJson,
					ResponseBody = responseBody,
					ResponseBodyHash = responseBodyHash,
					DurationMs = durationMs,
					Succeeded = succeeded,
					ErrorCode = string.IsNullOrWhiteSpace(errorCode) ? null : errorCode,
					ErrorMessage = string.IsNullOrWhiteSpace(errorMessage) ? null : errorMessage,
					RetryEligible = retryEligible,
					NextRetryAt = nextRetryAt,
					CorrelationId = paymentEvent.CorrelationId,
					TraceId = paymentEvent.TraceId,
					AttemptedAt = attemptedAt,
					Description = attemptDescription,
					Client = route.Client ?? paymentEvent.Client
				}, cancellationToken: cancellationToken));

			var deliveryReference = $"DLV-{DateTime.UtcNow:yyyyMMdd}-{deliveryAttemptId:D6}";

			await SaveDeliveryReferenceAsync(
				deliveryAttemptId,
				deliveryReference,
				cancellationToken);

			if (succeeded)
			{
				await _db.ExecuteAsync(new CommandDefinition(@"
UPDATE payment_events
SET delivery_status = 'SUCCESS',
    status = 'DELIVERED',
    updated_at = GETDATE()
WHERE id = @Id
", new { Id = paymentEventId }, cancellationToken: cancellationToken));

				var commissionResult = await _commissionService.ProcessDeliveredPaymentEventAsync(
					paymentEventId,
					route.Id,
					deliveryAttemptId,
					cancellationToken);

				_logger.LogInformation(
					"Commission post-delivery processing finished. PaymentEventId: {PaymentEventId}, CommissionRunId: {CommissionRunId}, Status: {Status}, Message: {Message}, AppliedRuleCount: {AppliedRuleCount}, AllocationCount: {AllocationCount}",
					paymentEventId,
					commissionResult.CommissionRunId,
					commissionResult.Status,
					commissionResult.Message,
					commissionResult.AppliedRuleCount,
					commissionResult.AllocationCount);

				var amlResult = await _amlService.ProcessPaymentEventAsync(
					paymentEventId,
					"ON_PAYMENT_DELIVERED",
					route.Id,
					deliveryAttemptId,
					cancellationToken);

				_logger.LogInformation(
					"AML post-delivery processing finished. PaymentEventId: {PaymentEventId}, Status: {Status}, Message: {Message}, RiskScore: {RiskScore}, RiskRating: {RiskRating}, ScreeningRequestCount: {ScreeningRequestCount}, MatchCount: {MatchCount}, AlertCount: {AlertCount}, CaseCount: {CaseCount}, ShouldBlock: {ShouldBlock}",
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

				var deliveredNotificationResult = await _notificationService.ProcessPaymentEventAsync(
					paymentEventId,
					"ON_PAYMENT_DELIVERED",
					route.Id,
					deliveryAttemptId,
					cancellationToken);

				_logger.LogInformation(
					"Notification post-delivery processing finished. PaymentEventId: {PaymentEventId}, Status: {Status}, Message: {Message}, MatchedRuleCount: {MatchedRuleCount}, DeliveryCount: {DeliveryCount}, SentCount: {SentCount}, FailedCount: {FailedCount}",
					paymentEventId,
					deliveredNotificationResult.Status,
					deliveredNotificationResult.Message,
					deliveredNotificationResult.MatchedRuleCount,
					deliveredNotificationResult.DeliveryCount,
					deliveredNotificationResult.SentCount,
					deliveredNotificationResult.FailedCount);

				return new DeliveryResult
				{
					Status = "DELIVERED",
					Message = "Payment event delivered successfully.",
					PaymentEventId = paymentEventId,
					DeliveryAttemptId = deliveryAttemptId,
					DeliveryId = deliveryAttemptId,
					Reference = deliveryReference,
					RouteId = route.Id,
					ClientEndpointId = endpoint.Id,
					ResponseStatusCode = responseStatusCode,
					ResponseBody = responseObject,
					Aml = amlResult
				};
			}

			var maxAttempts = retryPolicy?.MaxAttempts ?? 0;
			var deadLetter = !retryEligible || (maxAttempts > 0 && attemptNumber >= maxAttempts);

			if (deadLetter)
			{
				await _db.ExecuteAsync(new CommandDefinition(@"
INSERT INTO dead_letter_events (
    payment_event,
    event_route,
    client_endpoint,
    failure_stage,
    reason,
    details,
    last_attempt_number,
    last_error_code,
    last_error_message,
    dead_lettered_at,
    is_resolved,
    client,
    note,
    date_created
)
VALUES (
    @PaymentEvent,
    @EventRoute,
    @ClientEndpoint,
    @FailureStage,
    @Reason,
    @Details,
    @LastAttemptNumber,
    @LastErrorCode,
    @LastErrorMessage,
    GETDATE(),
    0,
    @Client,
    @Note,
    GETDATE()
)
", new
				{
					PaymentEvent = paymentEventId,
					EventRoute = route.Id,
					ClientEndpoint = endpoint.Id,
					FailureStage = "DELIVERY",
					Reason = maxAttempts > 0 && attemptNumber >= maxAttempts
						? "MAX_RETRIES_EXCEEDED"
						: "DELIVERY_FAILED",
					Details = responseBody,
					LastAttemptNumber = attemptNumber,
					LastErrorCode = string.IsNullOrWhiteSpace(errorCode) ? null : errorCode,
					LastErrorMessage = string.IsNullOrWhiteSpace(errorMessage) ? null : errorMessage,
					Client = route.Client ?? paymentEvent.Client,
					Note = "Moved to dead letter by dynamic delivery engine"
				}, cancellationToken: cancellationToken));

				await _db.ExecuteAsync(new CommandDefinition(@"
UPDATE payment_events
SET delivery_status = 'DEAD_LETTER',
    status = 'FAILED',
    status_reason = @Reason,
    updated_at = GETDATE()
WHERE id = @Id
", new
				{
					Id = paymentEventId,
					Reason = string.IsNullOrWhiteSpace(errorMessage) ? "Delivery failed." : errorMessage
				}, cancellationToken: cancellationToken));

				var failedNotificationResult = await _notificationService.ProcessPaymentEventAsync(
					paymentEventId,
					"ON_PAYMENT_FAILED",
					route.Id,
					deliveryAttemptId,
					cancellationToken);

				_logger.LogInformation(
					"Notification failure processing finished. PaymentEventId: {PaymentEventId}, Status: {Status}, Message: {Message}, MatchedRuleCount: {MatchedRuleCount}, DeliveryCount: {DeliveryCount}, SentCount: {SentCount}, FailedCount: {FailedCount}",
					paymentEventId,
					failedNotificationResult.Status,
					failedNotificationResult.Message,
					failedNotificationResult.MatchedRuleCount,
					failedNotificationResult.DeliveryCount,
					failedNotificationResult.SentCount,
					failedNotificationResult.FailedCount);

				return new DeliveryResult
				{
					Status = "DEAD_LETTER",
					Message = "Payment event moved to dead letter.",
					PaymentEventId = paymentEventId,
					DeliveryAttemptId = deliveryAttemptId,
					DeliveryId = deliveryAttemptId,
					Reference = deliveryReference,
					RouteId = route.Id,
					ClientEndpointId = endpoint.Id,
					ResponseStatusCode = responseStatusCode,
					ResponseBody = responseObject,
					ErrorCode = errorCode,
					ErrorMessage = errorMessage
				};
			}

			await _db.ExecuteAsync(new CommandDefinition(@"
UPDATE payment_events
SET delivery_status = 'RETRYING',
    status_reason = @Reason,
    updated_at = GETDATE()
WHERE id = @Id
", new
			{
				Id = paymentEventId,
				Reason = string.IsNullOrWhiteSpace(errorMessage) ? "Delivery failed." : errorMessage
			}, cancellationToken: cancellationToken));

			return new DeliveryResult
			{
				Status = "RETRYING",
				Message = "Delivery failed. Retry scheduled.",
				PaymentEventId = paymentEventId,
				DeliveryAttemptId = deliveryAttemptId,
				DeliveryId = deliveryAttemptId,
				Reference = deliveryReference,
				RouteId = route.Id,
				ClientEndpointId = endpoint.Id,
				ResponseStatusCode = responseStatusCode,
				ResponseBody = responseObject,
				NextRetryAt = nextRetryAt,
				ErrorCode = errorCode,
				ErrorMessage = errorMessage
			};
		}

		private async Task<HttpResponseMessage> SendByEndpointTypeAsync(
			HttpClient client,
			ClientEndpointDeliveryContext endpoint,
			HttpRequestMessage request,
			CancellationToken cancellationToken)
		{
			var endpointType = NormalizeEndpointType(endpoint.EndpointType);

			return endpointType switch
			{
				EndpointTypeDirectApi => await client.SendAsync(request, cancellationToken),
				EndpointTypeL3Relay => await client.SendAsync(request, cancellationToken),

				EndpointTypeInternalApi => throw new NotSupportedException(
					$"Endpoint type '{EndpointTypeInternalApi}' is not implemented yet."),

				EndpointTypeWebhook => throw new NotSupportedException(
					$"Endpoint type '{EndpointTypeWebhook}' is not implemented yet."),

				EndpointTypeSftp => throw new NotSupportedException(
					$"Endpoint type '{EndpointTypeSftp}' is not implemented yet."),

				EndpointTypeQueue => throw new NotSupportedException(
					$"Endpoint type '{EndpointTypeQueue}' is not implemented yet."),

				_ => throw new NotSupportedException(
					$"Endpoint type '{endpoint.EndpointType ?? "UNKNOWN"}' is not supported.")
			};
		}

		private async Task ApplyRequestAuthenticationAsync(
			HttpRequestMessage request,
			ClientEndpointDeliveryContext endpoint,
			SecureChannelContext? secureChannel,
			CancellationToken cancellationToken)
		{
			if (IsDirectApi(endpoint.EndpointType))
			{
				if (!endpoint.KeyVaultItem.HasValue)
					return;

				var keyVault = await LoadKeyVaultAsync(endpoint.KeyVaultItem.Value, cancellationToken);
				if (keyVault != null && !string.IsNullOrWhiteSpace(keyVault.SecretReference))
				{
					request.Headers.Authorization =
						new AuthenticationHeaderValue("Bearer", keyVault.SecretReference);
				}

				return;
			}

			if (IsL3Relay(endpoint.EndpointType))
			{
				return;
			}
		}

		private async Task<KeyVaultContext?> LoadKeyVaultAsync(
			long keyVaultItemId,
			CancellationToken cancellationToken)
		{
			return await _db.QueryFirstOrDefaultAsync<KeyVaultContext>(
				new CommandDefinition(@"
SELECT TOP 1
    id AS Id,
    secret_reference AS SecretReference
FROM key_vault_items
WHERE id = @Id
  AND ISNULL(is_deleted, 0) = 0
", new { Id = keyVaultItemId }, cancellationToken: cancellationToken));
		}

		private static HttpMethod ResolveRequestMethod(ClientEndpointDeliveryContext endpoint)
		{
			var method = (endpoint.HttpMethod ?? string.Empty).Trim().ToUpperInvariant();

			return method switch
			{
				"GET" => HttpMethod.Get,
				"POST" => HttpMethod.Post,
				"PUT" => HttpMethod.Put,
				"PATCH" => HttpMethod.Patch,
				"" => HttpMethod.Post,
				_ => throw new NotSupportedException(
					$"HTTP method '{endpoint.HttpMethod}' is not supported. Allowed values: GET, POST, PUT, PATCH.")
			};
		}

		private static string ResolveContentType(string? endpointContentType, string? renderedContentType)
		{
			var configuredRaw = (endpointContentType ?? string.Empty).Trim();
			var configured = configuredRaw.ToUpperInvariant();

			if (string.IsNullOrWhiteSpace(configuredRaw))
			{
				return !string.IsNullOrWhiteSpace(renderedContentType)
					? renderedContentType
					: "application/json";
			}

			var mapped = configured switch
			{
				"APPLICATION_JSON" => "application/json",
				"APPLICATION_XML" => "application/xml",
				"TEXT_XML" => "text/xml",
				"TEXT_PLAIN" => "text/plain",
				"TEXT_CSV" => "text/csv",
				"APPLICATION_FORM_URLENCODED" => "application/x-www-form-urlencoded",
				"APPLICATION_OCTET_STREAM" => "application/octet-stream",
				"APPLICATION_PDF" => "application/pdf",
				"MULTIPART_FORM_DATA" => !string.IsNullOrWhiteSpace(renderedContentType)
					? renderedContentType
					: "multipart/form-data",
				_ => null
			};

			if (!string.IsNullOrWhiteSpace(mapped))
			{
				return mapped;
			}

			if (configuredRaw.Contains('/'))
			{
				return configuredRaw;
			}

			return !string.IsNullOrWhiteSpace(renderedContentType)
				? renderedContentType
				: "application/json";
		}

		private static HttpContent BuildHttpContent(string body, string contentType)
		{
			var normalized = (contentType ?? string.Empty).Trim().ToLowerInvariant();

			if (normalized.StartsWith("application/octet-stream", StringComparison.OrdinalIgnoreCase) ||
				normalized.StartsWith("application/pdf", StringComparison.OrdinalIgnoreCase))
			{
				var bytes = Encoding.UTF8.GetBytes(body ?? string.Empty);
				var content = new ByteArrayContent(bytes);
				content.Headers.ContentType = MediaTypeHeaderValue.Parse(contentType);
				return content;
			}

			if (normalized.StartsWith("multipart/form-data", StringComparison.OrdinalIgnoreCase))
			{
				var content = new ByteArrayContent(Encoding.UTF8.GetBytes(body ?? string.Empty));
				content.Headers.ContentType = MediaTypeHeaderValue.Parse(contentType);
				return content;
			}

			var stringContent = new StringContent(body ?? string.Empty, Encoding.UTF8);
			stringContent.Headers.ContentType = MediaTypeHeaderValue.Parse(contentType);
			return stringContent;
		}

		private static string ResolveRequestUrl(
			ClientEndpointDeliveryContext endpoint,
			SecureChannelContext? secureChannel)
		{
			var endpointType = NormalizeEndpointType(endpoint.EndpointType);

			return endpointType switch
			{
				EndpointTypeDirectApi => BuildUrl(endpoint.BaseUrl, endpoint.Path),
				EndpointTypeL3Relay => BuildL3RelayUrl(secureChannel, endpoint.Code),
				EndpointTypeInternalApi => BuildPlaceholderUrl(endpoint, EndpointTypeInternalApi),
				EndpointTypeWebhook => BuildPlaceholderUrl(endpoint, EndpointTypeWebhook),
				EndpointTypeSftp => BuildPlaceholderUrl(endpoint, EndpointTypeSftp),
				EndpointTypeQueue => BuildPlaceholderUrl(endpoint, EndpointTypeQueue),
				_ => throw new NotSupportedException(
					$"Endpoint type '{endpoint.EndpointType ?? "UNKNOWN"}' is not supported.")
			};
		}

		private static string BuildL3RelayUrl(
			SecureChannelContext? secureChannel,
			string? endpointCode)
		{
			if (secureChannel == null)
				throw new InvalidOperationException("Secure channel is required for L3 relay delivery.");

			if (string.IsNullOrWhiteSpace(secureChannel.BaseUrl))
				throw new InvalidOperationException("Secure channel base URL is required for L3 relay delivery.");

			if (string.IsNullOrWhiteSpace(endpointCode))
				throw new InvalidOperationException("Client endpoint code is required for L3 relay delivery.");

			var baseUrl = AppendPortIfNeeded(secureChannel.BaseUrl!, secureChannel.Port);
			return BuildUrl(baseUrl, $"{L3RelayRelativePath}/{Uri.EscapeDataString(endpointCode)}");
		}

		private static string BuildPlaceholderUrl(
			ClientEndpointDeliveryContext endpoint,
			string endpointType)
		{
			throw new NotSupportedException(
				$"Endpoint type '{endpointType}' is configured on endpoint '{endpoint.Code ?? endpoint.Name ?? endpoint.Id.ToString()}', but delivery logic for it is not implemented yet.");
		}

		private static string ResolveDeliveryMode(string? routeMode, string? endpointType)
		{
			if (!string.IsNullOrWhiteSpace(routeMode))
				return routeMode!;

			return NormalizeEndpointType(endpointType);
		}

		private static string ResolveDeliveryDescription(string? endpointType)
		{
			var normalized = NormalizeEndpointType(endpointType);

			return normalized switch
			{
				EndpointTypeDirectApi => "Delivery attempt created for direct client endpoint delivery",
				EndpointTypeL3Relay => "Delivery attempt created for ApiL3App relay delivery via secure channel",
				EndpointTypeInternalApi => "Delivery attempt created for internal API delivery",
				EndpointTypeWebhook => "Delivery attempt created for webhook delivery",
				EndpointTypeSftp => "Delivery attempt created for SFTP delivery",
				EndpointTypeQueue => "Delivery attempt created for queue delivery",
				_ => "Delivery attempt created by dynamic payload renderer"
			};
		}

		private static bool IsDirectApi(string? endpointType) =>
			string.Equals(NormalizeEndpointType(endpointType), EndpointTypeDirectApi, StringComparison.OrdinalIgnoreCase);

		private static bool IsL3Relay(string? endpointType) =>
			string.Equals(NormalizeEndpointType(endpointType), EndpointTypeL3Relay, StringComparison.OrdinalIgnoreCase);

		private static string NormalizeEndpointType(string? endpointType)
		{
			return string.IsNullOrWhiteSpace(endpointType)
				? EndpointTypeDirectApi
				: endpointType.Trim().ToUpperInvariant();
		}

		private static bool AllowsRequestBody(string method)
		{
			return method switch
			{
				"POST" => true,
				"PUT" => true,
				"PATCH" => true,
				_ => false
			};
		}

		private static Dictionary<string, string> SerializeHeaders(
			HttpHeaders headers,
			HttpContentHeaders? contentHeaders)
		{
			var result = headers.ToDictionary(h => h.Key, h => string.Join(",", h.Value));

			if (contentHeaders != null)
			{
				foreach (var header in contentHeaders)
				{
					result[header.Key] = string.Join(",", header.Value);
				}
			}

			return result;
		}

		private async Task SaveDeliveryReferenceAsync(
			long deliveryAttemptId,
			string deliveryReference,
			CancellationToken cancellationToken)
		{
			var columnExists = await _db.ExecuteScalarAsync<int>(
				new CommandDefinition(@"
SELECT COUNT(1)
FROM INFORMATION_SCHEMA.COLUMNS
WHERE TABLE_NAME = 'delivery_attempts'
  AND COLUMN_NAME = 'delivery_reference'
", cancellationToken: cancellationToken));

			if (columnExists <= 0)
				return;

			await _db.ExecuteAsync(
				new CommandDefinition(@"
UPDATE delivery_attempts
SET delivery_reference = @DeliveryReference
WHERE id = @Id
", new
				{
					Id = deliveryAttemptId,
					DeliveryReference = deliveryReference
				}, cancellationToken: cancellationToken));
		}

		private async Task UpdatePaymentDeliveryStatus(
			long paymentEventId,
			string deliveryStatus,
			string reason,
			CancellationToken cancellationToken)
		{
			await _db.ExecuteAsync(new CommandDefinition(@"
UPDATE payment_events
SET delivery_status = @DeliveryStatus,
    status_reason = @Reason,
    updated_at = GETDATE()
WHERE id = @Id
", new
			{
				Id = paymentEventId,
				DeliveryStatus = deliveryStatus,
				Reason = reason
			}, cancellationToken: cancellationToken));
		}

		private static object? NormalizeResponseBody(string? responseBody)
		{
			if (string.IsNullOrWhiteSpace(responseBody))
				return null;

			try
			{
				return JsonNode.Parse(responseBody);
			}
			catch
			{
				return responseBody;
			}
		}

		private static string BuildUrl(string? baseUrl, string? path)
		{
			var left = (baseUrl ?? string.Empty).TrimEnd('/');
			var right = (path ?? string.Empty).TrimStart('/');
			return $"{left}/{right}";
		}

		private static string AppendPortIfNeeded(string baseUrl, int? port)
		{
			if (!port.HasValue || port.Value <= 0)
				return baseUrl;

			if (!Uri.TryCreate(baseUrl, UriKind.Absolute, out var uri))
				return baseUrl;

			if (!uri.IsDefaultPort)
				return baseUrl;

			var builder = new UriBuilder(uri)
			{
				Port = port.Value
			};

			return builder.Uri.ToString().TrimEnd('/');
		}

		private static string ComputeSha256Base64(byte[] data)
		{
			using var sha = SHA256.Create();
			return Convert.ToBase64String(sha.ComputeHash(data));
		}

		private static bool IsRetryEligible(int? responseStatusCode, string errorCode, RetryPolicyContext? retryPolicy)
		{
			if (retryPolicy == null)
				return false;

			if (errorCode == "TIMEOUT" && retryPolicy.RetryOnTimeout)
				return true;

			if (errorCode == "DELIVERY_ERROR" && retryPolicy.RetryOnNetworkError)
				return true;

			if (responseStatusCode.HasValue)
			{
				if (responseStatusCode >= 500 && retryPolicy.RetryOn5xx)
					return true;

				if (responseStatusCode >= 400 && responseStatusCode < 500 && retryPolicy.RetryOn4xx)
					return true;
			}

			return false;
		}

		private static DateTime? ComputeNextRetryAt(int attemptNumber, RetryPolicyContext? retryPolicy)
		{
			if (retryPolicy == null)
				return null;

			var strategy = (retryPolicy.RetryStrategy ?? "FIXED").ToUpperInvariant();
			var initialDelaySeconds = retryPolicy.InitialDelaySeconds ?? 5;
			var maxDelaySeconds = retryPolicy.MaxDelaySeconds ?? 300;
			var backoffMultiplier = retryPolicy.BackoffMultiplier ?? 2m;
			var jitterEnabled = retryPolicy.JitterEnabled ?? false;
			var jitterMaxSeconds = retryPolicy.JitterMaxSeconds ?? 0;

			double delaySeconds = strategy switch
			{
				"LINEAR" => initialDelaySeconds * attemptNumber,
				"EXPONENTIAL" or "EXPONENTIAL_WITH_JITTER" =>
					initialDelaySeconds * Math.Pow((double)backoffMultiplier, attemptNumber - 1),
				_ => initialDelaySeconds
			};

			if (delaySeconds > maxDelaySeconds)
				delaySeconds = maxDelaySeconds;

			if (jitterEnabled && jitterMaxSeconds > 0)
				delaySeconds += Random.Shared.Next(0, jitterMaxSeconds + 1);

			return DateTime.UtcNow.AddSeconds(delaySeconds);
		}

		private sealed class PaymentEventDeliveryContext
		{
			public long Id { get; set; }
			public string? EventId { get; set; }
			public string? ProviderEventId { get; set; }
			public Guid? EventType { get; set; }
			public decimal? Amount { get; set; }
			public string? Currency { get; set; }
			public DateTime? ValueDate { get; set; }
			public DateTime? PostedAt { get; set; }
			public string? ExternalReference { get; set; }
			public string? InstitutionReference { get; set; }
			public string? Narration { get; set; }
			public string? PayerName { get; set; }
			public string? PayerAccountMasked { get; set; }
			public string? PayerBankCode { get; set; }
			public string? PayeeName { get; set; }
			public string? PayeeAccountMasked { get; set; }
			public string? Status { get; set; }
			public string? StatusReason { get; set; }
			public string? RouteStatus { get; set; }
			public string? DeliveryStatus { get; set; }
			public string? CorrelationId { get; set; }
			public string? TraceId { get; set; }
			public Guid? Client { get; set; }
			public Guid? Provider { get; set; }
		}

		private sealed class EventRouteDeliveryContext
		{
			public long Id { get; set; }
			public long? PaymentEvent { get; set; }
			public long ClientEndpoint { get; set; }
			public Guid? Client { get; set; }
			public string? RouteMode { get; set; }
			public string? RouteStatus { get; set; }
			public bool? IsSelected { get; set; }
		}

		private sealed class ClientEndpointDeliveryContext
		{
			public long Id { get; set; }
			public Guid? Client { get; set; }
			public string? Code { get; set; }
			public string? Name { get; set; }
			public string? EndpointType { get; set; }
			public string? BaseUrl { get; set; }
			public string? Path { get; set; }
			public string? HttpMethod { get; set; }
			public string? ContentType { get; set; }
			public int? TimeoutSeconds { get; set; }
			public long? KeyVaultItem { get; set; }
			public long? RetryPolicy { get; set; }
			public long? SecureChannel { get; set; }
		}

		private sealed class SecureChannelContext
		{
			public long Id { get; set; }
			public string? Name { get; set; }
			public string? Code { get; set; }
			public string? BaseUrl { get; set; }
			public int? Port { get; set; }
			public string? TransportMode { get; set; }
			public string? Status { get; set; }
			public bool IsActive { get; set; }
		}

		private sealed class KeyVaultContext
		{
			public long Id { get; set; }
			public string? SecretReference { get; set; }
		}

		private sealed class RetryPolicyContext
		{
			public long Id { get; set; }
			public string? RetryStrategy { get; set; }
			public int? InitialDelaySeconds { get; set; }
			public int? MaxDelaySeconds { get; set; }
			public decimal? BackoffMultiplier { get; set; }
			public bool? JitterEnabled { get; set; }
			public int? JitterMaxSeconds { get; set; }
			public int? MaxAttempts { get; set; }
			public bool RetryOnTimeout { get; set; }
			public bool RetryOnNetworkError { get; set; }
			public bool RetryOn5xx { get; set; }
			public bool RetryOn4xx { get; set; }
		}
	}
}
