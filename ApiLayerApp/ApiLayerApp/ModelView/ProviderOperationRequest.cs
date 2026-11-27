namespace ApiLayerApp.ModelView;

public class ProviderOperationRequest
{
	public string ProviderEndpoint { get; set; } = string.Empty;

	public string AuthenticationType { get; set; } = string.Empty;

	public Dictionary<string, string> Parameters { get; set; } =
		new(StringComparer.OrdinalIgnoreCase);

	public string EventId { get; set; } = string.Empty;

	public string EventType { get; set; } = "PAYMENT_RECEIVED";

	public string AccountIdentifier { get; set; } = string.Empty;

	public PaymentTransactionDto Transaction { get; set; } = new();

	public PaymentPayerDto Payer { get; set; } = new();

	public PaymentMetadataDto Metadata { get; set; } = new();
}