using System.Text;
using System.Text.Json;
using ApiL1App.Models.ApiLayerApp;
using ApiL1App.Models.Config;
using ApiL1App.Models.Payments;
using Microsoft.Extensions.Options;

namespace ApiL1App.Services;

public class ApiLayerAppProcessingResult
{
	public bool Success { get; set; }
	public int StatusCode { get; set; }
	public string ResponseBody { get; set; } = string.Empty;
	public PaymentIngestResponse? ParsedResponse { get; set; }
}

public class ApiLayerAppPaymentProcessingClient : IApiLayerAppPaymentProcessingClient
{
	private readonly HttpClient _httpClient;
	private readonly Layer1Options _options;
	private readonly ILogger<ApiLayerAppPaymentProcessingClient> _logger;
	private readonly ISecureChannelRequestEnricher _secureChannelRequestEnricher;

	public ApiLayerAppPaymentProcessingClient(
		HttpClient httpClient,
		IOptions<Layer1Options> options,
		ILogger<ApiLayerAppPaymentProcessingClient> logger,
		ISecureChannelRequestEnricher secureChannelRequestEnricher)
	{
		_httpClient = httpClient;
		_options = options.Value;
		_logger = logger;
		_secureChannelRequestEnricher = secureChannelRequestEnricher;
	}

	public Task<ApiLayerAppProcessingResult> SendLocalAsync(
		LocalProcessedPaymentRequest request,
		CancellationToken cancellationToken = default)
	{
		if (request == null)
			throw new ArgumentNullException(nameof(request));

		return PostAsync(
			_options.ApiLayerApp.LocalProcessingEndpoint,
			request,
			"LOCAL",
			cancellationToken);
	}

	public Task<ApiLayerAppProcessingResult> SendCentralAsync(
		CentralProcessedPaymentRequest request,
		CancellationToken cancellationToken = default)
	{
		if (request == null)
			throw new ArgumentNullException(nameof(request));

		return PostAsync(
			_options.ApiLayerApp.CentralProcessingEndpoint,
			request,
			"CENTRAL",
			cancellationToken);
	}

	private async Task<ApiLayerAppProcessingResult> PostAsync(
		string endpoint,
		object request,
		string mode,
		CancellationToken cancellationToken)
	{
		var baseUrl = _secureChannelRequestEnricher.ResolveBaseUrl();

		if (string.IsNullOrWhiteSpace(baseUrl))
			throw new InvalidOperationException("Layer1.ApiLayerApp.BaseUrl is not configured.");

		if (string.IsNullOrWhiteSpace(endpoint))
			throw new InvalidOperationException($"Layer1.ApiLayerApp endpoint for {mode} processing is not configured.");

		var url = $"{baseUrl.TrimEnd('/')}/{endpoint.TrimStart('/')}";

		var json = JsonSerializer.Serialize(request, new JsonSerializerOptions
		{
			PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
			WriteIndented = true
		});

		_logger.LogInformation(
			"Outbound {Mode} request to {Url} with payload: {Payload}",
			mode,
			url,
			json);

		using var httpRequest = new HttpRequestMessage(HttpMethod.Post, url)
		{
			Content = new StringContent(json, Encoding.UTF8, "application/json")
		};

		_secureChannelRequestEnricher.Apply(httpRequest, json);

		using var response = await _httpClient.SendAsync(httpRequest, cancellationToken);
		var responseBody = await response.Content.ReadAsStringAsync(cancellationToken);

		_logger.LogInformation(
			"Inbound {Mode} response from {Url}. Status: {StatusCode}, Body: {ResponseBody}",
			mode,
			url,
			(int)response.StatusCode,
			responseBody);

		PaymentIngestResponse? parsed = null;

		try
		{
			parsed = JsonSerializer.Deserialize<PaymentIngestResponse>(
				responseBody,
				new JsonSerializerOptions
				{
					PropertyNameCaseInsensitive = true
				});
		}
		catch (Exception ex)
		{
			_logger.LogWarning(
				ex,
				"Could not deserialize ApiLayerApp {Mode} response body. Raw body: {ResponseBody}",
				mode,
				responseBody);
		}

		return new ApiLayerAppProcessingResult
		{
			Success = response.IsSuccessStatusCode,
			StatusCode = (int)response.StatusCode,
			ResponseBody = responseBody,
			ParsedResponse = parsed
		};
	}
}
