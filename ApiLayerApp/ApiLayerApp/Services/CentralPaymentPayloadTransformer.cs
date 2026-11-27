using System.Data;
using System.Globalization;
using System.Text.Json;
using System.Text.Json.Nodes;
using ApiLayerApp.ModelView;
using Dapper;

namespace ApiLayerApp.Services;

public class CentralPaymentPayloadTransformer : ICentralPaymentPayloadTransformer
{
	private readonly IDbConnection _db;
	private readonly IInboundPayloadValueResolver _valueResolver;
	private readonly ILogger<CentralPaymentPayloadTransformer> _logger;

	public CentralPaymentPayloadTransformer(
		IDbConnection db,
		IInboundPayloadValueResolver valueResolver,
		ILogger<CentralPaymentPayloadTransformer> logger)
	{
		_db = db;
		_valueResolver = valueResolver;
		_logger = logger;
	}

	public async Task<NormalizedPaymentEventRequest> TransformAsync(
		CentralPaymentIngestRequest request,
		CancellationToken cancellationToken = default)
	{
		if (request?.Payload == null)
			throw new InvalidOperationException("Missing provider payload.");

		if (!request.PayloadFormatId.HasValue || request.PayloadFormatId <= 0)
			throw new InvalidOperationException("Missing or invalid payloadFormatId.");

		var mappings = await LoadMappingsAsync(
			request.PayloadFormatId.Value,
			cancellationToken);

		if (mappings.Count == 0)
			throw new InvalidOperationException($"No active mappings found for payloadFormatId={request.PayloadFormatId}.");

		var context = BuildInboundContext(request.Payload);
		var output = new JsonObject();

		foreach (var mapping in mappings.OrderBy(x => x.SortOrder).ThenBy(x => x.PayloadFieldId))
		{
			var targetPath = mapping.TargetFieldPath;

			if (string.IsNullOrWhiteSpace(targetPath))
				continue;

			var expression = BuildSourceExpression(mapping);

			var resolved = await _valueResolver.ResolveAsync(
				expression,
				context,
				cancellationToken);

			if (string.IsNullOrWhiteSpace(resolved) && !string.IsNullOrWhiteSpace(mapping.DefaultValue))
			{
				resolved = await _valueResolver.ResolveAsync(
					mapping.DefaultValue,
					context,
					cancellationToken);
			}

			if (string.IsNullOrWhiteSpace(resolved) && !string.IsNullOrWhiteSpace(mapping.TargetDefaultValue))
			{
				resolved = await _valueResolver.ResolveAsync(
					mapping.TargetDefaultValue,
					context,
					cancellationToken);
			}

			if (string.IsNullOrWhiteSpace(resolved))
			{
				if (mapping.Required)
				{
					_logger.LogWarning(
						"Required inbound field '{FieldPath}' resolved empty for target '{TargetFieldPath}'.",
						mapping.FieldPath,
						mapping.TargetFieldPath);
				}

				continue;
			}

			var formatted = ApplyFormatRules(
				resolved,
				mapping.FormatRule,
				mapping.TargetFormatRule,
				mapping.DataType,
				mapping.TargetDataType);

			var typed = CoerceValue(
				formatted,
				mapping.TargetDataType ?? mapping.DataType);

			WriteJsonPathValue(output, targetPath, typed);
		}

		ApplyFallbacks(output, request.Payload);

		var normalized = DeserializeNormalized(output);

		return normalized;
	}

	private async Task<List<PayloadFieldMappingRow>> LoadMappingsAsync(
		long payloadFormatId,
		CancellationToken cancellationToken)
	{
		const string sql = @"
SELECT
    pff.id AS PayloadFieldId,
    pff.payload_format AS PayloadFormatId,
    pff.field_name AS FieldName,
    pff.field_code AS FieldCode,
    pff.display_name AS DisplayName,
    pff.field_path AS FieldPath,
    pff.node_type AS NodeType,
    pff.data_type AS DataType,
    pff.length AS Length,
    pff.precision AS Precision,
    pff.scale AS Scale,
    ISNULL(pff.required, 0) AS Required,
    ISNULL(pff.is_key, 0) AS IsKey,
    pff.default_value AS DefaultValue,
    pff.enum_values AS EnumValues,
    pff.format_rule AS FormatRule,
    ISNULL(pff.sort_order, 0) AS SortOrder,
    pff.mapped_payment_event_field AS MappedPaymentEventFieldId,

    pef.id AS TargetFieldId,
    pef.field_name AS TargetFieldName,
    pef.field_code AS TargetFieldCode,
    pef.display_name AS TargetDisplayName,
    pef.field_path AS TargetFieldPath,
    pef.node_type AS TargetNodeType,
    pef.data_type AS TargetDataType,
    pef.default_value AS TargetDefaultValue,
    pef.enum_values AS TargetEnumValues,
    pef.format_rule AS TargetFormatRule
FROM payload_format_fields pff
JOIN payment_event_fields pef
    ON pef.id = pff.mapped_payment_event_field
   AND ISNULL(pef.is_deleted, 0) = 0
   AND ISNULL(pef.is_active, 1) = 1
WHERE pff.payload_format = @PayloadFormatId
  AND ISNULL(pff.is_deleted, 0) = 0
  AND ISNULL(pff.is_active, 1) = 1
ORDER BY ISNULL(pff.sort_order, 999999), pff.id;
";

		var rows = await _db.QueryAsync<PayloadFieldMappingRow>(
			new CommandDefinition(
				sql,
				new { PayloadFormatId = payloadFormatId },
				cancellationToken: cancellationToken));

		return rows.ToList();
	}

	private static string BuildSourceExpression(PayloadFieldMappingRow mapping)
	{
		if (!string.IsNullOrWhiteSpace(mapping.DefaultValue) &&
			(mapping.DefaultValue.StartsWith("STATIC:", StringComparison.OrdinalIgnoreCase)
			 || mapping.DefaultValue.StartsWith("PAYLOAD:", StringComparison.OrdinalIgnoreCase)
			 || mapping.DefaultValue.StartsWith("COLUMN:", StringComparison.OrdinalIgnoreCase)
			 || mapping.DefaultValue.StartsWith("SQL:", StringComparison.OrdinalIgnoreCase)
			 || mapping.DefaultValue.StartsWith("EXPR:", StringComparison.OrdinalIgnoreCase)
			 || mapping.DefaultValue.Contains("{{", StringComparison.OrdinalIgnoreCase)))
		{
			return mapping.DefaultValue;
		}

		if (!string.IsNullOrWhiteSpace(mapping.FieldPath))
			return $"PAYLOAD:{mapping.FieldPath}";

		if (!string.IsNullOrWhiteSpace(mapping.FieldName))
			return $"PAYLOAD:{mapping.FieldName}";

		return "EMPTY";
	}

	private static InboundPayloadDataContext BuildInboundContext(JsonObject payload)
	{
		var context = new InboundPayloadDataContext();

		FlattenJson(payload, string.Empty, context.Values);

		context.Values["now_utc"] = DateTime.UtcNow;
		context.Values["now_local"] = DateTime.Now;
		context.Values["guid_new"] = Guid.NewGuid().ToString("D");

		return context;
	}

	private static void FlattenJson(
		JsonNode? node,
		string prefix,
		Dictionary<string, object?> values)
	{
		if (node == null)
			return;

		if (node is JsonObject obj)
		{
			foreach (var item in obj)
			{
				var path = string.IsNullOrWhiteSpace(prefix)
					? item.Key
					: $"{prefix}.{item.Key}";

				FlattenJson(item.Value, path, values);
			}

			return;
		}

		if (node is JsonArray arr)
		{
			for (var i = 0; i < arr.Count; i++)
			{
				FlattenJson(arr[i], $"{prefix}[{i}]", values);
			}

			return;
		}

		values[NormalizePayloadKey(prefix)] = ExtractScalar(node);
	}

	private static string NormalizePayloadKey(string value)
	{
		return value.Trim()
			.Replace("$.", "")
			.Replace(".", "_")
			.Replace("[", "_")
			.Replace("]", "");
	}

	private static object? ExtractScalar(JsonNode node)
	{
		if (node is JsonValue jsonValue)
		{
			if (jsonValue.TryGetValue<string>(out var s))
				return s;

			if (jsonValue.TryGetValue<decimal>(out var d))
				return d;

			if (jsonValue.TryGetValue<long>(out var l))
				return l;

			if (jsonValue.TryGetValue<int>(out var i))
				return i;

			if (jsonValue.TryGetValue<bool>(out var b))
				return b;

			if (jsonValue.TryGetValue<DateTime>(out var dt))
				return dt;
		}

		return node.ToJsonString();
	}

	private static object? ApplyFormatRules(
		string value,
		string? sourceRule,
		string? targetRule,
		string? sourceDataType,
		string? targetDataType)
	{
		object? result = ApplySingleFormatRule(value, sourceRule, sourceDataType);
		result = ApplySingleFormatRule(result?.ToString(), targetRule, targetDataType);
		return result;
	}

	private static object? ApplySingleFormatRule(
		string? value,
		string? rule,
		string? dataType)
	{
		if (value == null)
			return null;

		var text = value;

		if (!string.IsNullOrWhiteSpace(rule))
		{
			foreach (var rawRule in rule.Split(new[] { '|', ';', ',' }, StringSplitOptions.RemoveEmptyEntries))
			{
				var normalizedRule = rawRule.Trim().ToUpperInvariant();

				if (normalizedRule == "TRIM")
					text = text.Trim();

				else if (normalizedRule == "UPPER")
					text = text.ToUpperInvariant();

				else if (normalizedRule == "LOWER")
					text = text.ToLowerInvariant();

				else if (normalizedRule == "PHONE")
					text = NormalizePhone(text);

				else if (normalizedRule == "ISO_DATETIME" || normalizedRule == "DATE")
					text = (ParseDateTime(text) ?? DateTime.UtcNow).ToString("O");

				else if (normalizedRule == "DECIMAL")
					text = (ParseDecimal(text) ?? 0m).ToString(CultureInfo.InvariantCulture);

				else if (normalizedRule == "NOW_UTC")
					text = DateTime.UtcNow.ToString("O");

				else if (normalizedRule == "GUID" || normalizedRule == "GUID:NEW")
					text = Guid.NewGuid().ToString("D");
			}
		}

		return CoerceValue(text, dataType);
	}

	private static object? CoerceValue(object? value, string? dataType)
	{
		if (value == null)
			return null;

		var text = value.ToString();

		if (string.IsNullOrWhiteSpace(text))
			return null;

		return (dataType ?? "STRING").Trim().ToUpperInvariant() switch
		{
			"DECIMAL" or "MONEY" or "NUMERIC" => ParseDecimal(text) ?? 0m,
			"INT" or "INTEGER" => int.TryParse(text, out var i) ? i : 0,
			"BIGINT" => long.TryParse(text, out var l) ? l : 0L,
			"DATETIME" or "DATE" => ParseDateTime(text) ?? DateTime.UtcNow,
			"BIT" or "BOOL" or "BOOLEAN" => ParseBool(text),
			_ => text
		};
	}

	private static bool ParseBool(string value)
	{
		if (bool.TryParse(value, out var b))
			return b;

		return value.Trim().ToUpperInvariant() switch
		{
			"1" or "Y" or "YES" or "TRUE" => true,
			_ => false
		};
	}

	private static string NormalizePhone(string value)
	{
		var trimmed = value.Trim().Replace(" ", "").Replace("-", "");

		if (trimmed.StartsWith("+264"))
			return "0" + trimmed[4..];

		if (trimmed.StartsWith("264"))
			return "0" + trimmed[3..];

		return trimmed;
	}

	private static decimal? ParseDecimal(string? value)
	{
		if (string.IsNullOrWhiteSpace(value))
			return null;

		return decimal.TryParse(
			value.Replace(",", "").Trim(),
			NumberStyles.Any,
			CultureInfo.InvariantCulture,
			out var result)
			? result
			: null;
	}

	private static DateTime? ParseDateTime(string? value)
	{
		if (string.IsNullOrWhiteSpace(value))
			return null;

		var formats = new[]
		{
			"yyyy-MM-dd HH:mm:ss",
			"yyyy-MM-ddTHH:mm:ss",
			"yyyy-MM-ddTHH:mm:ssZ",
			"yyyy-MM-ddTHH:mm:ss.fffZ",
			"yyyy-MM-dd",
			"dd/MM/yyyy HH:mm:ss",
			"dd/MM/yyyy"
		};

		if (DateTime.TryParseExact(
				value,
				formats,
				CultureInfo.InvariantCulture,
				DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal,
				out var exact))
			return exact;

		return DateTime.TryParse(
			value,
			CultureInfo.InvariantCulture,
			DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal,
			out var parsed)
			? parsed
			: null;
	}

	private static void ApplyFallbacks(JsonObject output, JsonObject payload)
	{
		EnsureJsonValue(output, "eventId", ReadRawString(payload, "eventId") ?? ReadRawString(payload, "event_id") ?? ReadRawString(payload, "trx_id"));
		EnsureJsonValue(output, "eventType", "PAYMENT_RECEIVED");
		EnsureJsonValue(output, "accountIdentifier", ReadRawString(payload, "accountIdentifier") ?? ReadRawString(payload, "account_identifier") ?? ReadRawString(payload, "msisdn"));
		EnsureJsonValue(output, "transaction.reference", ReadRawString(payload, "reference") ?? ReadRawString(payload, "trx_id"));
		EnsureJsonValue(output, "transaction.externalReference", ReadRawString(payload, "external_reference") ?? ReadRawString(payload, "externalReference"));
		EnsureJsonValue(output, "transaction.amount", ParseDecimal(ReadRawString(payload, "amount")) ?? 0m);
		EnsureJsonValue(output, "transaction.currency", ReadRawString(payload, "currency") ?? "NAD");
		EnsureJsonValue(output, "transaction.paymentMethod", ReadRawString(payload, "paymentMethod") ?? ReadRawString(payload, "method") ?? ReadRawString(payload, "channel"));
		EnsureJsonValue(output, "transaction.paymentDate", ParseDateTime(ReadRawString(payload, "paymentDate") ?? ReadRawString(payload, "date")) ?? DateTime.UtcNow);
		EnsureJsonValue(output, "transaction.status", ReadRawString(payload, "status") ?? "SUCCESS");
		EnsureJsonValue(output, "payer.name", ReadRawString(payload, "payer_name"));
		EnsureJsonValue(output, "payer.accountNumber", ReadRawString(payload, "payer_account"));
		EnsureJsonValue(output, "payer.bank", ReadRawString(payload, "bank"));
		EnsureJsonValue(output, "metadata.channel", ReadRawString(payload, "channel"));
		EnsureJsonValue(output, "metadata.branchCode", ReadRawString(payload, "branch_code"));
		EnsureJsonValue(output, "metadata.remarks", ReadRawString(payload, "remarks"));
	}

	private static string? ReadRawString(JsonObject payload, string path)
	{
		if (!payload.TryGetPropertyValue(path, out var node) || node == null)
			return null;

		return ExtractScalar(node)?.ToString();
	}

	private static void EnsureJsonValue(JsonObject root, string path, object? value)
	{
		if (ReadJsonPath(root, path) != null)
			return;

		if (value == null)
			return;

		WriteJsonPathValue(root, path, value);
	}

	private static JsonNode? ReadJsonPath(JsonObject root, string path)
	{
		JsonNode? current = root;

		foreach (var part in path.Split('.', StringSplitOptions.RemoveEmptyEntries))
		{
			if (current is not JsonObject obj)
				return null;

			if (!obj.TryGetPropertyValue(part, out current))
				return null;
		}

		return current;
	}

	private static void WriteJsonPathValue(JsonObject root, string path, object? value)
	{
		var parts = path.Split('.', StringSplitOptions.RemoveEmptyEntries);

		JsonObject current = root;

		for (var i = 0; i < parts.Length; i++)
		{
			var part = parts[i];
			var isLast = i == parts.Length - 1;

			if (isLast)
			{
				current[part] = ToJsonNode(value);
				return;
			}

			if (current[part] is not JsonObject next)
			{
				next = new JsonObject();
				current[part] = next;
			}

			current = next;
		}
	}

	private static JsonNode? ToJsonNode(object? value)
	{
		if (value == null)
			return null;

		return value switch
		{
			string s => JsonValue.Create(s),
			decimal d => JsonValue.Create(d),
			int i => JsonValue.Create(i),
			long l => JsonValue.Create(l),
			bool b => JsonValue.Create(b),
			DateTime dt => JsonValue.Create(dt),
			_ => JsonValue.Create(value.ToString())
		};
	}

	private static NormalizedPaymentEventRequest DeserializeNormalized(JsonObject output)
	{
		var normalized = JsonSerializer.Deserialize<NormalizedPaymentEventRequest>(
			output.ToJsonString(),
			new JsonSerializerOptions
			{
				PropertyNameCaseInsensitive = true
			});

		return normalized
			   ?? throw new InvalidOperationException("Failed to deserialize normalized payment event.");
	}

	private sealed class PayloadFieldMappingRow
	{
		public long PayloadFieldId { get; set; }
		public long PayloadFormatId { get; set; }
		public string? FieldName { get; set; }
		public string? FieldCode { get; set; }
		public string? DisplayName { get; set; }
		public string? FieldPath { get; set; }
		public string? NodeType { get; set; }
		public string? DataType { get; set; }
		public int? Length { get; set; }
		public int? Precision { get; set; }
		public int? Scale { get; set; }
		public bool Required { get; set; }
		public bool? IsKey { get; set; }
		public string? DefaultValue { get; set; }
		public string? EnumValues { get; set; }
		public string? FormatRule { get; set; }
		public int SortOrder { get; set; }
		public long? MappedPaymentEventFieldId { get; set; }

		public long? TargetFieldId { get; set; }
		public string? TargetFieldName { get; set; }
		public string? TargetFieldCode { get; set; }
		public string? TargetDisplayName { get; set; }
		public string? TargetFieldPath { get; set; }
		public string? TargetNodeType { get; set; }
		public string? TargetDataType { get; set; }
		public string? TargetDefaultValue { get; set; }
		public string? TargetEnumValues { get; set; }
		public string? TargetFormatRule { get; set; }
	}
}