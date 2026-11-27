namespace ApiL1App.Models.Config;

public class AuthCredentialOption
{
	public string Name { get; set; } = string.Empty;
	public Dictionary<string, string> Parameters { get; set; } = new(StringComparer.OrdinalIgnoreCase);
}