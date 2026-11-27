namespace ApiLayerApp.ModelView
{
	public sealed class ClientLoginResponse
	{
		public bool Authenticated { get; set; }
		public string Message { get; set; } = string.Empty;
		public string? AuthenticationType { get; set; }
		public string? CorrelationId { get; set; }
		public ClientSummaryDto? Client { get; set; }
		public ClientEndpointLoginSummaryDto? ClientEndpointProfile { get; set; }
	}
}
