using ApiL3App.Models.Relay;

namespace ApiL3App.Services.Relay;

public interface IRelayService
{
	Task<RelayResponseEnvelope> RelayAsync(
		string endpointCode,
		RelayRequestEnvelope request,
		CancellationToken cancellationToken = default);
}
