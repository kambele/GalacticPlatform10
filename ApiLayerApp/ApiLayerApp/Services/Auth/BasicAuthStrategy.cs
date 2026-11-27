using ApiLayerApp.ModelView;

namespace ApiLayerApp.Services.Auth
{
	public class BasicAuthStrategy : IAuthenticationStrategy
	{
		public string Code => "BASIC_AUTH";

		public Task<AuthenticationResult> AuthenticateAsync(
			AuthenticationRequest request,
			ProviderEndpointAuthProfile profile,
			HttpContext context,
			CancellationToken cancellationToken)
		{
			request.Parameters.TryGetValue("USERNAME", out var username);
			request.Parameters.TryGetValue("PASSWORD", out var password);

			var valid =
				!string.IsNullOrWhiteSpace(username) &&
				!string.IsNullOrWhiteSpace(password) &&
				string.Equals(username, profile.Username, StringComparison.Ordinal) &&
				string.Equals(password, profile.Password, StringComparison.Ordinal);

			return Task.FromResult(new AuthenticationResult
			{
				IsAuthenticated = valid,
				Message = valid ? "Authenticated" : "Invalid username or password"
			});
		}
	}
}