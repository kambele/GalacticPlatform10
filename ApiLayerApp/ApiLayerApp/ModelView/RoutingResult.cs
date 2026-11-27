namespace ApiLayerApp.ModelView
{
	public class RoutingResult
	{
		public string? Status { get; set; }
		public string? Message { get; set; }

		public long? PaymentEventId { get; set; }
		public long? RouteId { get; set; }

		public Guid? Client { get; set; }
		public Guid? ClientAccount { get; set; }
		public long? EndpointId { get; set; }

		public string? RouteMode { get; set; }
	}
}