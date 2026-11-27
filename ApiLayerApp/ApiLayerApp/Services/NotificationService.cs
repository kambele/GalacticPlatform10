using System.Data;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Text.Json;
using Dapper;

namespace ApiLayerApp.Services
{
	public sealed class NotificationService : INotificationService
	{
		private readonly IDbConnection _db;
		private readonly IHttpClientFactory _httpClientFactory;
		private readonly ILogger<NotificationService> _logger;

		public NotificationService(
			IDbConnection db,
			IHttpClientFactory httpClientFactory,
			ILogger<NotificationService> logger)
		{
			_db = db;
			_httpClientFactory = httpClientFactory;
			_logger = logger;
		}

		public async Task<NotificationProcessingResult> ProcessPaymentEventAsync(
			long paymentEventId,
			string triggerPoint,
			long? eventRouteId = null,
			long? deliveryAttemptId = null,
			CancellationToken cancellationToken = default)
		{
			if (_db.State != ConnectionState.Open)
			{
				_db.Open();
			}

			using var tx = _db.BeginTransaction();

			try
			{
				var context = await LoadContextAsync(paymentEventId, eventRouteId, cancellationToken, tx);
				if (context == null)
				{
					tx.Commit();
					return new NotificationProcessingResult
					{
						Success = false,
						Status = "FAILED",
						Message = "Payment event context was not found."
					};
				}

				var rules = (await LoadRulesAsync(context, triggerPoint, cancellationToken, tx)).ToList();
				if (rules.Count == 0)
				{
					tx.Commit();
					return new NotificationProcessingResult
					{
						Success = true,
						Status = "SKIPPED",
						Message = "No active notification rules matched the payment event."
					};
				}

				var ruleIds = rules.Select(x => x.Id).Distinct().ToArray();
				var conditions = (await LoadConditionsAsync(ruleIds, cancellationToken, tx))
					.GroupBy(x => x.NotificationRule)
					.ToDictionary(x => x.Key, x => x.OrderBy(y => y.Priority ?? int.MaxValue).ThenBy(y => y.Id).ToList());

				var recipients = (await LoadRuleRecipientsAsync(ruleIds, cancellationToken, tx))
					.GroupBy(x => x.NotificationRule)
					.ToDictionary(x => x.Key, x => x.OrderBy(y => y.Priority ?? int.MaxValue).ThenBy(y => y.Id).ToList());

				var groupMembers = await LoadGroupMembersAsync(cancellationToken, tx);

				var matchedRuleCount = 0;
				var deliveryCount = 0;
				var sentCount = 0;
				var failedCount = 0;

				foreach (var rule in rules)
				{
					var ruleConditions = conditions.GetValueOrDefault(rule.Id) ?? new List<NotificationConditionRow>();
					if (!MatchesConditions(context, ruleConditions))
					{
						continue;
					}

					var resolvedRecipients = await ResolveRecipientsAsync(
						context,
						rule,
						recipients.GetValueOrDefault(rule.Id) ?? new List<NotificationRuleRecipientRow>(),
						groupMembers,
						cancellationToken,
						tx);

					if (resolvedRecipients.Count == 0)
					{
						continue;
					}

					matchedRuleCount++;

					foreach (var recipient in resolvedRecipients)
					{
						var recipientAddress = ResolveRecipientAddress(rule.ChannelType, recipient);
						if (string.IsNullOrWhiteSpace(recipientAddress))
						{
							continue;
						}

						var renderedSubject = RenderTemplate(rule.TemplateSubject, context, recipient);
						var renderedBody = RenderTemplate(rule.TemplateBody, context, recipient);

						var deliveryId = await _db.ExecuteScalarAsync<long>(
							new CommandDefinition(@"
INSERT INTO notification_deliveries (
    payment_event,
    notification_rule,
    template,
    channel,
    contact,
    recipient_address,
    delivery_status,
    correlation_id,
    description,
    is_deleted,
    is_sync,
    date_created
)
VALUES (
    @PaymentEvent,
    @NotificationRule,
    @Template,
    @Channel,
    @Contact,
    @RecipientAddress,
    'PENDING',
    @CorrelationId,
    @Description,
    0,
    1,
    GETDATE()
);
SELECT CAST(SCOPE_IDENTITY() AS BIGINT);
", new
							{
								PaymentEvent = paymentEventId,
								NotificationRule = rule.Id,
								Template = rule.TemplateId,
								Channel = rule.ChannelId,
								Contact = recipient.ContactId,
								RecipientAddress = recipientAddress,
								CorrelationId = context.CorrelationId,
								Description = $"Notification queued for trigger {triggerPoint}."
							}, transaction: tx, cancellationToken: cancellationToken));

						deliveryCount++;

						var sendResult = await SendNotificationAsync(
							rule,
							recipientAddress,
							renderedSubject,
							renderedBody,
							context,
							cancellationToken);

						await _db.ExecuteAsync(
							new CommandDefinition(@"
INSERT INTO notification_delivery_attempts (
    notification_delivery,
    provider_config,
    attempt_number,
    request_payload,
    response_payload,
    response_code,
    attempt_status,
    attempted_at,
    next_retry_at,
    description,
    is_deleted,
    is_sync,
    date_created
)
VALUES (
    @NotificationDelivery,
    @ProviderConfig,
    1,
    @RequestPayload,
    @ResponsePayload,
    @ResponseCode,
    @AttemptStatus,
    GETDATE(),
    NULL,
    @Description,
    0,
    1,
    GETDATE()
)
", new
							{
								NotificationDelivery = deliveryId,
								ProviderConfig = rule.ProviderConfigId,
								RequestPayload = sendResult.RequestPayload,
								ResponsePayload = sendResult.ResponsePayload,
								ResponseCode = sendResult.ResponseCode,
								AttemptStatus = sendResult.Status,
								Description = sendResult.Message
							}, transaction: tx, cancellationToken: cancellationToken));

						await _db.ExecuteAsync(
							new CommandDefinition(@"
UPDATE notification_deliveries
SET delivery_status = @DeliveryStatus,
    provider_reference = @ProviderReference,
    sent_at = CASE WHEN @SentAt IS NULL THEN sent_at ELSE @SentAt END,
    error_message = @ErrorMessage,
    date_updated = GETDATE()
WHERE id = @Id
", new
							{
								Id = deliveryId,
								DeliveryStatus = sendResult.Success ? "SENT" : "FAILED",
								ProviderReference = sendResult.ProviderReference,
								SentAt = sendResult.Success ? DateTime.UtcNow : (DateTime?)null,
								ErrorMessage = sendResult.Success ? null : sendResult.Message
							}, transaction: tx, cancellationToken: cancellationToken));

						if (sendResult.Success)
						{
							sentCount++;
						}
						else
						{
							failedCount++;
						}
					}

					if (rule.StopOnMatch || !rule.AllowCombination)
					{
						break;
					}
				}

				tx.Commit();

				return new NotificationProcessingResult
				{
					Success = true,
					Status = matchedRuleCount > 0 ? "COMPLETED" : "SKIPPED",
					Message = matchedRuleCount > 0
						? $"Notification processing completed. Matched {matchedRuleCount} rule(s)."
						: "Notification processing completed without applicable rules.",
					MatchedRuleCount = matchedRuleCount,
					DeliveryCount = deliveryCount,
					SentCount = sentCount,
					FailedCount = failedCount
				};
			}
			catch (Exception ex)
			{
				tx.Rollback();
				_logger.LogError(ex, "Notification processing failed. PaymentEventId: {PaymentEventId}, Trigger: {Trigger}", paymentEventId, triggerPoint);
				return new NotificationProcessingResult
				{
					Success = false,
					Status = "FAILED",
					Message = ex.Message
				};
			}
		}

		private async Task<NotificationPaymentEventContext?> LoadContextAsync(
			long paymentEventId,
			long? eventRouteId,
			CancellationToken cancellationToken,
			IDbTransaction transaction)
		{
			return await _db.QueryFirstOrDefaultAsync<NotificationPaymentEventContext>(
				new CommandDefinition(@"
SELECT TOP 1
    pe.id AS PaymentEventId,
    pe.event_id AS EventId,
    pe.provider_event_id AS ProviderEventId,
    pe.provider AS Provider,
    pe.client AS Client,
    pe.client_account AS ClientAccount,
    pe.payment_channel AS PaymentChannel,
    pe.event_type AS EventType,
    pet.code AS EventTypeCode,
    pet.name AS EventTypeName,
    pe.amount AS Amount,
    pe.currency_id AS CurrencyId,
    pe.status AS Status,
    pe.route_status AS RouteStatus,
    pe.delivery_status AS DeliveryStatus,
    pe.correlation_id AS CorrelationId,
    pe.trace_id AS TraceId,
    pe.external_reference AS ExternalReference,
    pe.institution_reference AS InstitutionReference,
    pe.narration AS Narration,
    pe.risk_score AS RiskScore,
    pe.payee_name AS PayeeName,
    ca.account_identifier AS AccountIdentifier,
    er.id AS EventRouteId,
    er.route_mode AS RouteMode,
    ce.endpoint_type AS EndpointType
FROM payment_events pe
LEFT JOIN payment_event_types pet
    ON pe.event_type = pet.id
LEFT JOIN client_accounts ca
    ON pe.client_account = ca.id
LEFT JOIN event_routes er
    ON pe.id = er.payment_event
   AND ISNULL(er.is_selected, 0) = 1
   AND (@EventRouteId IS NULL OR er.id = @EventRouteId)
LEFT JOIN client_endpoints ce
    ON er.client_endpoint = ce.id
WHERE pe.id = @PaymentEventId
", new
				{
					PaymentEventId = paymentEventId,
					EventRouteId = eventRouteId
				}, transaction: transaction, cancellationToken: cancellationToken));
		}

		private async Task<IEnumerable<NotificationRuleRow>> LoadRulesAsync(
			NotificationPaymentEventContext context,
			string triggerPoint,
			CancellationToken cancellationToken,
			IDbTransaction transaction)
		{
			return await _db.QueryAsync<NotificationRuleRow>(
				new CommandDefinition(@"
SELECT
    nr.id AS Id,
    nr.name AS Name,
    nr.code AS Code,
    nr.trigger_point AS TriggerPoint,
    nr.event_type AS EventType,
    nr.client AS Client,
    nr.provider AS Provider,
    nr.payment_channel AS PaymentChannel,
    nr.template AS TemplateId,
    nr.channel AS ChannelId,
    nr.notification_group AS NotificationGroupId,
    nr.priority AS Priority,
    ISNULL(nr.stop_on_match, 0) AS StopOnMatch,
    ISNULL(nr.allow_combination, 0) AS AllowCombination,
    nr.effective_from AS EffectiveFrom,
    nr.effective_to AS EffectiveTo,
    nr.status AS Status,
    ISNULL(nr.is_active, 0) AS IsActive,
    nt.subject AS TemplateSubject,
    nt.message_body AS TemplateBody,
    nt.content_format AS TemplateContentFormat,
    nc.channel_type AS ChannelType,
    nc.delivery_mode AS DeliveryMode,
    nc.provider_config AS ProviderConfigId,
    npc.provider_type AS ProviderType,
    npc.base_url AS ProviderBaseUrl,
    npc.authentication_type AS ProviderAuthenticationType,
    npc.key_vault_item AS ProviderKeyVaultItem,
    npc.sender_identity AS SenderIdentity
FROM notification_rules nr
JOIN notification_templates nt
    ON nr.template = nt.id
JOIN notification_channels nc
    ON nr.channel = nc.id
LEFT JOIN notification_provider_configs npc
    ON nc.provider_config = npc.id
WHERE ISNULL(nr.is_deleted, 0) = 0
  AND ISNULL(nr.is_active, 0) = 1
  AND UPPER(ISNULL(nr.status, 'ACTIVE')) = 'ACTIVE'
  AND UPPER(ISNULL(nr.trigger_point, '')) = @TriggerPoint
  AND (nr.provider IS NULL OR nr.provider = @Provider)
  AND (nr.client IS NULL OR nr.client = @Client)
  AND (nr.payment_channel IS NULL OR nr.payment_channel = @PaymentChannel)
  AND (nr.event_type IS NULL OR nr.event_type = @EventType)
  AND (nr.effective_from IS NULL OR nr.effective_from <= GETDATE())
  AND (nr.effective_to IS NULL OR nr.effective_to >= GETDATE())
ORDER BY ISNULL(nr.priority, 999999), nr.id
", new
				{
					TriggerPoint = NormalizeUpper(triggerPoint),
					context.Provider,
					context.Client,
					context.PaymentChannel,
					context.EventType
				}, transaction: transaction, cancellationToken: cancellationToken));
		}

		private async Task<IEnumerable<NotificationConditionRow>> LoadConditionsAsync(
			long[] ruleIds,
			CancellationToken cancellationToken,
			IDbTransaction transaction)
		{
			if (ruleIds.Length == 0)
			{
				return Array.Empty<NotificationConditionRow>();
			}

			return await _db.QueryAsync<NotificationConditionRow>(
				new CommandDefinition(@"
SELECT
    id AS Id,
    notification_rule AS NotificationRule,
    condition_type AS ConditionType,
    condition_name AS ConditionName,
    operator AS [Operator],
    condition_value AS ConditionValue,
    second_value AS SecondValue,
    logical_group AS LogicalGroup,
    priority AS Priority,
    ISNULL(is_active, 0) AS IsActive
FROM notification_conditions
WHERE notification_rule IN @RuleIds
  AND ISNULL(is_deleted, 0) = 0
  AND ISNULL(is_active, 0) = 1
", new { RuleIds = ruleIds }, transaction: transaction, cancellationToken: cancellationToken));
		}

		private async Task<IEnumerable<NotificationRuleRecipientRow>> LoadRuleRecipientsAsync(
			long[] ruleIds,
			CancellationToken cancellationToken,
			IDbTransaction transaction)
		{
			if (ruleIds.Length == 0)
			{
				return Array.Empty<NotificationRuleRecipientRow>();
			}

			return await _db.QueryAsync<NotificationRuleRecipientRow>(
				new CommandDefinition(@"
SELECT
    id AS Id,
    notification_rule AS NotificationRule,
    recipient_source AS RecipientSource,
    contact AS ContactId,
    notification_group AS NotificationGroupId,
    extra_recipient_name AS ExtraRecipientName,
    extra_email AS ExtraEmail,
    extra_mobile AS ExtraMobile,
    extra_whatsapp AS ExtraWhatsApp,
    recipient_role AS RecipientRole,
    priority AS Priority,
    ISNULL(is_active, 0) AS IsActive
FROM notification_rule_recipients
WHERE notification_rule IN @RuleIds
  AND ISNULL(is_deleted, 0) = 0
  AND ISNULL(is_active, 0) = 1
", new { RuleIds = ruleIds }, transaction: transaction, cancellationToken: cancellationToken));
		}

		private async Task<Dictionary<long, List<NotificationContactRow>>> LoadGroupMembersAsync(
			CancellationToken cancellationToken,
			IDbTransaction transaction)
		{
			var rows = await _db.QueryAsync<GroupMemberRow>(
				new CommandDefinition(@"
SELECT
    ngm.notification_group AS NotificationGroupId,
    nc.id AS ContactId,
    nc.contact_name AS ContactName,
    nc.email_address AS EmailAddress,
    nc.mobile_number AS MobileNumber,
    nc.whatsapp_number AS WhatsAppNumber,
    nc.is_primary AS IsPrimary
FROM notification_group_members ngm
JOIN notification_contacts nc
    ON ngm.contact = nc.id
WHERE ISNULL(ngm.is_deleted, 0) = 0
  AND ISNULL(ngm.is_active, 0) = 1
  AND ISNULL(nc.is_deleted, 0) = 0
  AND ISNULL(nc.is_active, 0) = 1
", transaction: transaction, cancellationToken: cancellationToken));

			return rows
				.GroupBy(x => x.NotificationGroupId)
				.ToDictionary(
					x => x.Key,
					x => x.Select(y => new NotificationContactRow
					{
						ContactId = y.ContactId,
						ContactName = y.ContactName,
						EmailAddress = y.EmailAddress,
						MobileNumber = y.MobileNumber,
						WhatsAppNumber = y.WhatsAppNumber,
						IsPrimary = y.IsPrimary
					}).ToList());
		}

		private async Task<List<ResolvedRecipient>> ResolveRecipientsAsync(
			NotificationPaymentEventContext context,
			NotificationRuleRow rule,
			List<NotificationRuleRecipientRow> configuredRecipients,
			Dictionary<long, List<NotificationContactRow>> groupMembers,
			CancellationToken cancellationToken,
			IDbTransaction transaction)
		{
			var resolved = new List<ResolvedRecipient>();

			if (configuredRecipients.Count == 0)
			{
				if (rule.NotificationGroupId.HasValue &&
					groupMembers.TryGetValue(rule.NotificationGroupId.Value, out var defaultGroupMembers))
				{
					resolved.AddRange(defaultGroupMembers.Select(ToResolvedRecipient));
				}
				else
				{
					resolved.AddRange(await LoadPrimaryContactsAsync(context, cancellationToken, transaction));
				}

				return DeduplicateRecipients(resolved);
			}

			foreach (var recipient in configuredRecipients)
			{
				switch (NormalizeUpper(recipient.RecipientSource))
				{
					case "CLIENT_CONTACT":
						if (recipient.ContactId.HasValue)
						{
							var contact = await LoadContactAsync(recipient.ContactId.Value, cancellationToken, transaction);
							if (contact != null)
							{
								resolved.Add(ToResolvedRecipient(contact));
							}
						}
						break;

					case "NOTIFICATION_GROUP":
						if (recipient.NotificationGroupId.HasValue &&
							groupMembers.TryGetValue(recipient.NotificationGroupId.Value, out var members))
						{
							resolved.AddRange(members.Select(ToResolvedRecipient));
						}
						break;

					case "CLIENT_PRIMARY_CONTACT":
						resolved.AddRange(await LoadPrimaryContactsAsync(context, cancellationToken, transaction));
						break;

					case "EXTRA_CONTACT":
						resolved.Add(new ResolvedRecipient
						{
							ContactName = recipient.ExtraRecipientName,
							EmailAddress = recipient.ExtraEmail,
							MobileNumber = recipient.ExtraMobile,
							WhatsAppNumber = recipient.ExtraWhatsApp
						});
						break;
				}
			}

			return DeduplicateRecipients(resolved);
		}

		private async Task<NotificationContactRow?> LoadContactAsync(
			long contactId,
			CancellationToken cancellationToken,
			IDbTransaction transaction)
		{
			return await _db.QueryFirstOrDefaultAsync<NotificationContactRow>(
				new CommandDefinition(@"
SELECT TOP 1
    id AS ContactId,
    contact_name AS ContactName,
    email_address AS EmailAddress,
    mobile_number AS MobileNumber,
    whatsapp_number AS WhatsAppNumber,
    ISNULL(is_primary, 0) AS IsPrimary
FROM notification_contacts
WHERE id = @Id
  AND ISNULL(is_deleted, 0) = 0
  AND ISNULL(is_active, 0) = 1
", new { Id = contactId }, transaction: transaction, cancellationToken: cancellationToken));
		}

		private async Task<List<ResolvedRecipient>> LoadPrimaryContactsAsync(
			NotificationPaymentEventContext context,
			CancellationToken cancellationToken,
			IDbTransaction transaction)
		{
			var contacts = await _db.QueryAsync<NotificationContactRow>(
				new CommandDefinition(@"
SELECT
    id AS ContactId,
    contact_name AS ContactName,
    email_address AS EmailAddress,
    mobile_number AS MobileNumber,
    whatsapp_number AS WhatsAppNumber,
    ISNULL(is_primary, 0) AS IsPrimary
FROM notification_contacts
WHERE ISNULL(is_deleted, 0) = 0
  AND ISNULL(is_active, 0) = 1
  AND ISNULL(is_primary, 0) = 1
  AND (@Client IS NULL OR client = @Client OR client IS NULL)
  AND (@ClientAccount IS NULL OR client_account = @ClientAccount OR client_account IS NULL)
  AND (@Provider IS NULL OR provider = @Provider OR provider IS NULL)
ORDER BY id
", new
				{
					context.Client,
					context.ClientAccount,
					context.Provider
				}, transaction: transaction, cancellationToken: cancellationToken));

			return contacts.Select(ToResolvedRecipient).ToList();
		}

		private static ResolvedRecipient ToResolvedRecipient(NotificationContactRow contact)
		{
			return new ResolvedRecipient
			{
				ContactId = contact.ContactId,
				ContactName = contact.ContactName,
				EmailAddress = contact.EmailAddress,
				MobileNumber = contact.MobileNumber,
				WhatsAppNumber = contact.WhatsAppNumber
			};
		}

		private static List<ResolvedRecipient> DeduplicateRecipients(List<ResolvedRecipient> recipients)
		{
			return recipients
				.GroupBy(x => $"{x.ContactId}|{x.EmailAddress}|{x.MobileNumber}|{x.WhatsAppNumber}", StringComparer.OrdinalIgnoreCase)
				.Select(x => x.First())
				.ToList();
		}

		private static bool MatchesConditions(
			NotificationPaymentEventContext context,
			List<NotificationConditionRow> conditions)
		{
			if (conditions.Count == 0)
			{
				return true;
			}

			foreach (var condition in conditions)
			{
				if (!EvaluateCondition(context, condition))
				{
					return false;
				}
			}

			return true;
		}

		private static bool EvaluateCondition(NotificationPaymentEventContext context, NotificationConditionRow condition)
		{
			var conditionType = NormalizeUpper(condition.ConditionType);
			var op = NormalizeUpper(condition.Operator);
			var expected = (condition.ConditionValue ?? string.Empty).Trim();
			var second = (condition.SecondValue ?? string.Empty).Trim();

			return conditionType switch
			{
				"PAYMENT_AMOUNT" => EvaluateDecimal(context.Amount, op, expected, second),
				"RISK_SCORE" => EvaluateDecimal(context.RiskScore, op, expected, second),
				"CURRENCY" => EvaluateText(context.CurrencyId?.ToString(), op, expected),
				"ROUTE_STATUS" => EvaluateText(context.RouteStatus, op, expected),
				"DELIVERY_STATUS" => EvaluateText(context.DeliveryStatus, op, expected),
				"PROCESSING_MODE" => EvaluateText(context.RouteMode, op, expected),
				"PAYMENT_CHANNEL" => EvaluateText(context.PaymentChannel?.ToString(), op, expected),
				"EVENT_TYPE" => EvaluateText(context.EventType?.ToString(), op, expected) || EvaluateText(context.EventTypeCode, op, expected),
				"CLIENT_ACCOUNT" => EvaluateText(context.ClientAccount?.ToString(), op, expected),
				"ACCOUNT_IDENTIFIER" => EvaluateText(context.AccountIdentifier, op, expected),
				_ => true
			};
		}

		private static bool EvaluateText(string? actual, string op, string expected)
		{
			var actualValue = (actual ?? string.Empty).Trim();
			return op switch
			{
				"EQUALS" => string.Equals(actualValue, expected, StringComparison.OrdinalIgnoreCase),
				"NOT_EQUALS" => !string.Equals(actualValue, expected, StringComparison.OrdinalIgnoreCase),
				"IN" => expected.Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
					.Any(x => string.Equals(x, actualValue, StringComparison.OrdinalIgnoreCase)),
				"NOT_IN" => expected.Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
					.All(x => !string.Equals(x, actualValue, StringComparison.OrdinalIgnoreCase)),
				"LIKE" => actualValue.Contains(expected, StringComparison.OrdinalIgnoreCase),
				_ => string.Equals(actualValue, expected, StringComparison.OrdinalIgnoreCase)
			};
		}

		private static bool EvaluateDecimal(decimal? actual, string op, string expected, string second)
		{
			if (!actual.HasValue)
			{
				return false;
			}

			if (!decimal.TryParse(expected, out var expectedValue))
			{
				return false;
			}

			return op switch
			{
				"EQUALS" => actual.Value == expectedValue,
				"NOT_EQUALS" => actual.Value != expectedValue,
				"GREATER_THAN" or "GT" => actual.Value > expectedValue,
				"GREATER_THAN_OR_EQUALS" or "GTE" => actual.Value >= expectedValue,
				"LESS_THAN" or "LT" => actual.Value < expectedValue,
				"LESS_THAN_OR_EQUALS" or "LTE" => actual.Value <= expectedValue,
				"BETWEEN" when decimal.TryParse(second, out var secondValue) =>
					actual.Value >= Math.Min(expectedValue, secondValue) &&
					actual.Value <= Math.Max(expectedValue, secondValue),
				_ => false
			};
		}

		private string? ResolveRecipientAddress(string? channelType, ResolvedRecipient recipient)
		{
			return NormalizeUpper(channelType) switch
			{
				"EMAIL" => recipient.EmailAddress,
				"SMS" => recipient.MobileNumber,
				"WHATSAPP" => recipient.WhatsAppNumber ?? recipient.MobileNumber,
				_ => recipient.EmailAddress ?? recipient.MobileNumber ?? recipient.WhatsAppNumber
			};
		}

		private string RenderTemplate(
			string? template,
			NotificationPaymentEventContext context,
			ResolvedRecipient recipient)
		{
			var value = template ?? string.Empty;

			var replacements = new Dictionary<string, string?>(StringComparer.OrdinalIgnoreCase)
			{
				["{{payment_event_id}}"] = context.PaymentEventId.ToString(),
				["{{event_id}}"] = context.EventId,
				["{{provider_event_id}}"] = context.ProviderEventId,
				["{{event_type}}"] = context.EventTypeCode ?? context.EventTypeName ?? context.EventType?.ToString(),
				["{{amount}}"] = context.Amount?.ToString("0.####"),
				["{{currency_id}}"] = context.CurrencyId?.ToString(),
				["{{account_identifier}}"] = context.AccountIdentifier,
				["{{external_reference}}"] = context.ExternalReference,
				["{{institution_reference}}"] = context.InstitutionReference,
				["{{narration}}"] = context.Narration,
				["{{payee_name}}"] = context.PayeeName,
				["{{route_status}}"] = context.RouteStatus,
				["{{delivery_status}}"] = context.DeliveryStatus,
				["{{recipient_name}}"] = recipient.ContactName
			};

			foreach (var replacement in replacements)
			{
				value = value.Replace(replacement.Key, replacement.Value ?? string.Empty, StringComparison.OrdinalIgnoreCase);
			}

			return value;
		}

		private async Task<NotificationSendResult> SendNotificationAsync(
			NotificationRuleRow rule,
			string recipientAddress,
			string subject,
			string body,
			NotificationPaymentEventContext context,
			CancellationToken cancellationToken)
		{
			try
			{
				var deliveryMode = NormalizeUpper(rule.DeliveryMode);
				return deliveryMode switch
				{
					"SMTP" => await SendSmtpAsync(rule, recipientAddress, subject, body, cancellationToken),
					"API" or "META" or "CUSTOM" => await SendHttpAsync(rule, recipientAddress, subject, body, context, cancellationToken),
					_ => new NotificationSendResult
					{
						Success = false,
						Status = "FAILED",
						Message = $"Notification delivery mode '{rule.DeliveryMode}' is not supported yet."
					}
				};
			}
			catch (Exception ex)
			{
				return new NotificationSendResult
				{
					Success = false,
					Status = "FAILED",
					Message = ex.Message,
					ResponsePayload = ex.ToString()
				};
			}
		}

		private async Task<NotificationSendResult> SendHttpAsync(
			NotificationRuleRow rule,
			string recipientAddress,
			string subject,
			string body,
			NotificationPaymentEventContext context,
			CancellationToken cancellationToken)
		{
			if (string.IsNullOrWhiteSpace(rule.ProviderBaseUrl))
			{
				return new NotificationSendResult
				{
					Success = false,
					Status = "FAILED",
					Message = "Notification provider base URL is missing."
				};
			}

			var payload = new
			{
				channelType = rule.ChannelType,
				recipient = recipientAddress,
				subject,
				message = body,
				correlationId = context.CorrelationId,
				paymentEventId = context.PaymentEventId,
				eventId = context.EventId,
				providerEventId = context.ProviderEventId
			};

			var requestJson = JsonSerializer.Serialize(payload);
			using var request = new HttpRequestMessage(HttpMethod.Post, rule.ProviderBaseUrl)
			{
				Content = new StringContent(requestJson, Encoding.UTF8, "application/json")
			};

			await ApplyProviderAuthenticationAsync(request, rule, cancellationToken);

			var client = _httpClientFactory.CreateClient("delivery");
			using var response = await client.SendAsync(request, cancellationToken);
			var responseBody = await response.Content.ReadAsStringAsync(cancellationToken);

			return new NotificationSendResult
			{
				Success = response.IsSuccessStatusCode,
				Status = response.IsSuccessStatusCode ? "SENT" : "FAILED",
				Message = response.IsSuccessStatusCode ? "Notification sent successfully." : $"Provider returned HTTP {(int)response.StatusCode}.",
				RequestPayload = requestJson,
				ResponsePayload = responseBody,
				ResponseCode = ((int)response.StatusCode).ToString(),
				ProviderReference = response.Headers.TryGetValues("x-message-id", out var values)
					? values.FirstOrDefault()
					: null
			};
		}

		private async Task<NotificationSendResult> SendSmtpAsync(
			NotificationRuleRow rule,
			string recipientAddress,
			string subject,
			string body,
			CancellationToken cancellationToken)
		{
			if (string.IsNullOrWhiteSpace(rule.ProviderBaseUrl))
			{
				return new NotificationSendResult
				{
					Success = false,
					Status = "FAILED",
					Message = "SMTP host is missing."
				};
			}

			var smtpSettings = ParseSmtpSettings(rule.ProviderBaseUrl);
			var credentials = await LoadProviderCredentialsAsync(rule, cancellationToken);

			using var message = new MailMessage(
				rule.SenderIdentity ?? "no-reply@localhost",
				recipientAddress,
				subject ?? string.Empty,
				body ?? string.Empty)
			{
				IsBodyHtml = string.Equals(NormalizeUpper(rule.TemplateContentFormat), "HTML", StringComparison.Ordinal)
			};

			using var client = new SmtpClient(smtpSettings.Host, smtpSettings.Port)
			{
				EnableSsl = smtpSettings.EnableSsl
			};

			if (credentials != null)
			{
				client.Credentials = credentials;
			}

			cancellationToken.ThrowIfCancellationRequested();
			await client.SendMailAsync(message);

			return new NotificationSendResult
			{
				Success = true,
				Status = "SENT",
				Message = "Notification sent successfully.",
				RequestPayload = JsonSerializer.Serialize(new
				{
					to = recipientAddress,
					subject,
					body
				})
			};
		}

		private async Task ApplyProviderAuthenticationAsync(
			HttpRequestMessage request,
			NotificationRuleRow rule,
			CancellationToken cancellationToken)
		{
			var authType = NormalizeUpper(rule.ProviderAuthenticationType);
			if (authType is "" or "NONE" || !rule.ProviderKeyVaultItem.HasValue)
			{
				return;
			}

			var credentials = await LoadKeyVaultItemAsync(rule.ProviderKeyVaultItem.Value, cancellationToken);
			if (credentials == null)
			{
				return;
			}

			switch (authType)
			{
				case "API_KEY":
					if (!string.IsNullOrWhiteSpace(credentials.SecretReference))
					{
						request.Headers.TryAddWithoutValidation("x-api-key", credentials.SecretReference);
					}
					break;
				case "BASIC_AUTH":
					if (!string.IsNullOrWhiteSpace(credentials.Username) || !string.IsNullOrWhiteSpace(credentials.Password))
					{
						var raw = Convert.ToBase64String(Encoding.UTF8.GetBytes($"{credentials.Username}:{credentials.Password}"));
						request.Headers.TryAddWithoutValidation("Authorization", $"Basic {raw}");
					}
					break;
				case "BEARER_TOKEN":
				case "OAUTH2":
					if (!string.IsNullOrWhiteSpace(credentials.SecretReference))
					{
						request.Headers.TryAddWithoutValidation("Authorization", $"Bearer {credentials.SecretReference}");
					}
					break;
			}
		}

		private async Task<NetworkCredential?> LoadProviderCredentialsAsync(
			NotificationRuleRow rule,
			CancellationToken cancellationToken)
		{
			if (!rule.ProviderKeyVaultItem.HasValue)
			{
				return null;
			}

			var keyVaultItem = await LoadKeyVaultItemAsync(rule.ProviderKeyVaultItem.Value, cancellationToken);
			if (keyVaultItem == null)
			{
				return null;
			}

			if (string.IsNullOrWhiteSpace(keyVaultItem.Username) && string.IsNullOrWhiteSpace(keyVaultItem.Password))
			{
				return null;
			}

			return new NetworkCredential(keyVaultItem.Username, keyVaultItem.Password);
		}

		private async Task<KeyVaultItemRow?> LoadKeyVaultItemAsync(long keyVaultItemId, CancellationToken cancellationToken)
		{
			return await _db.QueryFirstOrDefaultAsync<KeyVaultItemRow>(
				new CommandDefinition(@"
SELECT TOP 1
    id AS Id,
    secret_reference AS SecretReference,
    username AS Username,
    password AS Password
FROM key_vault_items
WHERE id = @Id
  AND ISNULL(is_deleted, 0) = 0
", new { Id = keyVaultItemId }, cancellationToken: cancellationToken));
		}

		private static SmtpSettings ParseSmtpSettings(string baseUrl)
		{
			if (Uri.TryCreate(baseUrl, UriKind.Absolute, out var uri))
			{
				return new SmtpSettings
				{
					Host = uri.Host,
					Port = uri.Port > 0 ? uri.Port : 25,
					EnableSsl = uri.Scheme.Equals("smtps", StringComparison.OrdinalIgnoreCase) ||
						uri.Scheme.Equals("smtp+ssl", StringComparison.OrdinalIgnoreCase)
				};
			}

			var parts = baseUrl.Split(':', 2, StringSplitOptions.TrimEntries);
			return new SmtpSettings
			{
				Host = parts[0],
				Port = parts.Length > 1 && int.TryParse(parts[1], out var port) ? port : 25,
				EnableSsl = parts.Length > 1 && int.TryParse(parts[1], out var parsedPort) && parsedPort == 465
			};
		}

		private static string NormalizeUpper(string? value)
		{
			return string.IsNullOrWhiteSpace(value)
				? string.Empty
				: value.Trim().ToUpperInvariant();
		}

		private sealed class NotificationPaymentEventContext
		{
			public long PaymentEventId { get; set; }
			public string? EventId { get; set; }
			public string? ProviderEventId { get; set; }
			public Guid? Provider { get; set; }
			public Guid? Client { get; set; }
			public Guid? ClientAccount { get; set; }
			public Guid? PaymentChannel { get; set; }
			public Guid? EventType { get; set; }
			public string? EventTypeCode { get; set; }
			public string? EventTypeName { get; set; }
			public decimal? Amount { get; set; }
			public long? CurrencyId { get; set; }
			public string? Status { get; set; }
			public string? RouteStatus { get; set; }
			public string? DeliveryStatus { get; set; }
			public string? CorrelationId { get; set; }
			public string? TraceId { get; set; }
			public string? ExternalReference { get; set; }
			public string? InstitutionReference { get; set; }
			public string? Narration { get; set; }
			public decimal? RiskScore { get; set; }
			public string? PayeeName { get; set; }
			public string? AccountIdentifier { get; set; }
			public long? EventRouteId { get; set; }
			public string? RouteMode { get; set; }
			public string? EndpointType { get; set; }
		}

		private sealed class NotificationRuleRow
		{
			public long Id { get; set; }
			public string? Name { get; set; }
			public string? Code { get; set; }
			public string? TriggerPoint { get; set; }
			public Guid? EventType { get; set; }
			public Guid? Client { get; set; }
			public Guid? Provider { get; set; }
			public Guid? PaymentChannel { get; set; }
			public long? TemplateId { get; set; }
			public long? ChannelId { get; set; }
			public long? NotificationGroupId { get; set; }
			public int? Priority { get; set; }
			public bool StopOnMatch { get; set; }
			public bool AllowCombination { get; set; }
			public DateTime? EffectiveFrom { get; set; }
			public DateTime? EffectiveTo { get; set; }
			public string? Status { get; set; }
			public bool IsActive { get; set; }
			public string? TemplateSubject { get; set; }
			public string? TemplateBody { get; set; }
			public string? TemplateContentFormat { get; set; }
			public string? ChannelType { get; set; }
			public string? DeliveryMode { get; set; }
			public long? ProviderConfigId { get; set; }
			public string? ProviderType { get; set; }
			public string? ProviderBaseUrl { get; set; }
			public string? ProviderAuthenticationType { get; set; }
			public long? ProviderKeyVaultItem { get; set; }
			public string? SenderIdentity { get; set; }
		}

		private sealed class NotificationConditionRow
		{
			public long Id { get; set; }
			public long NotificationRule { get; set; }
			public string? ConditionType { get; set; }
			public string? ConditionName { get; set; }
			public string? Operator { get; set; }
			public string? ConditionValue { get; set; }
			public string? SecondValue { get; set; }
			public string? LogicalGroup { get; set; }
			public int? Priority { get; set; }
			public bool IsActive { get; set; }
		}

		private sealed class NotificationRuleRecipientRow
		{
			public long Id { get; set; }
			public long NotificationRule { get; set; }
			public string? RecipientSource { get; set; }
			public long? ContactId { get; set; }
			public long? NotificationGroupId { get; set; }
			public string? ExtraRecipientName { get; set; }
			public string? ExtraEmail { get; set; }
			public string? ExtraMobile { get; set; }
			public string? ExtraWhatsApp { get; set; }
			public string? RecipientRole { get; set; }
			public int? Priority { get; set; }
			public bool IsActive { get; set; }
		}

		private class NotificationContactRow
		{
			public long ContactId { get; set; }
			public string? ContactName { get; set; }
			public string? EmailAddress { get; set; }
			public string? MobileNumber { get; set; }
			public string? WhatsAppNumber { get; set; }
			public bool IsPrimary { get; set; }
		}

		private sealed class GroupMemberRow : NotificationContactRow
		{
			public long NotificationGroupId { get; set; }
		}

		private sealed class ResolvedRecipient
		{
			public long? ContactId { get; set; }
			public string? ContactName { get; set; }
			public string? EmailAddress { get; set; }
			public string? MobileNumber { get; set; }
			public string? WhatsAppNumber { get; set; }
		}

		private sealed class KeyVaultItemRow
		{
			public long Id { get; set; }
			public string? SecretReference { get; set; }
			public string? Username { get; set; }
			public string? Password { get; set; }
		}

		private sealed class SmtpSettings
		{
			public string Host { get; set; } = string.Empty;
			public int Port { get; set; }
			public bool EnableSsl { get; set; }
		}

		private sealed class NotificationSendResult
		{
			public bool Success { get; set; }
			public string Status { get; set; } = "FAILED";
			public string Message { get; set; } = string.Empty;
			public string? RequestPayload { get; set; }
			public string? ResponsePayload { get; set; }
			public string? ResponseCode { get; set; }
			public string? ProviderReference { get; set; }
		}
	}
}
