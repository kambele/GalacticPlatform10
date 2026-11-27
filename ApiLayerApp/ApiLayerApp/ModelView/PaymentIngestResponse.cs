namespace ApiLayerApp.ModelView;

public class PaymentIngestResponse
{
	public string Status { get; set; } = string.Empty;
	public string Message { get; set; } = string.Empty;
	public string CorrelationId { get; set; } = string.Empty;

	public long? RawId { get; set; }
	public long? PaymentEventId { get; set; }

	public string? EventId { get; set; }
	public string? AccountIdentifier { get; set; }
	public string? ClientAccountId { get; set; }

	public object? Routing { get; set; }
	public object? Delivery { get; set; }

	public object? NormalizedPaymentEvent { get; set; }
}