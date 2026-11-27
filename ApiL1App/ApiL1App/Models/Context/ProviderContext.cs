namespace ApiL1App.Models.Context;

public class ProviderContext
{
	public bool IsAuthenticated { get; set; }

	public string ProviderId { get; set; } = string.Empty;
	public string ProviderCode { get; set; } = string.Empty;
	public string ProviderName { get; set; } = string.Empty;
	public string ProviderShortName { get; set; } = string.Empty;
	public string ProviderStatus { get; set; } = string.Empty;

	public long ProviderEndpointId { get; set; }
	public string ProviderEndpointCode { get; set; } = string.Empty;
	public string ProviderEndpointName { get; set; } = string.Empty;
	public string AuthenticationType { get; set; } = string.Empty;
	public string ProviderEndpointBaseUrl { get; set; } = string.Empty;
	public string ProviderEndpointPath { get; set; } = string.Empty;
	public string ProviderEndpointHttpMethod { get; set; } = string.Empty;
	public string ProviderEndpointContentType { get; set; } = string.Empty;
	public long? PayloadFormatId { get; set; }

	public string ProcessingMode { get; set; } = "LOCAL";

	public List<PaymentChannelProfile> PaymentChannels { get; set; } = new();
	public List<ClientAccountProfile> ClientAccounts { get; set; } = new();
	public EndpointPayloadObjectProfile EndpointPayloadObject { get; set; } = new();

	public DateTime AuthenticatedAtUtc { get; set; }
	public string CorrelationId { get; set; } = string.Empty;
}

public class PaymentChannelProfile
{
	public string Id { get; set; } = string.Empty;
	public string Code { get; set; } = string.Empty;
	public string Name { get; set; } = string.Empty;
	public string Reference { get; set; } = string.Empty;
}



public class EndpointPayloadObjectProfile
{
	public long Id { get; set; }
	public string Code { get; set; } = string.Empty;
	public string Name { get; set; } = string.Empty;
	public string ContentType { get; set; } = string.Empty;
	public string FormatType { get; set; } = string.Empty;
	public string Payload { get; set; } = string.Empty;
	public string SchemaVersion { get; set; } = string.Empty;
	public string RootNode { get; set; } = string.Empty;
	public List<EndpointPayloadFieldProfile> Fields { get; set; } = new();
}

public class EndpointPayloadFieldProfile
{
	public long Id { get; set; }
	public long? MappedPaymentEventFieldId { get; set; }
	public string FieldName { get; set; } = string.Empty;
	public string FieldCode { get; set; } = string.Empty;
	public string DisplayName { get; set; } = string.Empty;
	public string FieldPath { get; set; } = string.Empty;
	public string NodeType { get; set; } = string.Empty;
	public string DataType { get; set; } = string.Empty;
	public int? Length { get; set; }
	public int? Precision { get; set; }
	public int? Scale { get; set; }
	public bool Required { get; set; }
	public bool IsKey { get; set; }
	public string? DefaultValue { get; set; }
	public string? EnumValues { get; set; }
	public string? FormatRule { get; set; }
	public int SortOrder { get; set; }
	public string? Description { get; set; }
	public PaymentEventFieldProfile? MappedPaymentEventField { get; set; }
}

public class PaymentEventFieldProfile
{
	public long Id { get; set; }
	public long? ParentField { get; set; }
	public string FieldName { get; set; } = string.Empty;
	public string FieldCode { get; set; } = string.Empty;
	public string DisplayName { get; set; } = string.Empty;
	public string FieldPath { get; set; } = string.Empty;
	public string NodeType { get; set; } = string.Empty;
	public string DataType { get; set; } = string.Empty;
	public int? Length { get; set; }
	public int? Precision { get; set; }
	public int? Scale { get; set; }
	public bool Required { get; set; }
	public bool IsKey { get; set; }
	public string? DefaultValue { get; set; }
	public string? EnumValues { get; set; }
	public string? FormatRule { get; set; }
	public int SortOrder { get; set; }
	public string? Description { get; set; }
}