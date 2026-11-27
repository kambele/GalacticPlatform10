using ApiLayerApp.ModelView;

namespace ApiLayerApp.Services.Auth
{
	public class MtlsStrategy : IAuthenticationStrategy
	{
		public string Code => "MTLS";

		public Task<AuthenticationResult> AuthenticateAsync(
			AuthenticationRequest request,
			ProviderEndpointAuthProfile profile,
			HttpContext context,
			CancellationToken cancellationToken)
		{
			var cert = context.Connection.ClientCertificate;

			var valid = cert != null &&
						!string.IsNullOrWhiteSpace(profile.CertificateThumbprint) &&
						string.Equals(cert.Thumbprint, profile.CertificateThumbprint, StringComparison.OrdinalIgnoreCase);

			return Task.FromResult(new AuthenticationResult
			{
				IsAuthenticated = valid,
				Message = valid ? "Authenticated" : "Invalid client certificate"
			});
		}
	}
}