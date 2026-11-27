using ApiLayerApp.ModelView;

namespace ApiLayerApp.Services
{
	public interface ISecureChannelValidationService
	{
		Task<AuthenticationResult> ValidateAsync(
			ProviderEndpointAuthProfile profile,
			HttpContext context,
			CancellationToken cancellationToken = default);
	}
}
