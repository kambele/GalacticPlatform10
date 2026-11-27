namespace ApiLayerApp.Services;

public sealed class UssdGatewayRequest
{
	public string? Msisdn { get; set; }
	public string? Msg { get; set; }
	public string? SessionId { get; set; }
	public string? Type { get; set; }
}

public sealed class UssdGatewayResponse
{
	public int Type { get; set; }
	public string Message { get; set; } = string.Empty;
	public decimal PremiumCost { get; set; }
	public string PremiumReference { get; set; } = "1111";
	public string Xml { get; set; } = string.Empty;
}
