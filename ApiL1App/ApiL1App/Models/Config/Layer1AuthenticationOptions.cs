namespace ApiL1App.Models.Config;

public class Layer1AuthenticationOptions
{
	public string ClientCode { get; set; } = string.Empty;
	public string AuthenticationType { get; set; } = string.Empty;
	public string Environment { get; set; } = string.Empty;
	public List<AuthCredentialOption> Credentials { get; set; } = new();
}