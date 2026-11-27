using ApiL1App.Models.Context;

namespace ApiL1App.Models.Config
{
	public class ProviderProfileOptions
	{
		public string ProviderId { get; set; } = string.Empty;
		public string ProviderName { get; set; } = string.Empty;
		public List<string> PaymentChannels { get; set; } = new();
		public List<ClientAccountProfile> ClientAccounts { get; set; } = new();
	}
}
