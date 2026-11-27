using ApiL1App.Models.Context;

namespace ApiL1App.Models.Auth
{
	public class BootstrapAuthResponse
	{
		public string Status { get; set; } = string.Empty;
		public string ProviderId { get; set; } = string.Empty;
		public string ProviderName { get; set; } = string.Empty;
		public List<string> PaymentChannels { get; set; } = new();
		public List<ClientAccountProfile> ClientAccounts { get; set; } = new();
		public DateTime AuthenticatedAtUtc { get; set; }
	}
}
