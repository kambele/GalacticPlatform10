namespace ApiLayerApp.ModelView
{
	public class DeliveryResult
	{
		public string? Status { get; set; }
		public string? Message { get; set; }

		public long? PaymentEventId { get; set; }
		public long? DeliveryAttemptId { get; set; }
		public long? DeliveryId { get; set; }
		public long? RouteId { get; set; }

		public string? Reference { get; set; }
		public long? ClientEndpointId { get; set; }

		public int? ResponseStatusCode { get; set; }
		public object? ResponseBody { get; set; }

		public string? ErrorCode { get; set; }
		public string? ErrorMessage { get; set; }

		public DateTime? NextRetryAt { get; set; }
		public ApiLayerApp.Services.AmlProcessingResult? Aml { get; set; }
	}
}
