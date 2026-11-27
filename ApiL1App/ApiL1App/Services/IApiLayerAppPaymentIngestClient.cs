using ApiL1App.Models.Payments;

namespace ApiL1App.Services;

public interface IApiLayerAppPaymentIngestClient
{
	Task<(bool Success, int StatusCode, string ResponseBody)> IngestAsync(
		PaymentEventIngestRequest request,
		CancellationToken cancellationToken = default);
}