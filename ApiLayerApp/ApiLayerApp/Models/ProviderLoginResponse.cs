namespace ApiLayerApp.ModelView
{
	public class ProviderLoginResponse
	{
		public bool Authenticated { get; set; }
		public string Message { get; set; } = string.Empty;
		public string? AuthenticationType { get; set; }
		public string? CorrelationId { get; set; }

		public ProviderSummaryDto? Provider { get; set; }
		public ProviderEndpointSummaryDto? ProviderEndpoint { get; set; }
		public SecureChannelSummaryDto? SecureChannel { get; set; }

		public List<PaymentChannelSummaryDto> PaymentChannels { get; set; } = new();
		public List<ClientAccountSummaryDto> ClientAccounts { get; set; } = new();

		public EndpointPayloadObjectDto? EndpointPayloadObject { get; set; }
	}
}
