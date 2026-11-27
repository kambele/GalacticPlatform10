namespace ApiLayerApp.Services
{
	public sealed class NotificationProcessingResult
	{
		public bool Success { get; set; }
		public string Status { get; set; } = string.Empty;
		public string Message { get; set; } = string.Empty;
		public int MatchedRuleCount { get; set; }
		public int DeliveryCount { get; set; }
		public int SentCount { get; set; }
		public int FailedCount { get; set; }
	}
}
