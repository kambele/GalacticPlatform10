using System.Text.Json.Nodes;
using ApiL1App.Models.Payments;

namespace ApiL1App.Services;

public interface IPayloadTransformationService
{
	PaymentEventIngestRequest Transform(JsonObject rawPayload);
}