namespace ApiLayerApp.ModelView
{
	public sealed class ClientEndpointAuthProfile
	{
		public long ClientEndpointId { get; set; }
		public Guid ClientId { get; set; }

		public string? ClientCode { get; set; }
		public string? ClientName { get; set; }
		public string? EndpointCode { get; set; }
		public string? EndpointName { get; set; }

		public string? AuthTypeCode { get; set; }

		public bool RequiresCertificate { get; set; }
		public bool RequiresSecret { get; set; }
		public bool RequiresToken { get; set; }
		public bool RequiresSignature { get; set; }

		public string? Secret { get; set; }
		public string? ApiKey { get; set; }
		public string? Username { get; set; }
		public string? Password { get; set; }
		public string? CertificateThumbprint { get; set; }

		public bool IsEnabled { get; set; }
		public bool RequireMutualTls { get; set; }
		public bool RequireSignatureValidation { get; set; }
		public bool RequireTimestampValidation { get; set; }
		public bool RequireNonceValidation { get; set; }
		public bool ReplayProtectionEnabled { get; set; }
		public int AllowedClockSkewSeconds { get; set; }
	}
}
