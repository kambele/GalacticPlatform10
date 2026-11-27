using System.Data;
using ApiLayerApp.ModelView;
using Dapper;

namespace ApiLayerApp.Services
{
	public class ProviderLoginContextService : IProviderLoginContextService
	{
		private readonly IDbConnection _db;

		public ProviderLoginContextService(IDbConnection db)
		{
			_db = db;
		}

		public async Task<ProviderLoginResponse> BuildAsync(
			long providerEndpointId,
			Guid providerId,
			string authenticationType,
			string correlationId,
			CancellationToken cancellationToken = default)
		{
			var provider = await _db.QueryFirstOrDefaultAsync<ProviderSummaryDto>(
				new CommandDefinition(@"
SELECT TOP 1
    fp.id AS Id,
    fp.reference AS Code,
    fp.registered_name AS Name,
    fp.short_name AS ShortName,
    fp.status AS Status
FROM financial_providers fp
WHERE fp.id = @ProviderId
", new { ProviderId = providerId }, cancellationToken: cancellationToken));

			var endpoint = await _db.QueryFirstOrDefaultAsync<ProviderEndpointSummaryDto>(
				new CommandDefinition(@"
SELECT TOP 1
    pe.id AS Id,
    pe.endpoint_code AS Code,
    pe.endpoint_name AS Name,
    at.code AS AuthenticationType,
    pe.base_url AS BaseUrl,
    pe.path AS Path,
    pe.http_method AS HttpMethod,
    pe.content_type AS ContentType,
    pe.payload_format AS PayloadFormatId,
    pe.processing_mode AS ProcessingMode,
    pe.secure_channel AS SecureChannelId
FROM provider_endpoints pe
LEFT JOIN authentication_types at
    ON pe.authentication_type = at.id
WHERE pe.id = @ProviderEndpointId
", new { ProviderEndpointId = providerEndpointId }, cancellationToken: cancellationToken));

			SecureChannelSummaryDto? secureChannel = null;

			if (endpoint?.SecureChannelId != null)
			{
				var row = await _db.QueryFirstOrDefaultAsync<SecureChannelContextRow>(
					new CommandDefinition(@"
SELECT TOP 1
    sc.id AS Id,
    sc.code AS Code,
    sc.channel_type AS ChannelType,
    sc.base_url AS BaseUrl,
    sc.port AS Port,
    sc.transport_mode AS TransportMode,
    at.code AS AuthenticationType,
    ISNULL(sc.require_timestamp_validation, 0) AS RequireTimestampValidation,
    ISNULL(sc.require_nonce_validation, 0) AS RequireNonceValidation,
    ISNULL(sc.replay_protection_enabled, 0) AS ReplayProtectionEnabled,
    ISNULL(sc.allowed_skew_seconds, 0) AS AllowedSkewSeconds,
    ISNULL(sc.session_timeout_seconds, 0) AS SessionTimeoutSeconds,
    ISNULL(sc.ip_restriction_enabled, 0) AS IpRestrictionEnabled,
    sc.allowed_ip_ranges AS AllowedIpRanges,
    CAST(sc.allow_tls_version AS varchar(50)) AS AllowedTlsVersion,
    cert.vault_reference AS ClientCertificateReference,
    cert.password AS ClientCertificatePassword,
    auth.secret_reference AS SecretReference,
    auth.username AS Username,
    auth.password AS Password
FROM secure_channels sc
LEFT JOIN authentication_types at
    ON sc.authentication_type = at.id
LEFT JOIN key_vault_items auth
    ON sc.signing_key = auth.id
   AND ISNULL(auth.is_deleted, 0) = 0
LEFT JOIN key_vault_items cert
    ON sc.client_certificate = cert.id
   AND ISNULL(cert.is_deleted, 0) = 0
WHERE sc.id = @Id
  AND ISNULL(sc.is_deleted, 0) = 0
  AND ISNULL(sc.is_active, 1) = 1
", new { Id = endpoint.SecureChannelId.Value }, cancellationToken: cancellationToken));

				if (row != null)
				{
					secureChannel = new SecureChannelSummaryDto
					{
						Id = row.Id,
						Code = row.Code,
						ChannelType = row.ChannelType,
						BaseUrl = row.BaseUrl,
						Port = row.Port,
						TransportMode = row.TransportMode,
						AuthenticationType = NormalizeAuthType(row.AuthenticationType),
						Parameters = BuildParameters(
							row.AuthenticationType,
							row.SecretReference,
							row.Username,
							row.Password),
						RequireTimestampValidation = row.RequireTimestampValidation,
						RequireNonceValidation = row.RequireNonceValidation,
						ReplayProtectionEnabled = row.ReplayProtectionEnabled,
						AllowedSkewSeconds = row.AllowedSkewSeconds,
						SessionTimeoutSeconds = row.SessionTimeoutSeconds,
						IpRestrictionEnabled = row.IpRestrictionEnabled,
						AllowedIpRanges = row.AllowedIpRanges,
						AllowedTlsVersion = row.AllowedTlsVersion,
						ClientCertificateReference = row.ClientCertificateReference,
						ClientCertificatePassword = row.ClientCertificatePassword
					};
				}
			}

			var paymentChannels = (await _db.QueryAsync<PaymentChannelSummaryDto>(
				new CommandDefinition(@"
SELECT
    pc.id AS Id,
    pc.channel_code AS Code,
    pc.channel_name AS Name,
    pc.reference AS Reference
FROM payment_channels pc
WHERE pc.financial_provider = @ProviderId
  AND ISNULL(pc.is_deleted, 0) = 0
  AND ISNULL(pc.is_active, 1) = 1
ORDER BY pc.channel_name
", new { ProviderId = providerId }, cancellationToken: cancellationToken))).ToList();

			var clientAccounts = (await _db.QueryAsync<ClientAccountSummaryDto>(
				new CommandDefinition(@"
SELECT
    ca.id AS Id,
    ca.client AS ClientId,
    c.client_name AS ClientName,
    ca.account_identifier AS AccountIdentifier,
    ca.account_name AS AccountName,
    ca.curreny_code AS CurrencyCode,
    ISNULL(ca.is_active, 1) AS IsActive
FROM client_accounts ca
LEFT JOIN clients c
    ON ca.client = c.id
WHERE ca.financial_provider = @ProviderId
  AND ISNULL(ca.is_deleted, 0) = 0
ORDER BY c.client_name, ca.account_identifier
", new { ProviderId = providerId }, cancellationToken: cancellationToken))).ToList();

			EndpointPayloadObjectDto? endpointPayloadObject = null;

			if (endpoint?.PayloadFormatId != null)
			{
				var payloadObject = await _db.QueryFirstOrDefaultAsync<EndpointPayloadObjectDto>(
					new CommandDefinition(@"
SELECT TOP 1
    pf.id AS Id,
    pf.code AS Code,
    pf.name AS Name,
    pf.content_type AS ContentType,
    pf.format_type AS FormatType,
    pf.payload AS Payload,
    pf.schema_version AS SchemaVersion,
    pf.root_node AS RootNode
FROM payload_formats pf
WHERE pf.id = @PayloadFormatId
  AND ISNULL(pf.is_deleted, 0) = 0
", new { PayloadFormatId = endpoint.PayloadFormatId }, cancellationToken: cancellationToken));

				if (payloadObject != null)
				{
					var fieldRows = (await _db.QueryAsync<EndpointPayloadFieldFlatRow>(
						new CommandDefinition(@"
SELECT
    pff.id AS Id,
    pff.mapped_payment_event_field AS MappedPaymentEventFieldId,

    pff.field_name AS FieldName,
    pff.field_code AS FieldCode,
    pff.display_name AS DisplayName,
    pff.field_path AS FieldPath,
    pff.node_type AS NodeType,
    pff.data_type AS DataType,
    pff.length AS Length,
    pff.precision AS Precision,
    pff.scale AS Scale,
    ISNULL(pff.required, 0) AS Required,
    pff.is_key AS IsKey,
    pff.default_value AS DefaultValue,
    pff.enum_values AS EnumValues,
    pff.format_rule AS FormatRule,
    pff.sort_order AS SortOrder,
    pff.description AS Description,

    pef.id AS PaymentEventField_Id,
    pef.parent_field AS PaymentEventField_ParentField,
    pef.field_name AS PaymentEventField_FieldName,
    pef.field_code AS PaymentEventField_FieldCode,
    pef.display_name AS PaymentEventField_DisplayName,
    pef.field_path AS PaymentEventField_FieldPath,
    pef.node_type AS PaymentEventField_NodeType,
    pef.data_type AS PaymentEventField_DataType,
    pef.length AS PaymentEventField_Length,
    pef.precision AS PaymentEventField_Precision,
    pef.scale AS PaymentEventField_Scale,
    ISNULL(pef.required, 0) AS PaymentEventField_Required,
    pef.is_key AS PaymentEventField_IsKey,
    pef.default_value AS PaymentEventField_DefaultValue,
    pef.enum_values AS PaymentEventField_EnumValues,
    pef.format_rule AS PaymentEventField_FormatRule,
    pef.sort_order AS PaymentEventField_SortOrder,
    pef.description AS PaymentEventField_Description
FROM payload_format_fields pff
LEFT JOIN payment_event_fields pef
    ON pff.mapped_payment_event_field = pef.id
WHERE pff.payload_format = @PayloadFormatId
  AND ISNULL(pff.is_deleted, 0) = 0
  AND ISNULL(pff.is_active, 1) = 1
ORDER BY ISNULL(pff.sort_order, 999999), pff.id
", new { PayloadFormatId = endpoint.PayloadFormatId }, cancellationToken: cancellationToken))).ToList();

					payloadObject.Fields = fieldRows.Select(x => new EndpointPayloadFieldDto
					{
						Id = x.Id,
						MappedPaymentEventFieldId = x.MappedPaymentEventFieldId,
						FieldName = x.FieldName,
						FieldCode = x.FieldCode,
						DisplayName = x.DisplayName,
						FieldPath = x.FieldPath,
						NodeType = x.NodeType,
						DataType = x.DataType,
						Length = x.Length,
						Precision = x.Precision,
						Scale = x.Scale,
						Required = x.Required,
						IsKey = x.IsKey,
						DefaultValue = x.DefaultValue,
						EnumValues = x.EnumValues,
						FormatRule = x.FormatRule,
						SortOrder = x.SortOrder,
						Description = x.Description,
						MappedPaymentEventField = x.PaymentEventField_Id.HasValue
							? new PaymentEventFieldDto
							{
								Id = x.PaymentEventField_Id.Value,
								ParentField = x.PaymentEventField_ParentField,
								FieldName = x.PaymentEventField_FieldName,
								FieldCode = x.PaymentEventField_FieldCode,
								DisplayName = x.PaymentEventField_DisplayName,
								FieldPath = x.PaymentEventField_FieldPath,
								NodeType = x.PaymentEventField_NodeType,
								DataType = x.PaymentEventField_DataType,
								Length = x.PaymentEventField_Length,
								Precision = x.PaymentEventField_Precision,
								Scale = x.PaymentEventField_Scale,
								Required = x.PaymentEventField_Required ?? false,
								IsKey = x.PaymentEventField_IsKey,
								DefaultValue = x.PaymentEventField_DefaultValue,
								EnumValues = x.PaymentEventField_EnumValues,
								FormatRule = x.PaymentEventField_FormatRule,
								SortOrder = x.PaymentEventField_SortOrder,
								Description = x.PaymentEventField_Description
							}
							: null
					}).ToList();

					endpointPayloadObject = payloadObject;
				}
			}

			return new ProviderLoginResponse
			{
				Authenticated = true,
				Message = "Authenticated",
				AuthenticationType = authenticationType,
				CorrelationId = correlationId,
				Provider = provider,
				ProviderEndpoint = endpoint,
				SecureChannel = secureChannel,
				PaymentChannels = paymentChannels,
				ClientAccounts = clientAccounts,
				EndpointPayloadObject = endpointPayloadObject
			};
		}

		private static string NormalizeAuthType(string? authenticationType)
		{
			return string.IsNullOrWhiteSpace(authenticationType)
				? "NONE"
				: authenticationType.Trim().ToUpperInvariant();
		}

		private static Dictionary<string, string> BuildParameters(
			string? authenticationType,
			string? secretReference,
			string? username,
			string? password)
		{
			var authType = NormalizeAuthType(authenticationType);
			var parameters = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

			switch (authType)
			{
				case "API_KEY":
					if (!string.IsNullOrWhiteSpace(secretReference))
						parameters["API_KEY"] = secretReference;
					break;

				case "BASIC_AUTH":
					if (!string.IsNullOrWhiteSpace(username))
						parameters["USERNAME"] = username;
					if (!string.IsNullOrWhiteSpace(password))
						parameters["PASSWORD"] = password;
					break;

				case "BEARER_TOKEN":
				case "JWT":
					if (!string.IsNullOrWhiteSpace(secretReference))
						parameters["TOKEN"] = secretReference;
					break;

				case "OAUTH2":
					if (!string.IsNullOrWhiteSpace(secretReference))
						parameters["ACCESS_TOKEN"] = secretReference;
					break;

				case "HMAC":
					if (!string.IsNullOrWhiteSpace(secretReference))
					{
						parameters["API_KEY"] = secretReference;
						parameters["SHARED_SECRET"] = secretReference;
					}
					break;
			}

			return parameters;
		}

		private sealed class SecureChannelContextRow
		{
			public long Id { get; set; }
			public string? Code { get; set; }
			public string? ChannelType { get; set; }
			public string? BaseUrl { get; set; }
			public int? Port { get; set; }
			public string? TransportMode { get; set; }
			public string? AuthenticationType { get; set; }
			public bool RequireTimestampValidation { get; set; }
			public bool RequireNonceValidation { get; set; }
			public bool ReplayProtectionEnabled { get; set; }
			public int AllowedSkewSeconds { get; set; }
			public int SessionTimeoutSeconds { get; set; }
			public bool IpRestrictionEnabled { get; set; }
			public string? AllowedIpRanges { get; set; }
			public string? AllowedTlsVersion { get; set; }
			public string? ClientCertificateReference { get; set; }
			public string? ClientCertificatePassword { get; set; }
			public string? SecretReference { get; set; }
			public string? Username { get; set; }
			public string? Password { get; set; }
		}

		private sealed class EndpointPayloadFieldFlatRow
		{
			public long Id { get; set; }
			public long? MappedPaymentEventFieldId { get; set; }
			public string? FieldName { get; set; }
			public string? FieldCode { get; set; }
			public string? DisplayName { get; set; }
			public string? FieldPath { get; set; }
			public string? NodeType { get; set; }
			public string? DataType { get; set; }
			public int? Length { get; set; }
			public int? Precision { get; set; }
			public int? Scale { get; set; }
			public bool Required { get; set; }
			public bool? IsKey { get; set; }
			public string? DefaultValue { get; set; }
			public string? EnumValues { get; set; }
			public string? FormatRule { get; set; }
			public int? SortOrder { get; set; }
			public string? Description { get; set; }
			public long? PaymentEventField_Id { get; set; }
			public long? PaymentEventField_ParentField { get; set; }
			public string? PaymentEventField_FieldName { get; set; }
			public string? PaymentEventField_FieldCode { get; set; }
			public string? PaymentEventField_DisplayName { get; set; }
			public string? PaymentEventField_FieldPath { get; set; }
			public string? PaymentEventField_NodeType { get; set; }
			public string? PaymentEventField_DataType { get; set; }
			public int? PaymentEventField_Length { get; set; }
			public int? PaymentEventField_Precision { get; set; }
			public int? PaymentEventField_Scale { get; set; }
			public bool? PaymentEventField_Required { get; set; }
			public bool? PaymentEventField_IsKey { get; set; }
			public string? PaymentEventField_DefaultValue { get; set; }
			public string? PaymentEventField_EnumValues { get; set; }
			public string? PaymentEventField_FormatRule { get; set; }
			public int? PaymentEventField_SortOrder { get; set; }
			public string? PaymentEventField_Description { get; set; }
		}
	}
}
