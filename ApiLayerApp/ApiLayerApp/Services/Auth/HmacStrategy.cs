using System.Security.Cryptography;
using System.Text;
using ApiLayerApp.ModelView;

namespace ApiLayerApp.Services.Auth
{
	public class HmacStrategy : IAuthenticationStrategy
	{
		public string Code => "HMAC";

		public Task<AuthenticationResult> AuthenticateAsync(
			AuthenticationRequest request,
			ProviderEndpointAuthProfile profile,
			HttpContext context,
			CancellationToken cancellationToken)
		{
			request.Parameters.TryGetValue("API_KEY", out var apiKey);
			request.Parameters.TryGetValue("PAYLOAD", out var payload);
			request.Parameters.TryGetValue("SIGNATURE", out var signature);

			if (string.IsNullOrWhiteSpace(apiKey) ||
				string.IsNullOrWhiteSpace(payload) ||
				string.IsNullOrWhiteSpace(signature) ||
				string.IsNullOrWhiteSpace(profile.Secret))
			{
				return Task.FromResult(new AuthenticationResult
				{
					IsAuthenticated = false,
					Message = "Missing HMAC parameters"
				});
			}

			var computed = ComputeHmac(payload, profile.Secret);

			var valid = string.Equals(signature, computed, StringComparison.OrdinalIgnoreCase);

			return Task.FromResult(new AuthenticationResult
			{
				IsAuthenticated = valid,
				Message = valid ? "Authenticated" : "Invalid HMAC signature"
			});
		}

		private static string ComputeHmac(string payload, string secret)
		{
			using var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(secret));
			var hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(payload));
			return Convert.ToHexString(hash);
		}
	}
}