namespace ApiLayerApp.ModelView
{
	public class ProviderEndpointAuthenticationProfile
	{
		public long ProviderEndpointId { get; set; }
		public Guid ProviderId { get; set; }
		public string? ProviderCode { get; set; }
		public string? ProviderEndpointCode { get; set; }

		public string? EndpointAuthenticationTypeCode { get; set; }
		public long? AuthenticationTypeId { get; set; }

		public bool RequireTimestampValidation { get; set; }
		public bool RequireNonceValidation { get; set; }
		public bool ReplayProtectionEnabled { get; set; }
		public int? AllowedClockSkewSeconds { get; set; }

		public long? KeyVaultItemId { get; set; }
		public string? ApiKeySecret { get; set; }
		public string? SharedSecret { get; set; }
		public string? JwtSecret { get; set; }

		public long? CertificateId { get; set; }
		public string? CertificateThumbprint { get; set; }

		public bool IsEnabled { get; set; }
		public string? Status { get; set; }
	}
}