using ApiL3App.Models.Relay;

namespace ApiL3App.Services.Relay;

public sealed class ApiKeyOutboundAuthenticationHandler : IOutboundAuthenticationHandler
{
	public string Code => "API_KEY";

	public Task ApplyAsync(
		HttpRequestMessage request,
		ClientEndpointRuntimeProfile endpoint,
		string payload,
		CancellationToken cancellationToken)
	{
		var apiKey = endpoint.Authentication.ApiKey ?? endpoint.Authentication.SecretReference;
		if (!string.IsNullOrWhiteSpace(apiKey))
		{
			request.Headers.TryAddWithoutValidation("X-API-Key", apiKey);
		}

		return Task.CompletedTask;
	}
}
