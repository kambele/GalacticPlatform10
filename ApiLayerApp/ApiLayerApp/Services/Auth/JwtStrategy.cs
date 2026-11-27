using ApiLayerApp.ModelView;

namespace ApiLayerApp.Services.Auth
{
	public class JwtStrategy : IAuthenticationStrategy
	{
		public string Code => "JWT";

		public Task<AuthenticationResult> AuthenticateAsync(
			AuthenticationRequest request,
			ProviderEndpointAuthProfile profile,
			HttpContext context,
			CancellationToken cancellationToken)
		{
			request.Parameters.TryGetValue("TOKEN", out var token);

			var valid = !string.IsNullOrWhiteSpace(token);

			return Task.FromResult(new AuthenticationResult
			{
				IsAuthenticated = valid,
				Message = valid ? "Authenticated" : "Missing or invalid JWT token"
			});
		}
	}
}