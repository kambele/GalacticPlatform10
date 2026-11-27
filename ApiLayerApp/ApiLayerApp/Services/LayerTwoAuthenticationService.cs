using ApiLayerApp.ModelView;

namespace ApiLayerApp.Services
{
	public class LayerTwoAuthenticationService : ILayerTwoAuthenticationService
	{
		private readonly IAuthenticationService _authenticationService;

		public LayerTwoAuthenticationService(IAuthenticationService authenticationService)
		{
			_authenticationService = authenticationService;
		}

		public Task<AuthenticationResult> AuthenticateAsync(
			AuthenticationRequest request,
			HttpContext context,
			CancellationToken cancellationToken = default)
		{
			return _authenticationService.AuthenticateAsync(
				request,
				context,
				cancellationToken);
		}
	}
}