namespace ApiLayerApp.ModelView
{
	public class IngestResult
	{
		public string? Status { get; set; }
		public string? Message { get; set; }
		public string? CorrelationId { get; set; }

		public long? RawId { get; set; }
		public long? PaymentEventId { get; set; }

		public string? EventId { get; set; }
		public string? AccountIdentifier { get; set; }
		public Guid? ClientAccountId { get; set; }

		public RoutingResult? Routing { get; set; }
		public DeliveryResult? Delivery { get; set; }
		public ApiLayerApp.Services.AmlProcessingResult? Aml { get; set; }
	}
}
