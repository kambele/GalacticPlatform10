namespace ApiL3App.Models.Auth;

public sealed class ClientEndpointStartupAuthRequest
{
	public string ClientEndpoint { get; set; } = string.Empty;
	public string AuthenticationType { get; set; } = string.Empty;
	public Dictionary<string, string> Parameters { get; set; } =
		new(StringComparer.OrdinalIgnoreCase);
}
