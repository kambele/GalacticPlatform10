using ApiLayerApp.ModelView;

namespace ApiLayerApp.Services.Auth
{
	public class ApiKeyStrategy : IAuthenticationStrategy
	{
		public string Code => "API_KEY";

		public Task<AuthenticationResult> AuthenticateAsync(
			AuthenticationRequest request,
			ProviderEndpointAuthProfile profile,
			HttpContext context,
			CancellationToken cancellationToken)
		{
			request.Parameters.TryGetValue("API_KEY", out var apiKey);

			var valid = !string.IsNullOrWhiteSpace(apiKey) &&
						string.Equals(apiKey, profile.ApiKey, StringComparison.Ordinal);

			return Task.FromResult(new AuthenticationResult
			{
				IsAuthenticated = valid,
				Message = valid ? "Authenticated" : "Invalid API key"
			});
		}
	}
}