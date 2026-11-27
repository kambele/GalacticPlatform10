namespace ApiL1App.Models.Config;

public class Layer1Options
{
	public AuthenticationProfileOptions StartupLogin { get; set; } = new();
	public AuthenticationProfileOptions IngestAuthentication { get; set; } = new();
	public ApiLayerAppOptions ApiLayerApp { get; set; } = new();
}