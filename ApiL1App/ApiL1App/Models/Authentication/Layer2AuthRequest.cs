namespace ApiL1App.Models.Authentication;

public class Layer2AuthRequest
{
	public string ProviderEndpoint { get; set; } = string.Empty;
	public string AuthenticationType { get; set; } = string.Empty;
	public Dictionary<string, string> Parameters { get; set; } = new(StringComparer.OrdinalIgnoreCase);
}