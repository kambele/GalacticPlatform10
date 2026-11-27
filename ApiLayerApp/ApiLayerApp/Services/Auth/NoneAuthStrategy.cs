using ApiLayerApp.ModelView;

namespace ApiLayerApp.Services.Auth
{
	public class NoneAuthStrategy : IAuthenticationStrategy
	{
		public string Code => "NONE";

		public Task<AuthenticationResult> AuthenticateAsync(
			AuthenticationRequest request,
			ProviderEndpointAuthProfile profile,
			HttpContext context,
			CancellationToken cancellationToken)
		{
			return Task.FromResult(new AuthenticationResult
			{
				IsAuthenticated = true,
				Message = "Authenticated"
			});
		}
	}
}