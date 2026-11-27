namespace ApiLayerApp.ModelView
{
	public class AuthenticationProfile
	{
		public string EndpointCode { get; set; }
		public string Environment { get; set; }
		public bool IsEnabled { get; set; }

		public string AuthenticationCode { get; set; }
		public string SecretReference { get; set; }

		public bool RequireMutualTls { get; set; }
		public bool RequireSignature { get; set; }
		public bool RequireTimestampValidation { get; set; }
		public bool RequireNonceValidation { get; set; }
		public bool ReplayProtectionEnabled { get; set; }
		public int AllowedClockSkewSeconds { get; set; }

		public string AllowedTlsVersion { get; set; }
		public string SigningMode { get; set; }
		public string EncryptionMode { get; set; }

		public string BaseUrl { get; set; }
		public string Path { get; set; }
		public string HttpMethod { get; set; }
		public string ContentType { get; set; }
		public int TimeoutSeconds { get; set; }
		public int RateLimitPerMinute { get; set; }
		public bool SupportsAcknowledgement { get; set; }
		public bool SupportsBatch { get; set; }
		public bool RequiresLayer3 { get; set; }

		public long? PayloadFormatId { get; set; }
		public long? PayloadMappingId { get; set; }

		public string CertificateThumbprint { get; set; }
		public bool CertificateIsActive { get; set; }
		public bool CertificateIsRevoked { get; set; }
	}
}
