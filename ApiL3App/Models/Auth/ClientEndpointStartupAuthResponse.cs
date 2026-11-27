using ApiL3App.Models.Relay;

namespace ApiL3App.Models.Auth;

public sealed class ClientEndpointStartupAuthResponse
{
	public bool Authenticated { get; set; }
	public string Message { get; set; } = string.Empty;
	public string? AuthenticationType { get; set; }
	public string? CorrelationId { get; set; }

	public ClientSummary? Client { get; set; }
	public ClientEndpointSummary? ClientEndpointProfile { get; set; }

	public List<ClientDefinition> Clients { get; set; } = new();
	public List<ClientEndpointRuntimeProfile> Endpoints { get; set; } = new();
}

public sealed class ClientSummary
{
	public Guid Id { get; set; }
	public string Code { get; set; } = string.Empty;
	public string Name { get; set; } = string.Empty;
}

public sealed class ClientEndpointSummary
{
	public long Id { get; set; }
	public string Code { get; set; } = string.Empty;
	public string Name { get; set; } = string.Empty;
	public string? BaseUrl { get; set; }
	public string? Path { get; set; }
	public string? HttpMethod { get; set; }
	public string? ContentType { get; set; }
}
