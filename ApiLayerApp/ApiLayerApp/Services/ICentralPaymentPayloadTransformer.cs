using ApiLayerApp.ModelView;

public interface ICentralPaymentPayloadTransformer
{
	Task<NormalizedPaymentEventRequest> TransformAsync(
		CentralPaymentIngestRequest request,
		CancellationToken cancellationToken = default);
}