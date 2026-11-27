using ApiLayerApp.ModelView;

namespace ApiLayerApp.Services
{
	public interface IRoutingService
	{
		Task<RoutingResult> RouteEventAsync(
			long paymentEventId,
			string? accountIdentifier = null,
			long? providerEndpointId = null,
			Guid? paymentChannelId = null,
			long? currencyId = null,
			CancellationToken cancellationToken = default);
	}
}
