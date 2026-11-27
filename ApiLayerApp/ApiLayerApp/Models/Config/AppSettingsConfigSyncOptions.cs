namespace ApiLayerApp.Models.Config
{
	public sealed class AppSettingsConfigSyncOptions
	{
		public const string SectionName = "AppSettingsConfigSync";

		public bool Enabled { get; set; } = true;
		public Layer1SyncOptions Layer1 { get; set; } = new();
		public ApiL3SyncOptions ApiL3 { get; set; } = new();
	}

	public sealed class Layer1SyncOptions
	{
		public string BaseUrl { get; set; } = "https://localhost:7050";
		public string LoginEndpoint { get; set; } = "/api/v1/auth/provider/login";
		public string LocalProcessingEndpoint { get; set; } = "/api/v1/payload/ingest/payment/local";
		public string CentralProcessingEndpoint { get; set; } = "/api/v1/payload/ingest/payment/central";
	}

	public sealed class ApiL3SyncOptions
	{
		public string BaseUrl { get; set; } = "https://api.galactictech.online:8443";
		public string ClientEndpointLoginPath { get; set; } = "api/v1/auth/client/login";
	}
}
