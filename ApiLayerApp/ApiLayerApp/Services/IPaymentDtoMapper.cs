using ApiLayerApp.ModelView;

namespace ApiLayerApp.Services;

public interface IPaymentDtoMapper
{
	PaymentIngestDto Map(NormalizedPaymentEventRequest input);
}