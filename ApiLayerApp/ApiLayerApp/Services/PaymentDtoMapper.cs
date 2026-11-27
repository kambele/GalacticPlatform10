using ApiLayerApp.ModelView;

namespace ApiLayerApp.Services;



public class PaymentDtoMapper : IPaymentDtoMapper
{
	public PaymentIngestDto Map(NormalizedPaymentEventRequest input)
	{
		if (input == null)
			throw new ArgumentNullException(nameof(input));

		return new PaymentIngestDto
		{
			EventId = input.EventId,
			EventType = input.EventType,
			AccountIdentifier = input.AccountIdentifier,

			Transaction = new PaymentTransactionDto
			{
				Reference = input.Transaction.Reference,
				ExternalReference = input.Transaction.ExternalReference,
				Amount = input.Transaction.Amount,
				Currency = input.Transaction.Currency,
				PaymentMethod = input.Transaction.PaymentMethod,
				PaymentDate = input.Transaction.PaymentDate,
				Status = input.Transaction.Status
			},

			Payer = new PaymentPayerDto
			{
				Name = input.Payer.Name,
				AccountNumber = input.Payer.AccountNumber,
				Bank = input.Payer.Bank
			},

			Metadata = new PaymentMetadataDto
			{
				Channel = input.Metadata.Channel,
				BranchCode = input.Metadata.BranchCode,
				Remarks = input.Metadata.Remarks
			}
		};
	}
}