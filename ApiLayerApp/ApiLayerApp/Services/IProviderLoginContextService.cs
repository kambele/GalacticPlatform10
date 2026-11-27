using ApiLayerApp.ModelView;

namespace ApiLayerApp.Services
{
	public interface IProviderLoginContextService
	{
		Task<ProviderLoginResponse> BuildAsync(
			long providerEndpointId,
			Guid providerId,
			string authenticationType,
			string correlationId,
			CancellationToken cancellationToken = default);
	}
}