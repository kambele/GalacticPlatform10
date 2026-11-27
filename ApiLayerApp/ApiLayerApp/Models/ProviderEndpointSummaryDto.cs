namespace ApiLayerApp.ModelView
{
	public class ProviderEndpointSummaryDto
	{
		public long Id { get; set; }
		public string? Code { get; set; }
		public string? Name { get; set; }
		public string? AuthenticationType { get; set; }
		public string? BaseUrl { get; set; }
		public string? Path { get; set; }
		public string? HttpMethod { get; set; }
		public string? ContentType { get; set; }
		public long? PayloadFormatId { get; set; }
		public string? ProcessingMode { get; set; }
		public long? SecureChannelId { get; set; }
	}
}
