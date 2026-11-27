using ApiLayerApp.ModelView;

namespace ApiLayerApp.Services
{
	public interface IAuthenticationRepository
	{
		Task<ProviderEndpointAuthProfile?> GetProviderEndpointAuthenticationProfileAsync(
			string providerEndpointCode,
			CancellationToken cancellationToken = default);

		Task<ClientEndpointAuthProfile?> GetClientEndpointAuthenticationProfileAsync(
			string clientEndpointCode,
			CancellationToken cancellationToken = default);
	}
}
