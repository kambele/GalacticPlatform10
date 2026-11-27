namespace ApiLayerApp.Models.Config
{
	public sealed class AmlRegulatoryOptions
	{
		public const string SectionName = "AmlRegulatory";

		public bool AutoPrepareStr { get; set; } = true;
		public bool AutoSubmitStrToGoAml { get; set; }
		public string RegulatorName { get; set; } = "goAML";
		public string SubmissionType { get; set; } = "STR";
		public string TransportMode { get; set; } = "HTTP_API";
		public string AuthType { get; set; } = "NONE";
		public string? BaseUrl { get; set; }
		public string SubmitPath { get; set; } = "/api/str/submit";
		public long? KeyVaultItemId { get; set; }
		public string ApiKeyHeaderName { get; set; } = "x-api-key";
		public int TimeoutSeconds { get; set; } = 30;
	}
}
