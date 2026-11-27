namespace ApiLayerApp.Services
{
	public interface INotificationService
	{
		Task<NotificationProcessingResult> ProcessPaymentEventAsync(
			long paymentEventId,
			string triggerPoint,
			long? eventRouteId = null,
			long? deliveryAttemptId = null,
			CancellationToken cancellationToken = default);
	}
}
