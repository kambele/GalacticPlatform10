namespace ApiL1App.Models.Context;

public class ClientAccountProfile
{
	public string ClientAccountId { get; set; } = string.Empty;
	public string ClientId { get; set; } = string.Empty;
	public string ClientName { get; set; } = string.Empty;
	public string AccountIdentifier { get; set; } = string.Empty;
	public string AccountName { get; set; } = string.Empty;
	public string CurrencyCode { get; set; } = string.Empty;
	public bool IsActive { get; set; }
}