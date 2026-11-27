namespace ApiLayerApp.ModelView
{
	public class EndpointPayloadObjectDto
	{
		public long Id { get; set; }
		public string? Code { get; set; }
		public string? Name { get; set; }
		public string? ContentType { get; set; }
		public string? FormatType { get; set; }
		public string? Payload { get; set; }
		public string? SchemaVersion { get; set; }
		public string? RootNode { get; set; }

		public List<EndpointPayloadFieldDto> Fields { get; set; } = new();
	}

	public class EndpointPayloadFieldDto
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

		public PaymentEventFieldDto? MappedPaymentEventField { get; set; }
	}

	public class PaymentEventFieldDto
	{
		public long Id { get; set; }
		public long? ParentField { get; set; }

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
	}
}