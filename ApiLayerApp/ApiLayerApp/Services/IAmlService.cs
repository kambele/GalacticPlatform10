namespace ApiLayerApp.Services
{
	public interface IAmlService
	{
		Task<AmlProcessingResult> ProcessPaymentEventAsync(
			long paymentEventId,
			string triggerPoint,
			long? eventRouteId = null,
			long? deliveryAttemptId = null,
			CancellationToken cancellationToken = default);

		Task<int> SubmitPendingRegulatorySubmissionsAsync(CancellationToken cancellationToken = default);
	}
}
