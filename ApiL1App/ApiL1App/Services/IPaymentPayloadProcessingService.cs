using System.Text.Json.Nodes;
using ApiL1App.Models.Payments;

namespace ApiL1App.Services;

public interface IPaymentPayloadProcessingService
{
	LocalProcessedPaymentRequest BuildLocal(JsonObject rawPayload);
	CentralProcessedPaymentRequest BuildCentral(JsonNode rawPayload);
	string? TryExtractAccountIdentifier(JsonObject rawPayload);
}