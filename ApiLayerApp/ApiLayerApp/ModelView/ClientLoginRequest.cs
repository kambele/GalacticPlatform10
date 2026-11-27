namespace ApiLayerApp.ModelView
{
	public sealed class ClientLoginRequest
	{
		public string? ClientEndpoint { get; set; }
		public string? AuthenticationType { get; set; }
		public Dictionary<string, string>? Parameters { get; set; }
	}
}
