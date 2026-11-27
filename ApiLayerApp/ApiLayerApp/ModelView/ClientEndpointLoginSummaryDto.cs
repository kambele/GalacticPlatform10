namespace ApiLayerApp.ModelView
{
	public sealed class ClientEndpointLoginSummaryDto
	{
		public long Id { get; set; }
		public string? Code { get; set; }
		public string? Name { get; set; }
		public string? BaseUrl { get; set; }
		public string? Path { get; set; }
		public string? HttpMethod { get; set; }
		public string? ContentType { get; set; }
	}
}
