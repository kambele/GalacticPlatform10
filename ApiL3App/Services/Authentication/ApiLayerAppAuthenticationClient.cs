using System.Text;
using System.Text.Json;
using ApiL3App.Models.Auth;
using ApiL3App.Models.Config;
using ApiL3App.Services.Logging;
using Microsoft.Extensions.Options;

namespace ApiL3App.Services.Authentication;

public sealed class ApiLayerAppAuthenticationClient : IApiLayerAppAuthenticationClient
{
	private static readonly JsonSerializerOptions SerializerOptions = new()
	{
		PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
		PropertyNameCaseInsensitive = true
	};

	private readonly HttpClient _httpClient;
	private readonly ApiL3Options _options;
	private readonly ILogger<ApiLayerAppAuthenticationClient> _logger;

	public ApiLayerAppAuthenticationClient(
		HttpClient httpClient,
		IOptions<ApiL3Options> options,
		ILogger<ApiLayerAppAuthenticationClient> logger)
	{
		_httpClient = httpClient;
		_options = options.Value;
		_logger = logger;
	}

	public async Task<ClientEndpointStartupAuthResponse> AuthenticateAsync(
		ClientEndpointStartupAuthRequest request,
		CancellationToken cancellationToken = default)
	{
		var url =
			$"{_options.ApiLayerApp.BaseUrl.TrimEnd('/')}/{_options.ApiLayerApp.ClientEndpointLoginPath.TrimStart('/')}";

		var payload = JsonSerializer.Serialize(request, SerializerOptions);

		_logger.LogInformation(
			"ApiL3 startup auth request. Url: {Url}, ClientEndpoint: {ClientEndpoint}, AuthenticationType: {AuthenticationType}, Body: {Body}",
			url,
			request.ClientEndpoint,
			request.AuthenticationType,
			LogSanitizer.SummarizeBody(payload));

		using var message = new HttpRequestMessage(HttpMethod.Post, url)
		{
			Content = new StringContent(payload, Encoding.UTF8, "application/json")
		};

		using var response = await _httpClient.SendAsync(message, cancellationToken);
		var body = await response.Content.ReadAsStringAsync(cancellationToken);

		_logger.LogInformation(
			"ApiL3 startup auth response. Url: {Url}, StatusCode: {StatusCode}, BodyLength: {BodyLength}, Body: {Body}",
			url,
			(int)response.StatusCode,
			body.Length,
			LogSanitizer.SummarizeBody(body));

		var result = JsonSerializer.Deserialize<ClientEndpointStartupAuthResponse>(body, SerializerOptions);

		return result ?? new ClientEndpointStartupAuthResponse
		{
			Authenticated = false,
			Message = "ApiLayerApp returned an empty startup authentication response."
		};
	}
}
