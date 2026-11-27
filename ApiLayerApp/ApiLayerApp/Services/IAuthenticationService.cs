using ApiLayerApp.ModelView;

namespace ApiLayerApp.Services
{
	public interface IAuthenticationService
	{
		Task<AuthenticationResult> AuthenticateAsync(
			AuthenticationRequest request,
			HttpContext context,
			CancellationToken cancellationToken = default);

		Task<AuthenticationResult> AuthenticateClientAsync(
			AuthenticationRequest request,
			HttpContext context,
			CancellationToken cancellationToken = default);
	}
}
