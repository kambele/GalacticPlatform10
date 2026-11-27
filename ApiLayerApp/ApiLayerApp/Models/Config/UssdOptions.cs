namespace ApiLayerApp.Models.Config
{
	public sealed class UssdOptions
	{
		public const string SectionName = "Ussd";

		public string? DefaultGatewayCode { get; set; }
		public string? DefaultServiceCode { get; set; }
		public string DefaultLanguage { get; set; } = "english";
		public string InitialRequestCode { get; set; } = string.Empty;
		public string TimeoutMessage { get; set; } = "Session timeout.";
		public string MaintenanceMessage { get; set; } = "Service temporarily unavailable.";
		public string InvalidSelectionMessage { get; set; } = "Invalid selection.";
		public string InvalidInputMessage { get; set; } = "Invalid input.";
		public string UnexpectedErrorMessage { get; set; } = "Unable to process your request.";
		public decimal DefaultPremiumCost { get; set; } = 0m;
		public string DefaultPremiumReference { get; set; } = "1111";
		public bool NormalizeMsisdn { get; set; } = true;
		public string MsisdnPrefixRule { get; set; } = "264_TO_0";
	}
}
