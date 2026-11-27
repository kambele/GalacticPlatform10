using System.Net;
using System.Net.Http.Headers;
using System.Security.Authentication;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using ApiL3App.Models.Relay;
using ApiL3App.Services.Configuration;
using ApiL3App.Services.Logging;

namespace ApiL3App.Services.Relay;

public sealed class RelayService : IRelayService
{
	private static readonly HashSet<string> IgnoredRequestHeaders = new(StringComparer.OrdinalIgnoreCase)
	{
		"Host",
		"Content-Length",
		"Content-Type",
		"Transfer-Encoding",
		"Connection"
	};

	private static readonly HashSet<string> IgnoredResponseHeaders = new(StringComparer.OrdinalIgnoreCase)
	{
		"Transfer-Encoding",
		"Content-Length",
		"Connection",
		"Keep-Alive"
	};

	private readonly IClientConfigurationCache _cache;
	private readonly OutboundAuthenticationHandlerFactory _authenticationHandlerFactory;
	private readonly ILogger<RelayService> _logger;

	public RelayService(
		IClientConfigurationCache cache,
		OutboundAuthenticationHandlerFactory authenticationHandlerFactory,
		ILogger<RelayService> logger)
	{
		_cache = cache;
		_authenticationHandlerFactory = authenticationHandlerFactory;
		_logger = logger;
	}

	public async Task<RelayResponseEnvelope> RelayAsync(
		string endpointCode,
		RelayRequestEnvelope request,
		CancellationToken cancellationToken = default)
	{
		var resolvedEndpointCode = Uri.UnescapeDataString(endpointCode ?? string.Empty);
		var requestBody = request.Body ?? string.Empty;

		if (!_cache.TryGetEndpoint(resolvedEndpointCode, out var endpoint) || endpoint == null)
		{
			throw new KeyNotFoundException($"Client endpoint '{resolvedEndpointCode}' is not loaded in memory.");
		}

		if (!endpoint.IsEnabled)
		{
			throw new InvalidOperationException($"Client endpoint '{resolvedEndpointCode}' is disabled.");
		}

		var maxBytes = endpoint.MaxPayloadSizeKb > 0 ? endpoint.MaxPayloadSizeKb * 1024 : 0;
		if (maxBytes > 0 && requestBody.Length > maxBytes)
		{
			throw new InvalidOperationException(
				$"Payload exceeds the configured maximum size for endpoint '{resolvedEndpointCode}'.");
		}

		var targetUrl = BuildTargetUrl(endpoint, request.QueryString);
		var httpMethod = ResolveHttpMethod(endpoint.HttpMethod, request.Method);
		var contentType = ResolveContentType(endpoint.ContentType, request.ContentType);

		using var client = CreateHttpClient(endpoint);
		using var outbound = new HttpRequestMessage(httpMethod, targetUrl);

		if (AllowsRequestBody(httpMethod.Method))
		{
			outbound.Content = BuildHttpContent(requestBody, contentType);
		}

		foreach (var header in request.Headers)
		{
			if (IgnoredRequestHeaders.Contains(header.Key))
			{
				continue;
			}

			if (!outbound.Headers.TryAddWithoutValidation(header.Key, header.Value))
			{
				outbound.Content?.Headers.TryAddWithoutValidation(header.Key, header.Value);
			}
		}

		var handler = _authenticationHandlerFactory.Resolve(endpoint.Authentication.Code);
		await handler.ApplyAsync(outbound, endpoint, requestBody, cancellationToken);

		_logger.LogInformation(
			"ApiL3 relay outbound request. EndpointCode: {EndpointCode}, TargetUrl: {TargetUrl}, Method: {Method}, AuthenticationCode: {AuthenticationCode}, ContentType: {ContentType}, HeaderCount: {HeaderCount}, BodyLength: {BodyLength}, Headers: {@Headers}, Body: {Body}",
			resolvedEndpointCode,
			targetUrl,
			outbound.Method.Method,
			endpoint.Authentication.Code,
			outbound.Content?.Headers.ContentType?.ToString(),
			outbound.Headers.Count() + (outbound.Content?.Headers.Count() ?? 0),
			requestBody.Length,
			CollectHeaders(outbound),
			LogSanitizer.SummarizeBody(requestBody));

		using var response = await client.SendAsync(outbound, cancellationToken);
		var body = await response.Content.ReadAsStringAsync(cancellationToken);

		var result = new RelayResponseEnvelope
		{
			StatusCode = (int)response.StatusCode,
			ContentType = response.Content.Headers.ContentType?.ToString(),
			Body = body
		};

		foreach (var header in response.Headers)
		{
			if (!IgnoredResponseHeaders.Contains(header.Key))
			{
				result.Headers[header.Key] = string.Join(",", header.Value);
			}
		}

		foreach (var header in response.Content.Headers)
		{
			if (!IgnoredResponseHeaders.Contains(header.Key))
			{
				result.Headers[header.Key] = string.Join(",", header.Value);
			}
		}

		_logger.LogInformation(
			"ApiL3 relay upstream response. EndpointCode: {EndpointCode}, TargetUrl: {TargetUrl}, StatusCode: {StatusCode}, ContentType: {ContentType}, HeaderCount: {HeaderCount}, BodyLength: {BodyLength}, Headers: {@Headers}, Body: {Body}",
			resolvedEndpointCode,
			targetUrl,
			result.StatusCode,
			result.ContentType,
			result.Headers.Count,
			result.Body.Length,
			LogSanitizer.SanitizeHeaders(result.Headers),
			LogSanitizer.SummarizeBody(result.Body));

		return result;
	}

	private static HttpClient CreateHttpClient(ClientEndpointRuntimeProfile endpoint)
	{
		var handler = new HttpClientHandler
		{
			AutomaticDecompression = DecompressionMethods.All
		};

		if (endpoint.RequireMutualTls &&
			!string.IsNullOrWhiteSpace(endpoint.Authentication.CertificateReference) &&
			File.Exists(endpoint.Authentication.CertificateReference))
		{
#pragma warning disable SYSLIB0057
			var certificate = string.IsNullOrWhiteSpace(endpoint.Authentication.CertificatePassword)
				? new X509Certificate2(endpoint.Authentication.CertificateReference)
				: new X509Certificate2(
					endpoint.Authentication.CertificateReference,
					endpoint.Authentication.CertificatePassword);
#pragma warning restore SYSLIB0057

			handler.ClientCertificates.Add(certificate);
		}

		var protocols = ResolveTlsProtocols(endpoint.AllowedTlsVersion);
		if (protocols.HasValue)
		{
			handler.SslProtocols = protocols.Value;
		}

		return new HttpClient(handler)
		{
			Timeout = TimeSpan.FromSeconds(endpoint.TimeoutSeconds <= 0 ? 30 : endpoint.TimeoutSeconds)
		};
	}

	private static HttpMethod ResolveHttpMethod(string? endpointMethod, string? fallbackMethod)
	{
		var method = !string.IsNullOrWhiteSpace(endpointMethod)
			? endpointMethod.Trim().ToUpperInvariant()
			: (fallbackMethod ?? "POST").Trim().ToUpperInvariant();

		return method switch
		{
			"GET" => HttpMethod.Get,
			"POST" => HttpMethod.Post,
			"PUT" => HttpMethod.Put,
			"PATCH" => HttpMethod.Patch,
			_ => throw new NotSupportedException(
				$"HTTP method '{method}' is not supported. Allowed values: GET, POST, PUT, PATCH.")
		};
	}

	private static string ResolveContentType(string? endpointContentType, string? fallbackContentType)
	{
		var configuredRaw = (endpointContentType ?? string.Empty).Trim();
		var configured = configuredRaw.ToUpperInvariant();

		if (string.IsNullOrWhiteSpace(configuredRaw))
		{
			return !string.IsNullOrWhiteSpace(fallbackContentType)
				? fallbackContentType
				: "application/json";
		}

		var mapped = configured switch
		{
			"APPLICATION_JSON" => "application/json",
			"APPLICATION_XML" => "application/xml",
			"TEXT_XML" => "text/xml",
			"TEXT_PLAIN" => "text/plain",
			"TEXT_CSV" => "text/csv",
			"MULTIPART_FORM_DATA" => !string.IsNullOrWhiteSpace(fallbackContentType)
				? fallbackContentType
				: "multipart/form-data",
			"APPLICATION_FORM_URLENCODED" => "application/x-www-form-urlencoded",
			"APPLICATION_OCTET_STREAM" => "application/octet-stream",
			"APPLICATION_PDF" => "application/pdf",
			_ => null
		};

		if (!string.IsNullOrWhiteSpace(mapped))
		{
			return mapped;
		}

		if (configuredRaw.Contains('/'))
		{
			return configuredRaw;
		}

		return !string.IsNullOrWhiteSpace(fallbackContentType)
			? fallbackContentType
			: "application/json";
	}

	private static HttpContent BuildHttpContent(string body, string contentType)
	{
		var normalized = (contentType ?? string.Empty).Trim().ToLowerInvariant();

		if (normalized.StartsWith("application/octet-stream", StringComparison.OrdinalIgnoreCase) ||
			normalized.StartsWith("application/pdf", StringComparison.OrdinalIgnoreCase))
		{
			var bytes = Encoding.UTF8.GetBytes(body ?? string.Empty);
			var content = new ByteArrayContent(bytes);
			content.Headers.ContentType = MediaTypeHeaderValue.Parse(contentType);
			return content;
		}

		if (normalized.StartsWith("multipart/form-data", StringComparison.OrdinalIgnoreCase))
		{
			var content = new ByteArrayContent(Encoding.UTF8.GetBytes(body ?? string.Empty));
			content.Headers.ContentType = MediaTypeHeaderValue.Parse(contentType);
			return content;
		}

		var stringContent = new StringContent(body ?? string.Empty, Encoding.UTF8);
		stringContent.Headers.ContentType = MediaTypeHeaderValue.Parse(contentType);
		return stringContent;
	}

	private static SslProtocols? ResolveTlsProtocols(string? allowedTlsVersion)
	{
		return (allowedTlsVersion ?? string.Empty).Trim().ToUpperInvariant() switch
		{
			"TLS1.2" or "TLS12" => SslProtocols.Tls12,
			"TLS1.3" or "TLS13" => SslProtocols.Tls13,
			_ => null
		};
	}

	private static bool AllowsRequestBody(string method)
	{
		return method switch
		{
			"POST" => true,
			"PUT" => true,
			"PATCH" => true,
			_ => false
		};
	}

	private static string BuildTargetUrl(
		ClientEndpointRuntimeProfile endpoint,
		string queryString)
	{
		var baseUrl = endpoint.SecureChannel?.BaseUrl ?? endpoint.BaseUrl ?? string.Empty;
		var path = endpoint.Path ?? string.Empty;
		var url = $"{baseUrl.TrimEnd('/')}/{path.TrimStart('/')}";
		return string.IsNullOrWhiteSpace(queryString) ? url : $"{url}{queryString}";
	}

	private static Dictionary<string, string> CollectHeaders(HttpRequestMessage request)
	{
		var headers = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

		foreach (var header in request.Headers)
		{
			headers[header.Key] = string.Join(",", header.Value);
		}

		if (request.Content != null)
		{
			foreach (var header in request.Content.Headers)
			{
				headers[header.Key] = string.Join(",", header.Value);
			}
		}

		return LogSanitizer.SanitizeHeaders(headers);
	}
}
