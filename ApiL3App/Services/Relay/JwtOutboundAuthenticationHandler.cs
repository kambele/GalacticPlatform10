using System.Net.Http.Headers;
using ApiL3App.Models.Relay;

namespace ApiL3App.Services.Relay;

public sealed class JwtOutboundAuthenticationHandler : IOutboundAuthenticationHandler
{
	public string Code => "JWT";

	public Task ApplyAsync(
		HttpRequestMessage request,
		ClientEndpointRuntimeProfile endpoint,
		string payload,
		CancellationToken cancellationToken)
	{
		if (!string.IsNullOrWhiteSpace(endpoint.Authentication.SecretReference))
		{
			request.Headers.Authorization =
				new AuthenticationHeaderValue("Bearer", endpoint.Authentication.SecretReference);
		}

		return Task.CompletedTask;
	}
}
