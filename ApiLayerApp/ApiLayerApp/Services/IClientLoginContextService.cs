using ApiLayerApp.ModelView;

namespace ApiLayerApp.Services
{
	public interface IClientLoginContextService
	{
		Task<ClientLoginResponse> BuildAsync(
			long clientEndpointId,
			Guid clientId,
			string authenticationType,
			string correlationId,
			CancellationToken cancellationToken = default);
	}
}
