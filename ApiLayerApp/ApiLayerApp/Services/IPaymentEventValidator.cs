using ApiLayerApp.ModelView;

namespace ApiLayerApp.Services;

public interface IPaymentEventValidator
{
	List<string> Validate(NormalizedPaymentEventRequest request);
}