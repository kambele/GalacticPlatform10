namespace ApiL1App.Models.ApiLayerApp;

public class PaymentIngestResponse
{
	public string Status { get; set; } = string.Empty;
	public string Message { get; set; } = string.Empty;
	public string CorrelationId { get; set; } = string.Empty;

	public long? RawId { get; set; }
	public long? PaymentEventId { get; set; }
	public string EventId { get; set; } = string.Empty;
	public string AccountIdentifier { get; set; } = string.Empty;
	public string ClientAccountId { get; set; } = string.Empty;

	public PaymentRoutingResponse? Routing { get; set; }
	public PaymentDeliveryResponse? Delivery { get; set; }
}

public class PaymentRoutingResponse
{
	public string Status { get; set; } = string.Empty;
	public string Message { get; set; } = string.Empty;
	public long? PaymentEventId { get; set; }
	public long? RouteId { get; set; }
	public object? Client { get; set; }
	public object? ClientAccount { get; set; }
	public long? EndpointId { get; set; }
	public string? RouteMode { get; set; }
}

public class PaymentDeliveryResponse
{
	public string? Status { get; set; }
	public string? Message { get; set; }

	public long? DeliveryId { get; set; }
	public string? Reference { get; set; }

	public long? ClientEndpointId { get; set; }
	public int? ResponseStatusCode { get; set; }

	public object? ResponseBody { get; set; }
}