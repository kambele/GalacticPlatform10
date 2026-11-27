using ApiLayerApp.ModelView;

namespace ApiLayerApp.Services
{
	public interface IConfigurationService
	{
		Task<AuthConfigurationResponse> GetProviderConfigurationAsync(
			string providerCode,
			string clientCode,
			string environment);

		Task<AuthConfigurationResponse> GetClientConfigurationAsync(
			string recipientCode,
			string clientCode,
			string environment);

		Task<AuthConfigurationResponse> GetConfigurationAsync(
			string partyType,
			string partyCode,
			string clientCode,
			string environment);
	}
}
