using ApiL3App.Models.Relay;

namespace ApiL3App.Services.Relay;

public sealed class MtlsOutboundAuthenticationHandler : IOutboundAuthenticationHandler
{
	public string Code => "MTLS";

	public Task ApplyAsync(
		HttpRequestMessage request,
		ClientEndpointRuntimeProfile endpoint,
		string payload,
		CancellationToken cancellationToken) => Task.CompletedTask;
}
