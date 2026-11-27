using System.Security.Cryptography;
using System.Text;
using ApiLayerApp.ModelView;

namespace ApiLayerApp.Services.Auth
{
	public class MtlsSignatureStrategy : IAuthenticationStrategy
	{
		public string Code => "MTLS_SIGNATURE";

		public Task<AuthenticationResult> AuthenticateAsync(
			AuthenticationRequest request,
			ProviderEndpointAuthProfile profile,
			HttpContext context,
			CancellationToken cancellationToken)
		{
			var cert = context.Connection.ClientCertificate;

			var certValid = cert != null &&
							!string.IsNullOrWhiteSpace(profile.CertificateThumbprint) &&
							string.Equals(cert.Thumbprint, profile.CertificateThumbprint, StringComparison.OrdinalIgnoreCase);

			request.Parameters.TryGetValue("PAYLOAD", out var payload);
			request.Parameters.TryGetValue("SIGNATURE", out var signature);

			var sigValid = !string.IsNullOrWhiteSpace(payload) &&
						   !string.IsNullOrWhiteSpace(signature) &&
						   !string.IsNullOrWhiteSpace(profile.Secret) &&
						   string.Equals(signature, ComputeHmac(payload, profile.Secret), StringComparison.OrdinalIgnoreCase);

			var valid = certValid && sigValid;

			return Task.FromResult(new AuthenticationResult
			{
				IsAuthenticated = valid,
				Message = valid ? "Authenticated" : "Invalid certificate or signature"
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