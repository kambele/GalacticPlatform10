using ApiL3App.Models.Relay;

namespace ApiL3App.Services.Configuration;

public interface IClientConfigurationCache
{
	ClientConfigurationSnapshot? GetSnapshot();
	void SetSnapshot(ClientConfigurationSnapshot snapshot);
	bool TryGetEndpoint(string endpointCode, out ClientEndpointRuntimeProfile? profile);
}
