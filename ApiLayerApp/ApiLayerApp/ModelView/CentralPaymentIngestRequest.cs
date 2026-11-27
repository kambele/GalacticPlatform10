using System.Text.Json.Nodes;

namespace ApiLayerApp.ModelView;

public class CentralPaymentIngestRequest
{
	public long? PayloadFormatId { get; set; }
	public string ProcessingMode { get; set; } = "CENTRAL";

	public JsonObject? Payload { get; set; }

	public string ProviderEndpoint { get; set; } = string.Empty;
	public string AuthenticationType { get; set; } = string.Empty;

	public Dictionary<string, string> Parameters { get; set; } =
		new(StringComparer.OrdinalIgnoreCase);
}