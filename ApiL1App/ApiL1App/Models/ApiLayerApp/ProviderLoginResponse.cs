using System.Text.Json.Serialization;

namespace ApiL1App.Models.ApiLayerApp;

public class ProviderLoginResponse
{
	[JsonPropertyName("authenticated")]
	public bool Authenticated { get; set; }

	[JsonPropertyName("message")]
	public string Message { get; set; } = string.Empty;

	[JsonPropertyName("authenticationType")]
	public string AuthenticationType { get; set; } = string.Empty;

	[JsonPropertyName("correlationId")]
	public string CorrelationId { get; set; } = string.Empty;

	[JsonPropertyName("provider")]
	public ProviderInfo Provider { get; set; } = new();

	[JsonPropertyName("providerEndpoint")]
	public ProviderEndpointInfo ProviderEndpoint { get; set; } = new();

	[JsonPropertyName("secureChannel")]
	public SecureChannelInfo? SecureChannel { get; set; }

	[JsonPropertyName("paymentChannels")]
	public List<PaymentChannelInfo> PaymentChannels { get; set; } = new();

	[JsonPropertyName("clientAccounts")]
	public List<ClientAccountInfo> ClientAccounts { get; set; } = new();

	[JsonPropertyName("endpointPayloadObject")]
	public EndpointPayloadObjectInfo EndpointPayloadObject { get; set; } = new();
}

public class ProviderInfo
{
	[JsonPropertyName("id")]
	public string Id { get; set; } = string.Empty;

	[JsonPropertyName("code")]
	public string Code { get; set; } = string.Empty;

	[JsonPropertyName("name")]
	public string Name { get; set; } = string.Empty;

	[JsonPropertyName("shortName")]
	public string ShortName { get; set; } = string.Empty;

	[JsonPropertyName("status")]
	public string Status { get; set; } = string.Empty;
}

public class ProviderEndpointInfo
{
	[JsonPropertyName("id")]
	public long Id { get; set; }

	[JsonPropertyName("code")]
	public string Code { get; set; } = string.Empty;

	[JsonPropertyName("name")]
	public string Name { get; set; } = string.Empty;

	[JsonPropertyName("authenticationType")]
	public string AuthenticationType { get; set; } = string.Empty;

	[JsonPropertyName("baseUrl")]
	public string BaseUrl { get; set; } = string.Empty;

	[JsonPropertyName("path")]
	public string Path { get; set; } = string.Empty;

	[JsonPropertyName("httpMethod")]
	public string HttpMethod { get; set; } = string.Empty;

	[JsonPropertyName("contentType")]
	public string ContentType { get; set; } = string.Empty;

	[JsonPropertyName("payloadFormatId")]
	public long? PayloadFormatId { get; set; }

	[JsonPropertyName("processingMode")]
	public string ProcessingMode { get; set; } = "LOCAL";

	[JsonPropertyName("secureChannelId")]
	public long? SecureChannelId { get; set; }
}

public class SecureChannelInfo
{
	[JsonPropertyName("id")]
	public long Id { get; set; }

	[JsonPropertyName("code")]
	public string Code { get; set; } = string.Empty;

	[JsonPropertyName("channelType")]
	public string ChannelType { get; set; } = string.Empty;

	[JsonPropertyName("baseUrl")]
	public string BaseUrl { get; set; } = string.Empty;

	[JsonPropertyName("port")]
	public int? Port { get; set; }

	[JsonPropertyName("transportMode")]
	public string TransportMode { get; set; } = string.Empty;

	[JsonPropertyName("authenticationType")]
	public string AuthenticationType { get; set; } = "NONE";

	[JsonPropertyName("parameters")]
	public Dictionary<string, string> Parameters { get; set; } =
		new(StringComparer.OrdinalIgnoreCase);

	[JsonPropertyName("requireTimestampValidation")]
	public bool RequireTimestampValidation { get; set; }

	[JsonPropertyName("requireNonceValidation")]
	public bool RequireNonceValidation { get; set; }

	[JsonPropertyName("replayProtectionEnabled")]
	public bool ReplayProtectionEnabled { get; set; }

	[JsonPropertyName("allowedSkewSeconds")]
	public int AllowedSkewSeconds { get; set; }

	[JsonPropertyName("sessionTimeoutSeconds")]
	public int SessionTimeoutSeconds { get; set; }

	[JsonPropertyName("ipRestrictionEnabled")]
	public bool IpRestrictionEnabled { get; set; }

	[JsonPropertyName("allowedIpRanges")]
	public string? AllowedIpRanges { get; set; }

	[JsonPropertyName("allowedTlsVersion")]
	public string? AllowedTlsVersion { get; set; }

	[JsonPropertyName("clientCertificateReference")]
	public string? ClientCertificateReference { get; set; }

	[JsonPropertyName("clientCertificatePassword")]
	public string? ClientCertificatePassword { get; set; }
}

public class PaymentChannelInfo
{
	[JsonPropertyName("id")]
	public string Id { get; set; } = string.Empty;

	[JsonPropertyName("code")]
	public string Code { get; set; } = string.Empty;

	[JsonPropertyName("name")]
	public string Name { get; set; } = string.Empty;

	[JsonPropertyName("reference")]
	public string Reference { get; set; } = string.Empty;
}

public class ClientAccountInfo
{
	[JsonPropertyName("id")]
	public string ClientAccountId { get; set; } = string.Empty;

	[JsonPropertyName("clientId")]
	public string ClientId { get; set; } = string.Empty;

	[JsonPropertyName("clientName")]
	public string ClientName { get; set; } = string.Empty;

	[JsonPropertyName("accountIdentifier")]
	public string AccountIdentifier { get; set; } = string.Empty;

	[JsonPropertyName("accountName")]
	public string AccountName { get; set; } = string.Empty;

	[JsonPropertyName("currencyCode")]
	public string CurrencyCode { get; set; } = string.Empty;

	[JsonPropertyName("isActive")]
	public bool IsActive { get; set; }
}

public class EndpointPayloadObjectInfo
{
	[JsonPropertyName("id")]
	public long Id { get; set; }

	[JsonPropertyName("code")]
	public string Code { get; set; } = string.Empty;

	[JsonPropertyName("name")]
	public string Name { get; set; } = string.Empty;

	[JsonPropertyName("contentType")]
	public string ContentType { get; set; } = string.Empty;

	[JsonPropertyName("formatType")]
	public string FormatType { get; set; } = string.Empty;

	[JsonPropertyName("payload")]
	public string Payload { get; set; } = string.Empty;

	[JsonPropertyName("schemaVersion")]
	public string SchemaVersion { get; set; } = string.Empty;

	[JsonPropertyName("rootNode")]
	public string RootNode { get; set; } = string.Empty;

	[JsonPropertyName("fields")]
	public List<EndpointPayloadFieldInfo> Fields { get; set; } = new();
}

public class EndpointPayloadFieldInfo
{
	[JsonPropertyName("id")]
	public long Id { get; set; }

	[JsonPropertyName("mappedPaymentEventFieldId")]
	public long? MappedPaymentEventFieldId { get; set; }

	[JsonPropertyName("fieldName")]
	public string FieldName { get; set; } = string.Empty;

	[JsonPropertyName("fieldCode")]
	public string FieldCode { get; set; } = string.Empty;

	[JsonPropertyName("displayName")]
	public string DisplayName { get; set; } = string.Empty;

	[JsonPropertyName("fieldPath")]
	public string FieldPath { get; set; } = string.Empty;

	[JsonPropertyName("nodeType")]
	public string NodeType { get; set; } = string.Empty;

	[JsonPropertyName("dataType")]
	public string DataType { get; set; } = string.Empty;

	[JsonPropertyName("length")]
	public int? Length { get; set; }

	[JsonPropertyName("precision")]
	public int? Precision { get; set; }

	[JsonPropertyName("scale")]
	public int? Scale { get; set; }

	[JsonPropertyName("required")]
	public bool Required { get; set; }

	[JsonPropertyName("isKey")]
	public bool IsKey { get; set; }

	[JsonPropertyName("defaultValue")]
	public string? DefaultValue { get; set; }

	[JsonPropertyName("enumValues")]
	public string? EnumValues { get; set; }

	[JsonPropertyName("formatRule")]
	public string? FormatRule { get; set; }

	[JsonPropertyName("sortOrder")]
	public int SortOrder { get; set; }

	[JsonPropertyName("description")]
	public string? Description { get; set; }

	[JsonPropertyName("mappedPaymentEventField")]
	public PaymentEventFieldInfo? MappedPaymentEventField { get; set; }
}

public class PaymentEventFieldInfo
{
	[JsonPropertyName("id")]
	public long Id { get; set; }

	[JsonPropertyName("parentField")]
	public long? ParentField { get; set; }

	[JsonPropertyName("fieldName")]
	public string FieldName { get; set; } = string.Empty;

	[JsonPropertyName("fieldCode")]
	public string FieldCode { get; set; } = string.Empty;

	[JsonPropertyName("displayName")]
	public string DisplayName { get; set; } = string.Empty;

	[JsonPropertyName("fieldPath")]
	public string FieldPath { get; set; } = string.Empty;

	[JsonPropertyName("nodeType")]
	public string NodeType { get; set; } = string.Empty;

	[JsonPropertyName("dataType")]
	public string DataType { get; set; } = string.Empty;

	[JsonPropertyName("length")]
	public int? Length { get; set; }

	[JsonPropertyName("precision")]
	public int? Precision { get; set; }

	[JsonPropertyName("scale")]
	public int? Scale { get; set; }

	[JsonPropertyName("required")]
	public bool Required { get; set; }

	[JsonPropertyName("isKey")]
	public bool IsKey { get; set; }

	[JsonPropertyName("defaultValue")]
	public string? DefaultValue { get; set; }

	[JsonPropertyName("enumValues")]
	public string? EnumValues { get; set; }

	[JsonPropertyName("formatRule")]
	public string? FormatRule { get; set; }

	[JsonPropertyName("sortOrder")]
	public int SortOrder { get; set; }

	[JsonPropertyName("description")]
	public string? Description { get; set; }
}
