namespace ApiLayerApp.Services
{
	public interface ICommissionService
	{
		Task<CommissionProcessingResult> ProcessDeliveredPaymentEventAsync(
			long paymentEventId,
			long? eventRouteId = null,
			long? deliveryAttemptId = null,
			CancellationToken cancellationToken = default);
	}
}
