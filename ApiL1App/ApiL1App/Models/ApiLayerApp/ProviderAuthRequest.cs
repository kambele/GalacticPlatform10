namespace ApiL1App.Models.ApiLayerApp;

public class ProviderAuthRequest
{
	public string? ClientCode { get; set; }
	public string? AuthenticationType { get; set; }

	public string? ApiKey { get; set; }
	public string? Token { get; set; }
	public string? Nonce { get; set; }
	public DateTime? Timestamp { get; set; }
	public string? Signature { get; set; }
	public string? Environment { get; set; }
}