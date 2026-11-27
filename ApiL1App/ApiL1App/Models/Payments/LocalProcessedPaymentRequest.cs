namespace ApiL1App.Models.Payments;

public class LocalProcessedPaymentRequest : ProcessingAuthenticationEnvelope
{
	public string EventId { get; set; } = string.Empty;
	public string EventType { get; set; } = string.Empty;
	public string AccountIdentifier { get; set; } = string.Empty;
	public PaymentTransactionInfo Transaction { get; set; } = new();
	public PaymentPayerInfo Payer { get; set; } = new();
	public PaymentMetadataInfo Metadata { get; set; } = new();
}

