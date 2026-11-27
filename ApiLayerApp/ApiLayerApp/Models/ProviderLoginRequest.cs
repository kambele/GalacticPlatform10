namespace ApiLayerApp.ModelView
{
	public class ProviderLoginRequest
	{
		public string? ProviderEndpoint { get; set; }
		public string? AuthenticationType { get; set; }
		public Dictionary<string, string>? Parameters { get; set; }
	}
}