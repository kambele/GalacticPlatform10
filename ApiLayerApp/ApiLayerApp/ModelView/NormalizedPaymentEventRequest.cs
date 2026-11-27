namespace ApiLayerApp.ModelView;

public class NormalizedPaymentEventRequest
{
	public string EventId { get; set; } = string.Empty;
	public string EventType { get; set; } = "PAYMENT_RECEIVED";
	public string AccountIdentifier { get; set; } = string.Empty;

	public NormalizedPaymentTransaction Transaction { get; set; } = new();
	public NormalizedPaymentPayer Payer { get; set; } = new();
	public NormalizedPaymentMetadata Metadata { get; set; } = new();
}

public class NormalizedPaymentTransaction
{
	public string Reference { get; set; } = string.Empty;
	public string ExternalReference { get; set; } = string.Empty;
	public decimal Amount { get; set; }
	public string Currency { get; set; } = "NAD";
	public string PaymentMethod { get; set; } = string.Empty;
	public DateTime PaymentDate { get; set; }
	public string Status { get; set; } = "SUCCESS";
}

public class NormalizedPaymentPayer
{
	public string Name { get; set; } = string.Empty;
	public string AccountNumber { get; set; } = string.Empty;
	public string Bank { get; set; } = string.Empty;
}

public class NormalizedPaymentMetadata
{
	public string Channel { get; set; } = string.Empty;
	public string BranchCode { get; set; } = string.Empty;
	public string Remarks { get; set; } = string.Empty;
}