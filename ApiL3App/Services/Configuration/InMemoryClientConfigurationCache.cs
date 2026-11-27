using ApiL3App.Models.Relay;

namespace ApiL3App.Services.Configuration;

public sealed class InMemoryClientConfigurationCache : IClientConfigurationCache
{
	private readonly object _sync = new();
	private ClientConfigurationSnapshot? _snapshot;

	public ClientConfigurationSnapshot? GetSnapshot()
	{
		lock (_sync)
		{
			return _snapshot;
		}
	}

	public void SetSnapshot(ClientConfigurationSnapshot snapshot)
	{
		lock (_sync)
		{
			_snapshot = snapshot;
		}
	}

	public bool TryGetEndpoint(string endpointCode, out ClientEndpointRuntimeProfile? profile)
	{
		lock (_sync)
		{
			if (_snapshot != null &&
				_snapshot.Endpoints.TryGetValue(endpointCode, out var cached))
			{
				profile = cached;
				return true;
			}
		}

		profile = null;
		return false;
	}
}
