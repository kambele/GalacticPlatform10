namespace ApiLayerApp.ModelView
{
	public class ProviderEndpointAuthProfile
	{
		public long ProviderEndpointId { get; set; }
		public Guid ProviderId { get; set; }

		public string? ProviderCode { get; set; }
		public string? ProviderEndpointCode { get; set; }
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
		public string? ProcessingMode { get; set; }

		public long? SecureChannelId { get; set; }
		public string? SecureChannelCode { get; set; }
		public string? SecureChannelType { get; set; }
		public string? SecureChannelBaseUrl { get; set; }
		public int? SecureChannelPort { get; set; }
		public string? SecureChannelTransportMode { get; set; }
		public string? SecureChannelAuthTypeCode { get; set; }
		public bool SecureChannelIsActive { get; set; }
		public bool SecureChannelRequireTimestampValidation { get; set; }
		public bool SecureChannelRequireNonceValidation { get; set; }
		public bool SecureChannelReplayProtectionEnabled { get; set; }
		public int SecureChannelAllowedSkewSeconds { get; set; }
		public int SecureChannelSessionTimeoutSeconds { get; set; }
		public bool SecureChannelIpRestrictionEnabled { get; set; }
		public string? SecureChannelAllowedIpRanges { get; set; }
		public string? SecureChannelTlsVersion { get; set; }
		public string? SecureChannelSecret { get; set; }
		public string? SecureChannelApiKey { get; set; }
		public string? SecureChannelUsername { get; set; }
		public string? SecureChannelPassword { get; set; }
		public string? SecureChannelCertificateReference { get; set; }
	}
}
