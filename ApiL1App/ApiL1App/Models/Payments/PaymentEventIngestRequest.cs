namespace ApiL1App.Models.Payments;

public class PaymentEventIngestRequest
{
	public string EventId { get; set; } = string.Empty;
	public string EventType { get; set; } = string.Empty;
	public string AccountIdentifier { get; set; } = string.Empty;
	public PaymentTransactionInfo Transaction { get; set; } = new();
	public PaymentPayerInfo Payer { get; set; } = new();
	public PaymentMetadataInfo Metadata { get; set; } = new();
}

public class PaymentTransactionInfo
{
	public string Reference { get; set; } = string.Empty;
	public string ExternalReference { get; set; } = string.Empty;
	public decimal Amount { get; set; }
	public string Currency { get; set; } = string.Empty;
	public string PaymentMethod { get; set; } = string.Empty;
	public DateTime PaymentDate { get; set; }
	public string Status { get; set; } = string.Empty;
}

public class PaymentPayerInfo
{
	public string Name { get; set; } = string.Empty;
	public string AccountNumber { get; set; } = string.Empty;
	public string Bank { get; set; } = string.Empty;
}

public class PaymentMetadataInfo
{
	public string Channel { get; set; } = string.Empty;
	public string BranchCode { get; set; } = string.Empty;
	public string Remarks { get; set; } = string.Empty;
}