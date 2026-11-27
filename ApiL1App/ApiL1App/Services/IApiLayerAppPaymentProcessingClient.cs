using ApiL1App.Models.ApiLayerApp;
using ApiL1App.Models.Payments;

namespace ApiL1App.Services;

public interface IApiLayerAppPaymentProcessingClient
{
	Task<ApiLayerAppProcessingResult> SendLocalAsync(
		LocalProcessedPaymentRequest request,
		CancellationToken cancellationToken = default);

	Task<ApiLayerAppProcessingResult> SendCentralAsync(
		CentralProcessedPaymentRequest request,
		CancellationToken cancellationToken = default);
}

