namespace ApiL3App.Models.Config;

public sealed class ApiL3Options
{
	public const string SectionName = "ApiL3";

	public ApiLayerAppOptions ApiLayerApp { get; set; } = new();
	public List<BootstrapEndpointOptions> Bootstrap { get; set; } = new();
}

public sealed class ApiLayerAppOptions
{
	public string BaseUrl { get; set; } = string.Empty;
	public string ClientEndpointLoginPath { get; set; } = "api/v1/auth/client/login";
}

public sealed class BootstrapEndpointOptions
{
	public string ClientEndpointCode { get; set; } = string.Empty;
	public string AuthenticationType { get; set; } = "NONE";
	public Dictionary<string, string> Parameters { get; set; } =
		new(StringComparer.OrdinalIgnoreCase);
}
