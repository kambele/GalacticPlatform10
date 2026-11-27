using ApiLayerApp.ModelView;

namespace ApiLayerApp.Services;

public interface IPaymentIngestProcessingService
{
	Task<PaymentIngestResponse> ProcessAsync(
		NormalizedPaymentEventRequest normalized,
		string providerEndpoint,
		long? payloadFormatId,
		string processingMode,
		string rawPayloadJson,
		string correlationId,
		CancellationToken cancellationToken = default);
}