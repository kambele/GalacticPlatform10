namespace ApiL3App.Services.Logging;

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
		"Set-Cookie"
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

	public static string SummarizeBody(string? body, int maxLength = 1024)
	{
		if (string.IsNullOrEmpty(body))
		{
			return string.Empty;
		}

		return body.Length <= maxLength
			? body
			: $"{body[..maxLength]}... (truncated, total {body.Length} chars)";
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
}
