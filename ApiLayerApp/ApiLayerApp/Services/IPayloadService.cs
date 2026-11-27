using ApiLayerApp.ModelView;

namespace ApiLayerApp.Services
{
	public interface IPayloadService
	{
		Task<IngestResult> IngestAsync(
			PaymentIngestDto dto,
			HttpContext context,
			CancellationToken cancellationToken = default);
	}
}