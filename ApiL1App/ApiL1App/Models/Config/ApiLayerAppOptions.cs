namespace ApiL1App.Models.Config;

public class ApiLayerAppOptions
{
	public string BaseUrl { get; set; } = string.Empty;
	public string LoginEndpoint { get; set; } = string.Empty;
	public string LocalProcessingEndpoint { get; set; } = string.Empty;
	public string CentralProcessingEndpoint { get; set; } = string.Empty;
}
