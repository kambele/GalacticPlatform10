namespace ApiLayerApp.ModelView
{
	public sealed class ClientAuthenticationProfile
	{
		public long ClientEndpointId { get; set; }
		public long? RecipientId { get; set; }

		public string EndpointCode { get; set; } = string.Empty;
		public string EndpointName { get; set; } = string.Empty;
		public bool IsEnabled { get; set; }

		public string AuthenticationCode { get; set; } = string.Empty;   // API_KEY / JWT / HMAC
		public string AuthenticationName { get; set; } = string.Empty;

		public long? SecureChannelId { get; set; }
		public bool RequireMutualTls { get; set; }
		public bool RequireSignature { get; set; }
		public bool RequireTimestampValidation { get; set; }
		public bool RequireNonceValidation { get; set; }
		public int AllowedClockSkewSeconds { get; set; }

		public string? ApiKeySecret { get; set; }
		public string? BearerTokenSecret { get; set; }
		public string? JwtIssuer { get; set; }
		public string? JwtAudience { get; set; }
		public string? JwtSigningKey { get; set; }

		public string? HmacSecret { get; set; }

		public string? AllowedCertificateThumbprint { get; set; }
	}
}
