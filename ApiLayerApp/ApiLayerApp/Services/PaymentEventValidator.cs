using ApiLayerApp.ModelView;

namespace ApiLayerApp.Services;

public class PaymentEventValidator : IPaymentEventValidator
{
	public List<string> Validate(NormalizedPaymentEventRequest request)
	{
		var errors = new List<string>();

		if (request == null)
		{
			errors.Add("Payment event request is required.");
			return errors;
		}

		if (string.IsNullOrWhiteSpace(request.EventId))
			errors.Add("Missing eventId.");

		if (string.IsNullOrWhiteSpace(request.EventType))
			errors.Add("Missing eventType.");

		if (string.IsNullOrWhiteSpace(request.AccountIdentifier))
			errors.Add("Missing accountIdentifier.");

		if (string.IsNullOrWhiteSpace(request.Transaction.Reference))
			errors.Add("Missing transaction.reference.");

		if (request.Transaction.Amount <= 0)
			errors.Add("Invalid transaction.amount.");

		if (string.IsNullOrWhiteSpace(request.Transaction.Currency))
			errors.Add("Missing transaction.currency.");

		if (request.Transaction.PaymentDate == default)
			errors.Add("Missing transaction.paymentDate.");

		if (string.IsNullOrWhiteSpace(request.Transaction.Status))
			errors.Add("Missing transaction.status.");

		return errors;
	}
}