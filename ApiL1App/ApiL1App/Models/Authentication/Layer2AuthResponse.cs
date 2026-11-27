namespace ApiLayerApp.Models.Authentication;

public class Layer2AuthResponse
{
	public bool IsAuthenticated { get; set; }
	public string Message { get; set; } = string.Empty;

	public string ProviderId { get; set; } = string.Empty;
	public string ProviderName { get; set; } = string.Empty;
	public string ProviderEndpoint { get; set; } = string.Empty;

	public List<string> PaymentChannels { get; set; } = new();
	public List<ClientAccountProfile> ClientAccounts { get; set; } = new();

	public string Token { get; set; } = string.Empty;
}

public class ClientAccountProfile
{
	public string AccountIdentifier { get; set; } = string.Empty;
	public string ClientAccountId { get; set; } = string.Empty;
	public string AccountName { get; set; } = string.Empty;
}