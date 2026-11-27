using ApiLayerApp.ModelView;

namespace ApiLayerApp.Services.Auth
{
	public interface IAuthenticationStrategy
	{
		string Code { get; }

		Task<AuthenticationResult> AuthenticateAsync(
			AuthenticationRequest request,
			ProviderEndpointAuthProfile profile,
			HttpContext context,
			CancellationToken cancellationToken);
	}
}