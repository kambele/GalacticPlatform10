namespace ApiL1App.Models.Config;

public class PayloadMappingOptions
{
	public string EventIdPath { get; set; } = string.Empty;
	public string EventTypeValue { get; set; } = string.Empty;
	public string AccountIdentifierPath { get; set; } = string.Empty;

	public TransactionMappingOptions Transaction { get; set; } = new();
	public PayerMappingOptions Payer { get; set; } = new();
	public MetadataMappingOptions Metadata { get; set; } = new();
}

public class TransactionMappingOptions
{
	public string ReferencePath { get; set; } = string.Empty;
	public string ExternalReferencePath { get; set; } = string.Empty;
	public string AmountPath { get; set; } = string.Empty;
	public string CurrencyPath { get; set; } = string.Empty;
	public string PaymentMethodPath { get; set; } = string.Empty;
	public string PaymentDatePath { get; set; } = string.Empty;
	public string StatusPath { get; set; } = string.Empty;
}

public class PayerMappingOptions
{
	public string NamePath { get; set; } = string.Empty;
	public string AccountNumberPath { get; set; } = string.Empty;
	public string BankPath { get; set; } = string.Empty;
}

public class MetadataMappingOptions
{
	public string ChannelValue { get; set; } = string.Empty;
	public string BranchCodePath { get; set; } = string.Empty;
	public string RemarksPath { get; set; } = string.Empty;
}