namespace ApiLayerApp.ModelView
{
	public class SecureChannelSummaryDto
	{
		public long Id { get; set; }
		public string? Code { get; set; }
		public string? ChannelType { get; set; }
		public string? BaseUrl { get; set; }
		public int? Port { get; set; }
		public string? TransportMode { get; set; }
		public string? AuthenticationType { get; set; }
		public Dictionary<string, string> Parameters { get; set; } =
			new(StringComparer.OrdinalIgnoreCase);
		public bool RequireTimestampValidation { get; set; }
		public bool RequireNonceValidation { get; set; }
		public bool ReplayProtectionEnabled { get; set; }
		public int AllowedSkewSeconds { get; set; }
		public int SessionTimeoutSeconds { get; set; }
		public bool IpRestrictionEnabled { get; set; }
		public string? AllowedIpRanges { get; set; }
		public string? AllowedTlsVersion { get; set; }
		public string? ClientCertificateReference { get; set; }
		public string? ClientCertificatePassword { get; set; }
	}
}
