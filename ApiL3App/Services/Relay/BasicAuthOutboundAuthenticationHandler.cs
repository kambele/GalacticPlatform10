using System.Net.Http.Headers;
using System.Text;
using ApiL3App.Models.Relay;

namespace ApiL3App.Services.Relay;

public sealed class BasicAuthOutboundAuthenticationHandler : IOutboundAuthenticationHandler
{
	public string Code => "BASIC_AUTH";

	public Task ApplyAsync(
		HttpRequestMessage request,
		ClientEndpointRuntimeProfile endpoint,
		string payload,
		CancellationToken cancellationToken)
	{
		if (string.IsNullOrWhiteSpace(endpoint.Authentication.Username) ||
			string.IsNullOrWhiteSpace(endpoint.Authentication.Password))
		{
			return Task.CompletedTask;
		}

		var raw = $"{endpoint.Authentication.Username}:{endpoint.Authentication.Password}";
		var encoded = Convert.ToBase64String(Encoding.UTF8.GetBytes(raw));
		request.Headers.Authorization = new AuthenticationHeaderValue("Basic", encoded);

		return Task.CompletedTask;
	}
}
