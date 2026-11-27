namespace ApiLayerApp.Services.Logging;

public static class LogSanitizer
{
	private static readonly HashSet<string> SensitiveHeaders = new(StringComparer.OrdinalIgnoreCase)
	{
		"Authorization",
		"Proxy-Authorization",
		"X-API-Key",
		"ApiKey",
		"X-Signature",
		"Signature",
		"Cookie",
		"Set-Cookie",
		"x-secure-authorization",
		"x-secure-api-key",
		"x-secure-signature"
	};

	private static readonly HashSet<string> SensitiveBodyKeys = new(StringComparer.OrdinalIgnoreCase)
	{
		"password",
		"token",
		"access_token",
		"refresh_token",
		"secret",
		"shared_secret",
		"api_key",
		"authorization",
		"authtoken"
	};

	public static Dictionary<string, string> SanitizeHeaders(IDictionary<string, string> headers)
	{
		var sanitized = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

		foreach (var header in headers)
		{
			sanitized[header.Key] = SensitiveHeaders.Contains(header.Key)
				? "***"
				: Truncate(header.Value, 256);
		}

		return sanitized;
	}

	public static string SummarizeBody(string? body, int maxLength = 2000)
	{
		if (string.IsNullOrWhiteSpace(body))
		{
			return string.Empty;
		}

		var masked = MaskKnownJsonSecrets(body);

		return masked.Length <= maxLength
			? masked
			: $"{masked[..maxLength]}... (truncated, total {masked.Length} chars)";
	}

	public static string Truncate(string? value, int maxLength = 256)
	{
		if (string.IsNullOrEmpty(value))
		{
			return string.Empty;
		}

		return value.Length <= maxLength
			? value
			: $"{value[..maxLength]}... (truncated)";
	}

	private static string MaskKnownJsonSecrets(string body)
	{
		try
		{
			using var document = System.Text.Json.JsonDocument.Parse(body);
			var sanitized = SanitizeElement(document.RootElement);
			return System.Text.Json.JsonSerializer.Serialize(
				sanitized,
				new System.Text.Json.JsonSerializerOptions { WriteIndented = false });
		}
		catch
		{
			return body;
		}
	}

	private static object? SanitizeElement(System.Text.Json.JsonElement element)
	{
		switch (element.ValueKind)
		{
			case System.Text.Json.JsonValueKind.Object:
				var obj = new Dictionary<string, object?>(StringComparer.OrdinalIgnoreCase);
				foreach (var property in element.EnumerateObject())
				{
					obj[property.Name] = SensitiveBodyKeys.Contains(property.Name)
						? "***"
						: SanitizeElement(property.Value);
				}
				return obj;

			case System.Text.Json.JsonValueKind.Array:
				return element.EnumerateArray().Select(SanitizeElement).ToList();

			case System.Text.Json.JsonValueKind.String:
				return element.GetString();

			case System.Text.Json.JsonValueKind.Number:
				return element.GetRawText();

			case System.Text.Json.JsonValueKind.True:
			case System.Text.Json.JsonValueKind.False:
				return element.GetBoolean();

			case System.Text.Json.JsonValueKind.Null:
			default:
				return null;
		}
	}
}
