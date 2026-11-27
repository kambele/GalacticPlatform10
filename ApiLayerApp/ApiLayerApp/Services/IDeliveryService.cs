using ApiLayerApp.ModelView;

namespace ApiLayerApp.Services
{
	public interface IDeliveryService
	{
		Task<DeliveryResult> DeliverEventAsync(long paymentEventId, CancellationToken cancellationToken = default);
	}
}