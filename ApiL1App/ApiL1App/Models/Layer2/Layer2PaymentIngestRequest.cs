namespace ApiL1App.Models.Layer2
{

	public class Layer2PaymentIngestRequest
	{
		public string ProviderId { get; set; } = string.Empty;
		public string ClientAccountId { get; set; } = string.Empty;
		public string AccountIdentifier { get; set; } = string.Empty;
		public string EventId { get; set; } = string.Empty;
		public decimal Amount { get; set; }
		public string Currency { get; set; } = string.Empty;
		public string PaymentChannel { get; set; } = string.Empty;
		public DateTime EventTimestampUtc { get; set; }
		public string ExternalReference { get; set; } = string.Empty;
		public string SourceLayer { get; set; } = "L1";
	}
}
