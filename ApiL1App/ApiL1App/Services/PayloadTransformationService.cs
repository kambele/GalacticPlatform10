using System.Globalization;
using System.Text.Json.Nodes;
using ApiL1App.Models.Config;
using ApiL1App.Models.Payments;
using Microsoft.Extensions.Options;

namespace ApiL1App.Services;

public class PayloadTransformationService : IPayloadTransformationService
{
	private readonly PayloadMappingOptions _mapping;

	public PayloadTransformationService(IOptions<Layer1Options> options)
	{
	
	}

	public PaymentEventIngestRequest Transform(JsonObject rawPayload)
	{
		return new PaymentEventIngestRequest
		{
			EventId = ReadString(rawPayload, _mapping.EventIdPath),
			EventType = _mapping.EventTypeValue,
			AccountIdentifier = ReadString(rawPayload, _mapping.AccountIdentifierPath),
			Transaction = new PaymentTransactionInfo
			{
				Reference = ReadString(rawPayload, _mapping.Transaction.ReferencePath),
				ExternalReference = ReadString(rawPayload, _mapping.Transaction.ExternalReferencePath),
				Amount = ReadDecimal(rawPayload, _mapping.Transaction.AmountPath),
				Currency = ReadString(rawPayload, _mapping.Transaction.CurrencyPath),
				PaymentMethod = ReadString(rawPayload, _mapping.Transaction.PaymentMethodPath),
				PaymentDate = ReadDateTime(rawPayload, _mapping.Transaction.PaymentDatePath),
				Status = ReadString(rawPayload, _mapping.Transaction.StatusPath)
			},
			Payer = new PaymentPayerInfo
			{
				Name = ReadString(rawPayload, _mapping.Payer.NamePath),
				AccountNumber = ReadString(rawPayload, _mapping.Payer.AccountNumberPath),
				Bank = ReadString(rawPayload, _mapping.Payer.BankPath)
			},
			Metadata = new PaymentMetadataInfo
			{
				Channel = _mapping.Metadata.ChannelValue,
				BranchCode = ReadString(rawPayload, _mapping.Metadata.BranchCodePath),
				Remarks = ReadString(rawPayload, _mapping.Metadata.RemarksPath)
			}
		};
	}

	private static string ReadString(JsonObject root, string path)
	{
		var node = Traverse(root, path);
		return node?.ToString() ?? string.Empty;
	}

	private static decimal ReadDecimal(JsonObject root, string path)
	{
		var value = ReadString(root, path);
		return decimal.TryParse(value, NumberStyles.Any, CultureInfo.InvariantCulture, out var result) ? result : 0m;
	}

	private static DateTime ReadDateTime(JsonObject root, string path)
	{
		var value = ReadString(root, path);
		return DateTime.TryParse(value, null, DateTimeStyles.RoundtripKind, out var result)
			? result
			: DateTime.UtcNow;
	}

	private static JsonNode? Traverse(JsonObject root, string path)
	{
		if (string.IsNullOrWhiteSpace(path))
			return null;

		JsonNode? current = root;
		foreach (var segment in path.Split('.', StringSplitOptions.RemoveEmptyEntries))
		{
			current = current?[segment];
			if (current == null)
				return null;
		}

		return current;
	}
}