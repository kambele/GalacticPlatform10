using ApiL3App.Models.Relay;

namespace ApiL3App.Services.Relay;

public sealed class NoneOutboundAuthenticationHandler : IOutboundAuthenticationHandler
{
	public string Code => "NONE";

	public Task ApplyAsync(
		HttpRequestMessage request,
		ClientEndpointRuntimeProfile endpoint,
		string payload,
		CancellationToken cancellationToken) => Task.CompletedTask;
}
