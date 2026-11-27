using System.Text;
using System.Text.Json;
using ApiL1App.Models.ApiLayerApp;
using ApiL1App.Models.Config;
using Microsoft.Extensions.Options;

namespace ApiL1App.Services;

public class ApiLayerAppAuthenticationClient : IApiLayerAppAuthenticationClient
{
	private readonly HttpClient _httpClient;
	private readonly Layer1Options _options;

	public ApiLayerAppAuthenticationClient(HttpClient httpClient, IOptions<Layer1Options> options)
	{
		_httpClient = httpClient;
		_options = options.Value;
	}

	public async Task<ProviderLoginResponse> LoginAsync(
		ProviderLoginRequest request,
		CancellationToken cancellationToken = default)
	{
		var url = $"{_options.ApiLayerApp.BaseUrl.TrimEnd('/')}/{_options.ApiLayerApp.LoginEndpoint.TrimStart('/')}";

		var json = JsonSerializer.Serialize(request, new JsonSerializerOptions
		{
			PropertyNamingPolicy = JsonNamingPolicy.CamelCase
		});

		using var httpRequest = new HttpRequestMessage(HttpMethod.Post, url);
		httpRequest.Content = new StringContent(json, Encoding.UTF8, "application/json");

		using var response = await _httpClient.SendAsync(httpRequest, cancellationToken);
		var body = await response.Content.ReadAsStringAsync(cancellationToken);

		var result = JsonSerializer.Deserialize<ProviderLoginResponse>(
			body,
			new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

		return result ?? new ProviderLoginResponse
		{
			Authenticated = false,
			Message = "Empty login response from ApiLayerApp."
		};
	}
}
