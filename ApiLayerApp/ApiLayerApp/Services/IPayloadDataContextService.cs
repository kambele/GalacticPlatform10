using ApiLayerApp.ModelView;

namespace ApiLayerApp.Services
{
	public interface IPayloadDataContextService
	{
		Task<PayloadDataContext> BuildAsync(
			long paymentEventId,
			long clientEndpointId,
			CancellationToken cancellationToken = default);
	}
}