using ApiLayerApp.ModelView;

namespace ApiLayerApp.Services
{
	public interface ILayerTwoAuthenticationService
	{
		Task<AuthenticationResult> AuthenticateAsync(
			AuthenticationRequest request,
			HttpContext context,
			CancellationToken cancellationToken = default);
	}
}