using ApiLayerApp.ModelView;

namespace ApiLayerApp.Services
{
	public interface IPayloadRendererService
	{
		Task<RenderedPayloadResult> RenderAsync(
			long paymentEventId,
			long clientEndpointId,
			CancellationToken cancellationToken = default);
	}
}