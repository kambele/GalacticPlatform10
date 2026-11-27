using ApiLayerApp.ModelView;

namespace ApiLayerApp.Services.Auth
{
	public class BearerTokenStrategy : IAuthenticationStrategy
	{
		public string Code => "BEARER_TOKEN";

		public Task<AuthenticationResult> AuthenticateAsync(
			AuthenticationRequest request,
			ProviderEndpointAuthProfile profile,
			HttpContext context,
			CancellationToken cancellationToken)
		{
			request.Parameters.TryGetValue("TOKEN", out var token);

			var valid = !string.IsNullOrWhiteSpace(token) &&
						string.Equals(token, profile.Secret, StringComparison.Ordinal);

			return Task.FromResult(new AuthenticationResult
			{
				IsAuthenticated = valid,
				Message = valid ? "Authenticated" : "Invalid bearer token"
			});
		}
	}
}