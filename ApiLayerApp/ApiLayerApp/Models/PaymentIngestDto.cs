namespace ApiLayerApp.ModelView;

public class PaymentIngestDto
{
	public string EventId { get; set; } = string.Empty;

	public string EventType { get; set; } = "PAYMENT_RECEIVED";

	public string AccountIdentifier { get; set; } = string.Empty;

	public PaymentTransactionDto Transaction { get; set; } = new();

	public PaymentPayerDto Payer { get; set; } = new();

	public PaymentMetadataDto Metadata { get; set; } = new();
}

public class PaymentTransactionDto
{
	public string Reference { get; set; } = string.Empty;

	public string ExternalReference { get; set; } = string.Empty;

	public decimal Amount { get; set; }

	public string Currency { get; set; } = "NAD";

	public string PaymentMethod { get; set; } = string.Empty;

	public DateTime PaymentDate { get; set; }

	public string Status { get; set; } = "SUCCESS";
}

public class PaymentPayerDto
{
	public string Name { get; set; } = string.Empty;

	public string AccountNumber { get; set; } = string.Empty;

	public string Bank { get; set; } = string.Empty;
}

public class PaymentMetadataDto
{
	public string Channel { get; set; } = string.Empty;

	public string BranchCode { get; set; } = string.Empty;

	public string Remarks { get; set; } = string.Empty;
}