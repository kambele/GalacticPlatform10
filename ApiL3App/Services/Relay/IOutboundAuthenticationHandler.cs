using ApiL3App.Models.Relay;

namespace ApiL3App.Services.Relay;

public interface IOutboundAuthenticationHandler
{
	string Code { get; }

	Task ApplyAsync(
		HttpRequestMessage request,
		ClientEndpointRuntimeProfile endpoint,
		string payload,
		CancellationToken cancellationToken);
}
