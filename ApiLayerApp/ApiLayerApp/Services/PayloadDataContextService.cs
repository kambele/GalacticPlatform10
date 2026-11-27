using System.Data;
using ApiLayerApp.ModelView;
using Dapper;

namespace ApiLayerApp.Services
{
	public class PayloadDataContextService : IPayloadDataContextService
	{
		private readonly IDbConnection _db;

		public PayloadDataContextService(IDbConnection db)
		{
			_db = db;
		}

		public async Task<PayloadDataContext> BuildAsync(
			long paymentEventId,
			long clientEndpointId,
			CancellationToken cancellationToken = default)
		{
			var context = new PayloadDataContext();

			var row = await _db.QueryFirstOrDefaultAsync(
				new CommandDefinition(@"
SELECT TOP 1
    pe.id AS payment_events_id,
    pe.event_id AS payment_events_event_id,
    pe.raw_notification AS payment_events_raw_notification,
    pe.provider_event_id AS payment_events_provider_event_id,
    pe.channel AS payment_events_channel,
    pe.event_type AS payment_events_event_type,
    pet.name AS payment_event_types_name,
    pet.code AS payment_event_types_code,
    pet.reference AS payment_event_types_reference,
    pet.category AS payment_event_types_category,
    pet.direction AS payment_event_types_direction,
    pe.amount AS payment_events_amount,
    pe.currency AS payment_events_currency,
    pe.currency_id AS payment_events_currency_id,
    pe.client_account AS payment_events_client_account,
    pe.payment_channel AS payment_events_payment_channel,
    pe.value_date AS payment_events_value_date,
    pe.posted_at AS payment_events_posted_at,
    pe.external_reference AS payment_events_external_reference,
    pe.institution_reference AS payment_events_institution_reference,
    pe.narration AS payment_events_narration,
    pe.payer_name AS payment_events_payer_name,
    pe.payer_account_masked AS payment_events_payer_account_masked,
    pe.payer_bank_code AS payment_events_payer_bank_code,
    pe.payee_name AS payment_events_payee_name,
    pe.payee_account_masked AS payment_events_payee_account_masked,
    pe.risk_score AS payment_events_risk_score,
    pe.risk_flags AS payment_events_risk_flags,
    pe.status AS payment_events_status,
    pe.status_reason AS payment_events_status_reason,
    pe.route_status AS payment_events_route_status,
    pe.delivery_status AS payment_events_delivery_status,
    pe.is_reversed AS payment_events_is_reversed,
    pe.reversal_reference AS payment_events_reversal_reference,
    pe.is_reconciled AS payment_events_is_reconciled,
    pe.correlation_id AS payment_events_correlation_id,
    pe.trace_id AS payment_events_trace_id,
    pe.created_at AS payment_events_created_at,
    pe.updated_at AS payment_events_updated_at,
    pe.description AS payment_events_description,
    pe.provider AS payment_events_provider,
    pe.client AS payment_events_client,

    rn.id AS raw_notifications_id,
    rn.provider_endpoint AS raw_notifications_provider_endpoint,
    rn.received_at AS raw_notifications_received_at,
    rn.http_method AS raw_notifications_http_method,
    rn.content_type AS raw_notifications_content_type,
    rn.source_ip AS raw_notifications_source_ip,
    rn.headers AS raw_notifications_headers,
    rn.payload_body AS raw_notifications_payload_body,
    rn.payload_hash AS raw_notifications_payload_hash,
    rn.payload_size_bytes AS raw_notifications_payload_size_bytes,
    rn.signature_valid AS raw_notifications_signature_valid,
    rn.signature_error AS raw_notifications_signature_error,
    rn.ip_validation_passed AS raw_notifications_ip_validation_passed,
    rn.schema_validation_passed AS raw_notifications_schema_validation_passed,
    rn.correlation_id AS raw_notifications_correlation_id,
    rn.trace_id AS raw_notifications_trace_id,
    rn.provider_event_id AS raw_notifications_provider_event_id,
    rn.external_reference AS raw_notifications_external_reference,
    rn.institution_reference AS raw_notifications_institution_reference,
    rn.amount AS raw_notifications_amount,
    rn.currency AS raw_notifications_currency,
    rn.event_date AS raw_notifications_event_date,
    rn.processing_status AS raw_notifications_processing_status,
    rn.validation_status AS raw_notifications_validation_status,
    rn.error_message AS raw_notifications_error_message,
    rn.is_duplicate AS raw_notifications_is_duplicate,
    rn.duplicate_of AS raw_notifications_duplicate_of,
    rn.created_at AS raw_notifications_created_at,
    rn.description AS raw_notifications_description,
    rn.provider AS raw_notifications_provider,

    c.id AS clients_id,
    c.reference AS clients_reference,
    c.client_type AS clients_client_type,
    c.industry_type AS clients_industry_type,
    c.client_name AS clients_client_name,
    c.registered_name AS clients_registered_name,
    c.client_short_name AS clients_client_short_name,
    c.contact_person AS clients_contact_person,
    c.contact_number AS clients_contact_number,
    c.contact_email_address AS clients_contact_email_address,
    c.website AS clients_website,
    c.risktier AS clients_risktier,
    c.status AS clients_status,
    c.onboarding_status AS clients_onboarding_status,
    c.default_curreny AS clients_default_curreny,
    c.description AS clients_description,

    fp.id AS financial_providers_id,
    fp.reference AS financial_providers_reference,
    fp.registered_name AS financial_providers_registered_name,
    fp.short_name AS financial_providers_short_name,
    fp.provider_type AS financial_providers_provider_type,
    fp.default_currency AS financial_providers_default_currency,
    fp.company_registration AS financial_providers_company_registration,
    fp.vat_registration AS financial_providers_vat_registration,
    fp.contact_person AS financial_providers_contact_person,
    fp.contact_number AS financial_providers_contact_number,
    fp.contact_email_address AS financial_providers_contact_email_address,
    fp.website AS financial_providers_website,
    fp.status AS financial_providers_status,

    er.id AS event_routes_id,
    er.client_endpoint AS event_routes_client_endpoint,
    er.client AS event_routes_client,
    er.route_mode AS event_routes_route_mode,
    er.route_rule_name AS event_routes_route_rule_name,
    er.route_rule_code AS event_routes_route_rule_code,
    er.route_priority AS event_routes_route_priority,
    er.match_details AS event_routes_match_details,
    er.route_status AS event_routes_route_status,
    er.failure_reason AS event_routes_failure_reason,
    er.is_selected AS event_routes_is_selected,
    er.requires_layer_3 AS event_routes_requires_layer_3,
    er.routing_started_at AS event_routes_routing_started_at,
    er.routed_at AS event_routes_routed_at,
    er.created_at AS event_routes_created_at,
    er.description AS event_routes_description,

    ce.id AS client_endpoints_id,
    ce.client AS client_endpoints_client,
    ce.name AS client_endpoints_name,
    ce.code AS client_endpoints_code,
    ce.endpoint_type AS client_endpoints_endpoint_type,
    ce.environment AS client_endpoints_environment,
    ce.base_url AS client_endpoints_base_url,
    ce.path AS client_endpoints_path,
    ce.http_method AS client_endpoints_http_method,
    ce.content_type AS client_endpoints_content_type,
    ce.payload_format AS client_endpoints_payload_format,
    ce.retry_policy AS client_endpoints_retry_policy,
    ce.requires_layer_3 AS client_endpoints_requires_layer_3,
    ce.is_primary AS client_endpoints_is_primary,
    ce.supports_acknowledgement AS client_endpoints_supports_acknowledgement,
    ce.supports_batch AS client_endpoints_supports_batch,
    ce.require_mutual_tls AS client_endpoints_require_mutual_tls,
    ce.require_signature AS client_endpoints_require_signature,
    ce.require_encryption AS client_endpoints_require_encryption,
    ce.require_timestamp_validation AS client_endpoints_require_timestamp_validation,
    ce.require_nonce_validation AS client_endpoints_require_nonce_validation,
    ce.replay_protection_enabled AS client_endpoints_replay_protection_enabled,
    ce.allowed_clock_skew_seconds AS client_endpoints_allowed_clock_skew_seconds,
    ce.max_payload_size_kb AS client_endpoints_max_payload_size_kb,
    ce.allowed_tls_version AS client_endpoints_allowed_tls_version,
    ce.status AS client_endpoints_status,
    ce.is_enabled AS client_endpoints_is_enabled,
    ce.description AS client_endpoints_description,

    ca.id AS client_accounts_id,
    ca.reference AS client_accounts_reference,
    ca.account_type AS client_accounts_account_type,
    ca.account_name AS client_accounts_account_name,
    ca.account_identifier AS client_accounts_account_identifier,
    ca.curreny_code AS client_accounts_curreny_code,
    ca.is_active AS client_accounts_is_active,
    ca.client AS client_accounts_client,
    ca.financial_provider AS client_accounts_financial_provider,
    ca.note AS client_accounts_note

FROM payment_events pe
LEFT JOIN raw_notifications rn
    ON pe.raw_notification = rn.id
LEFT JOIN payment_event_types pet
    ON pe.event_type = pet.id
LEFT JOIN clients c
    ON pe.client = c.id
LEFT JOIN financial_providers fp
    ON pe.provider = fp.id
LEFT JOIN event_routes er
    ON er.payment_event = pe.id
   AND ISNULL(er.is_selected, 0) = 1
LEFT JOIN client_endpoints ce
    ON ce.id = @ClientEndpointId
LEFT JOIN client_accounts ca
    ON ca.id = pe.client_account
WHERE pe.id = @PaymentEventId
", new
				{
					PaymentEventId = paymentEventId,
					ClientEndpointId = clientEndpointId
				}, cancellationToken: cancellationToken));

			if (row == null)
				return context;

			foreach (var pair in (IDictionary<string, object>)row)
			{
				context.Values[pair.Key] = pair.Value;
			}

			context.Values["now_utc"] = DateTime.UtcNow;
			context.Values["now_local"] = DateTime.Now;
			context.Values["guid_new"] = Guid.NewGuid().ToString("D");

			return context;
		}
	}
}
