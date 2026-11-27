namespace ApiL3App.Models.Relay;

public sealed class ClientConfigurationSnapshot
{
	public DateTime LoadedAtUtc { get; set; } = DateTime.UtcNow;
	public Guid ClientId { get; set; }
	public string BootstrapEndpointCode { get; set; } = string.Empty;
	public List<ClientDefinition> Clients { get; set; } = new();
	public Dictionary<string, ClientEndpointRuntimeProfile> Endpoints { get; set; } =
		new(StringComparer.OrdinalIgnoreCase);
}

public sealed class ClientDefinition
{
	public Guid Id { get; set; }
	public string? Reference { get; set; }
	public string? ClientName { get; set; }
	public string? RegisteredName { get; set; }
	public string? ClientShortName { get; set; }
	public string? ClientType { get; set; }
	public string? Status { get; set; }
	public long? IntegrationMode { get; set; }
	public string? ContactEmailAddress { get; set; }
}

public sealed class ClientEndpointRuntimeProfile
{
	public long Id { get; set; }
	public Guid ClientId { get; set; }
	public string Code { get; set; } = string.Empty;
	public string Name { get; set; } = string.Empty;
	public string? EndpointType { get; set; }
	public string? Environment { get; set; }
	public string? BaseUrl { get; set; }
	public string? Path { get; set; }
	public string HttpMethod { get; set; } = "POST";
	public string ContentType { get; set; } = "application/json";
	public int TimeoutSeconds { get; set; } = 30;
	public bool RequiresLayer3 { get; set; }
	public bool IsPrimary { get; set; }
	public bool SupportsAcknowledgement { get; set; }
	public bool SupportsBatch { get; set; }
	public bool RequireMutualTls { get; set; }
	public bool RequireSignature { get; set; }
	public bool RequireEncryption { get; set; }
	public bool RequireTimestampValidation { get; set; }
	public bool RequireNonceValidation { get; set; }
	public bool ReplayProtectionEnabled { get; set; }
	public int AllowedClockSkewSeconds { get; set; }
	public int MaxPayloadSizeKb { get; set; }
	public string? AllowedTlsVersion { get; set; }
	public string? Status { get; set; }
	public bool IsEnabled { get; set; }
	public AuthenticationRuntimeProfile Authentication { get; set; } = new();
	public SecureChannelRuntimeProfile? SecureChannel { get; set; }
}

public sealed class AuthenticationRuntimeProfile
{
	public long? AuthenticationTypeId { get; set; }
	public string? Name { get; set; }
	public string Code { get; set; } = "NONE";
	public string? Category { get; set; }
	public string? SecretReference { get; set; }
	public string? Username { get; set; }
	public string? Password { get; set; }
	public string? ApiKey { get; set; }
	public string? PublicKey { get; set; }
	public string? CertificateReference { get; set; }
	public string? CertificatePassword { get; set; }
	public string? SigningSecret { get; set; }
	public string? EncryptionSecret { get; set; }
}

public sealed class SecureChannelRuntimeProfile
{
	public long Id { get; set; }
	public string? Name { get; set; }
	public string? Code { get; set; }
	public string? ChannelType { get; set; }
	public string? BaseUrl { get; set; }
	public int? Port { get; set; }
	public string? TransportMode { get; set; }
	public string? SigningMode { get; set; }
	public string? EncryptionMode { get; set; }
	public bool RequireTimestampValidation { get; set; }
	public bool RequireNonceValidation { get; set; }
	public bool ReplayProtectionEnabled { get; set; }
	public int AllowedSkewSeconds { get; set; }
	public int SessionTimeoutSeconds { get; set; }
	public bool IpRestrictionEnabled { get; set; }
	public string? AllowedIpRanges { get; set; }
	public string? Status { get; set; }
	public bool IsActive { get; set; }
}
