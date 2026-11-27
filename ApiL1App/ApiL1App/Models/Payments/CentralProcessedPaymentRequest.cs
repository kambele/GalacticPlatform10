using System.Text.Json.Nodes;

namespace ApiL1App.Models.Payments;

public class CentralProcessedPaymentRequest : ProcessingAuthenticationEnvelope
{
	public long? PayloadFormatId { get; set; }

	public string ProcessingMode { get; set; } = "CENTRAL";

	public JsonNode? Payload { get; set; }
}