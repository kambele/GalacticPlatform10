namespace ApiL1App.Models.Config;

public class AuthenticationProfileOptions
{
	public string ProviderEndpoint { get; set; } = string.Empty;
	public string AuthenticationType { get; set; } = string.Empty;
	public Dictionary<string, string> Parameters { get; set; } = new(StringComparer.OrdinalIgnoreCase);
}