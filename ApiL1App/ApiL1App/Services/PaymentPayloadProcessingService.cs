using System.Globalization;
using System.Text.Json.Nodes;
using ApiL1App.Models.ApiLayerApp;
using ApiL1App.Models.Payments;

namespace ApiL1App.Services;

public class PaymentPayloadProcessingService : IPaymentPayloadProcessingService
{
	private readonly ProviderSessionStore _sessionStore;
	private readonly IIngestAuthenticationEnvelopeFactory _authFactory;

	public PaymentPayloadProcessingService(
		ProviderSessionStore sessionStore,
		IIngestAuthenticationEnvelopeFactory authFactory)
	{
		_sessionStore = sessionStore;
		_authFactory = authFactory;
	}

	public LocalProcessedPaymentRequest BuildLocal(JsonObject rawPayload)
	{
		if (rawPayload == null)
			throw new ArgumentNullException(nameof(rawPayload));

		var login = _sessionStore.Get()
			?? throw new InvalidOperationException("Provider session is not available.");

		var auth = _authFactory.Build();

		var result = new LocalProcessedPaymentRequest
		{
			ProviderEndpoint = auth.ProviderEndpoint,
			AuthenticationType = auth.AuthenticationType,
			Parameters = new Dictionary<string, string>(auth.Parameters, StringComparer.OrdinalIgnoreCase),
			EventType = "PAYMENT_RECEIVED"
		};

		var fields = login.EndpointPayloadObject?.Fields?
			.OrderBy(x => x.SortOrder)
			.ToList() ?? new List<EndpointPayloadFieldInfo>();

		foreach (var field in fields)
		{
			var sourceValue = ReadString(rawPayload, field.FieldPath);

			if (string.IsNullOrWhiteSpace(sourceValue) && !string.IsNullOrWhiteSpace(field.DefaultValue))
			{
				sourceValue = field.DefaultValue!;
			}

			if (string.IsNullOrWhiteSpace(sourceValue))
				continue;

			sourceValue = ApplyFormatRule(sourceValue, field.FormatRule);

			var targetPath = field.MappedPaymentEventField?.FieldPath;

			if (string.IsNullOrWhiteSpace(targetPath))
			{
				targetPath = ResolveFallbackTarget(field.FieldPath, field.FieldName);
			}

			if (string.IsNullOrWhiteSpace(targetPath))
				continue;

			Assign(result, targetPath!, sourceValue);
		}

		ApplyFallbacks(result, rawPayload, login);
		ValidateLocalRequest(result);

		return result;
	}

	public CentralProcessedPaymentRequest BuildCentral(JsonNode rawPayload)
	{
		if (rawPayload == null)
			throw new ArgumentNullException(nameof(rawPayload));

		var login = _sessionStore.Get()
			?? throw new InvalidOperationException("Provider session is not available.");

		var auth = _authFactory.Build();

		return new CentralProcessedPaymentRequest
		{
			ProviderEndpoint = auth.ProviderEndpoint,
			AuthenticationType = auth.AuthenticationType,
			Parameters = new Dictionary<string, string>(auth.Parameters, StringComparer.OrdinalIgnoreCase),

			PayloadFormatId = login.ProviderEndpoint?.PayloadFormatId,
			ProcessingMode = string.IsNullOrWhiteSpace(login.ProviderEndpoint?.ProcessingMode)
				? "CENTRAL"
				: login.ProviderEndpoint!.ProcessingMode,

			Payload = rawPayload.DeepClone()
		};
	}

	public string? TryExtractAccountIdentifier(JsonObject rawPayload)
	{
		if (rawPayload == null)
			return null;

		var login = _sessionStore.Get();
		var fields = login?.EndpointPayloadObject?.Fields;

		if (fields != null)
		{
			var mapped = fields.FirstOrDefault(x =>
				string.Equals(
					x.MappedPaymentEventField?.FieldPath,
					"accountIdentifier",
					StringComparison.OrdinalIgnoreCase));

			if (mapped != null && !string.IsNullOrWhiteSpace(mapped.FieldPath))
			{
				var mappedValue = ReadString(rawPayload, mapped.FieldPath);
				if (!string.IsNullOrWhiteSpace(mappedValue))
					return ApplyFormatRule(mappedValue, mapped.FormatRule);
			}
		}

		var fallbackCandidates = new[]
		{
			"accountIdentifier",
			"msisdn",
			"account_identifier",
			"accountNumber",
			"account_number",
			"customer.msisdn",
			"customer.accountIdentifier"
		};

		foreach (var candidate in fallbackCandidates)
		{
			var value = ReadString(rawPayload, candidate);
			if (!string.IsNullOrWhiteSpace(value))
				return value;
		}

		return null;
	}

	private static void ApplyFallbacks(
		LocalProcessedPaymentRequest result,
		JsonObject rawPayload,
		ProviderLoginResponse login)
	{
		if (string.IsNullOrWhiteSpace(result.EventId))
		{
			result.EventId =
				ReadString(rawPayload, "eventId") ??
				ReadString(rawPayload, "event_id") ??
				ReadString(rawPayload, "trx_id") ??
				$"EVT-{Guid.NewGuid():N}";
		}

		if (string.IsNullOrWhiteSpace(result.EventType))
		{
			result.EventType = "PAYMENT_RECEIVED";
		}

		if (string.IsNullOrWhiteSpace(result.AccountIdentifier))
		{
			result.AccountIdentifier =
				ReadString(rawPayload, "accountIdentifier") ??
				ReadString(rawPayload, "msisdn") ??
				string.Empty;
		}

		if (string.IsNullOrWhiteSpace(result.Transaction.Reference))
		{
			result.Transaction.Reference =
				ReadString(rawPayload, "transaction.reference") ??
				ReadString(rawPayload, "reference") ??
				ReadString(rawPayload, "trx_id") ??
				result.EventId;
		}

		if (string.IsNullOrWhiteSpace(result.Transaction.ExternalReference))
		{
			result.Transaction.ExternalReference =
				ReadString(rawPayload, "transaction.externalReference") ??
				ReadString(rawPayload, "transaction.external_reference") ??
				ReadString(rawPayload, "externalReference") ??
				ReadString(rawPayload, "external_reference") ??
				result.Transaction.Reference;
		}

		if (result.Transaction.Amount <= 0)
		{
			result.Transaction.Amount =
				ParseDecimal(ReadString(rawPayload, "transaction.amount")) ??
				ParseDecimal(ReadString(rawPayload, "amount")) ??
				0m;
		}

		if (string.IsNullOrWhiteSpace(result.Transaction.Currency))
		{
			result.Transaction.Currency =
				ReadString(rawPayload, "transaction.currency") ??
				ReadString(rawPayload, "currency") ??
				"NAD";
		}

		if (string.IsNullOrWhiteSpace(result.Transaction.PaymentMethod))
		{
			result.Transaction.PaymentMethod =
				ReadString(rawPayload, "transaction.paymentMethod") ??
				ReadString(rawPayload, "transaction.method") ??
				ReadString(rawPayload, "paymentMethod") ??
				ReadString(rawPayload, "method") ??
				ReadString(rawPayload, "channel") ??
				string.Empty;
		}

		if (result.Transaction.PaymentDate == default)
		{
			result.Transaction.PaymentDate =
				ParseDateTime(ReadString(rawPayload, "transaction.paymentDate")) ??
				ParseDateTime(ReadString(rawPayload, "transaction.date")) ??
				ParseDateTime(ReadString(rawPayload, "paymentDate")) ??
				ParseDateTime(ReadString(rawPayload, "date")) ??
				DateTime.UtcNow;
		}

		if (string.IsNullOrWhiteSpace(result.Transaction.Status))
		{
			result.Transaction.Status =
				ReadString(rawPayload, "transaction.status") ??
				ReadString(rawPayload, "status") ??
				"SUCCESS";
		}

		if (string.IsNullOrWhiteSpace(result.Payer.Name))
		{
			result.Payer.Name =
				ReadString(rawPayload, "payer.name") ??
				ReadString(rawPayload, "payer_name") ??
				string.Empty;
		}

		if (string.IsNullOrWhiteSpace(result.Payer.AccountNumber))
		{
			result.Payer.AccountNumber =
				ReadString(rawPayload, "payer.accountNumber") ??
				ReadString(rawPayload, "payer.account_number") ??
				ReadString(rawPayload, "payer_account") ??
				string.Empty;
		}

		if (string.IsNullOrWhiteSpace(result.Payer.Bank))
		{
			result.Payer.Bank =
				ReadString(rawPayload, "payer.bank") ??
				ReadString(rawPayload, "bank") ??
				string.Empty;
		}

		if (string.IsNullOrWhiteSpace(result.Metadata.Channel))
		{
			result.Metadata.Channel =
				ReadString(rawPayload, "metadata.channel") ??
				ReadString(rawPayload, "channel") ??
				login.PaymentChannels?.FirstOrDefault()?.Code ??
				string.Empty;
		}

		if (string.IsNullOrWhiteSpace(result.Metadata.BranchCode))
		{
			result.Metadata.BranchCode =
				ReadString(rawPayload, "metadata.branchCode") ??
				ReadString(rawPayload, "metadata.branch_code") ??
				ReadString(rawPayload, "branchCode") ??
				ReadString(rawPayload, "branch_code") ??
				string.Empty;
		}

		if (string.IsNullOrWhiteSpace(result.Metadata.Remarks))
		{
			result.Metadata.Remarks =
				ReadString(rawPayload, "metadata.remarks") ??
				ReadString(rawPayload, "remarks") ??
				string.Empty;
		}
	}

	private static void ValidateLocalRequest(LocalProcessedPaymentRequest request)
	{
		if (string.IsNullOrWhiteSpace(request.ProviderEndpoint))
			throw new InvalidOperationException("ProviderEndpoint is required.");

		if (string.IsNullOrWhiteSpace(request.AuthenticationType))
			throw new InvalidOperationException("AuthenticationType is required.");

		if (request.Parameters == null || request.Parameters.Count == 0)
			throw new InvalidOperationException("Authentication parameters are required.");

		if (string.IsNullOrWhiteSpace(request.EventId))
			throw new InvalidOperationException("eventId could not be resolved from payload.");

		if (string.IsNullOrWhiteSpace(request.EventType))
			throw new InvalidOperationException("eventType could not be resolved from payload.");

		if (string.IsNullOrWhiteSpace(request.AccountIdentifier))
			throw new InvalidOperationException("accountIdentifier could not be resolved from payload.");

		if (string.IsNullOrWhiteSpace(request.Transaction.Reference))
			throw new InvalidOperationException("transaction.reference could not be resolved from payload.");

		if (request.Transaction.Amount <= 0)
			throw new InvalidOperationException("transaction.amount must be greater than zero.");

		if (string.IsNullOrWhiteSpace(request.Transaction.Currency))
			throw new InvalidOperationException("transaction.currency could not be resolved from payload.");

		if (request.Transaction.PaymentDate == default)
			throw new InvalidOperationException("transaction.paymentDate could not be resolved from payload.");

		if (string.IsNullOrWhiteSpace(request.Transaction.Status))
			throw new InvalidOperationException("transaction.status could not be resolved from payload.");
	}

	private static string ResolveFallbackTarget(string fieldPath, string fieldName)
	{
		var key = !string.IsNullOrWhiteSpace(fieldPath) ? fieldPath : fieldName;

		return key switch
		{
			"trx_id" => "transaction.reference",
			"reference" => "transaction.reference",
			"external_reference" => "transaction.externalReference",
			"externalReference" => "transaction.externalReference",
			"msisdn" => "accountIdentifier",
			"accountIdentifier" => "accountIdentifier",
			"amount" => "transaction.amount",
			"currency" => "transaction.currency",
			"status" => "transaction.status",
			"paymentMethod" => "transaction.paymentMethod",
			"method" => "transaction.paymentMethod",
			"date" => "transaction.paymentDate",
			"paymentDate" => "transaction.paymentDate",
			"payer_name" => "payer.name",
			"payer.account_name" => "payer.name",
			"payer_account" => "payer.accountNumber",
			"account_number" => "payer.accountNumber",
			"bank" => "payer.bank",
			"payer_bank" => "payer.bank",
			"channel" => "metadata.channel",
			"branch_code" => "metadata.branchCode",
			"remarks" => "metadata.remarks",
			"event_id" => "eventId",
			"eventId" => "eventId",
			"event_type" => "eventType",
			"eventType" => "eventType",
			_ => string.Empty
		};
	}

	private static void Assign(LocalProcessedPaymentRequest request, string path, string value)
	{
		switch (path)
		{
			case "eventId":
				request.EventId = value;
				break;

			case "eventType":
				request.EventType = value;
				break;

			case "accountIdentifier":
				request.AccountIdentifier = value;
				break;

			case "transaction.reference":
				request.Transaction.Reference = value;
				break;

			case "transaction.externalReference":
				request.Transaction.ExternalReference = value;
				break;

			case "transaction.amount":
				request.Transaction.Amount = ParseDecimal(value) ?? 0m;
				break;

			case "transaction.currency":
				request.Transaction.Currency = value;
				break;

			case "transaction.paymentMethod":
				request.Transaction.PaymentMethod = value;
				break;

			case "transaction.paymentDate":
				request.Transaction.PaymentDate = ParseDateTime(value) ?? default;
				break;

			case "transaction.status":
				request.Transaction.Status = value;
				break;

			case "payer.name":
				request.Payer.Name = value;
				break;

			case "payer.accountNumber":
				request.Payer.AccountNumber = value;
				break;

			case "payer.bank":
				request.Payer.Bank = value;
				break;

			case "metadata.channel":
				request.Metadata.Channel = value;
				break;

			case "metadata.branchCode":
				request.Metadata.BranchCode = value;
				break;

			case "metadata.remarks":
				request.Metadata.Remarks = value;
				break;
		}
	}

	private static string ApplyFormatRule(string value, string? formatRule)
	{
		if (string.IsNullOrWhiteSpace(formatRule))
			return value;

		return formatRule.Trim().ToUpperInvariant() switch
		{
			"PHONE" => value.Replace(" ", string.Empty).Trim(),
			"UPPER" => value.ToUpperInvariant(),
			"LOWER" => value.ToLowerInvariant(),
			"TRIM" => value.Trim(),
			_ => value
		};
	}

	private static decimal? ParseDecimal(string? value)
	{
		if (string.IsNullOrWhiteSpace(value))
			return null;

		return decimal.TryParse(value, NumberStyles.Any, CultureInfo.InvariantCulture, out var result)
			? result
			: null;
	}

	private static DateTime? ParseDateTime(string? value)
	{
		if (string.IsNullOrWhiteSpace(value))
			return null;

		return DateTime.TryParse(value, null, DateTimeStyles.RoundtripKind, out var result)
			? result
			: null;
	}

	private static string? ReadString(JsonObject root, string? path)
	{
		if (root == null || string.IsNullOrWhiteSpace(path))
			return null;

		JsonNode? current = root;

		foreach (var part in path.Split('.', StringSplitOptions.RemoveEmptyEntries))
		{
			current = current?[part];
			if (current == null)
				return null;
		}

		return current.ToString();
	}
}