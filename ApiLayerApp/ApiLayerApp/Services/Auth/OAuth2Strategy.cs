using ApiLayerApp.ModelView;

namespace ApiLayerApp.Services.Auth
{
	public class OAuth2Strategy : IAuthenticationStrategy
	{
		public string Code => "OAUTH2";

		public Task<AuthenticationResult> AuthenticateAsync(
			AuthenticationRequest request,
			ProviderEndpointAuthProfile profile,
			HttpContext context,
			CancellationToken cancellationToken)
		{
			request.Parameters.TryGetValue("ACCESS_TOKEN", out var token);

			var valid = !string.IsNullOrWhiteSpace(token) &&
						string.Equals(token, profile.Secret, StringComparison.Ordinal);

			return Task.FromResult(new AuthenticationResult
			{
				IsAuthenticated = valid,
				Message = valid ? "Authenticated" : "Invalid OAuth2 access token"
			});
		}
	}
}