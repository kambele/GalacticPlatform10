namespace ApiL3App.Services;

public sealed class ClientEndpointBootstrapStateStore
{
	private readonly object _sync = new();
	private ClientEndpointBootstrapState _state = new();

	public void SetInProgress(IEnumerable<string> endpointCodes)
	{
		lock (_sync)
		{
			_state = new ClientEndpointBootstrapState
			{
				IsAuthenticated = false,
				Message = "Bootstrap in progress.",
				UpdatedAtUtc = DateTime.UtcNow,
				Endpoints = endpointCodes
					.Select(x => new ClientEndpointBootstrapEndpointState
					{
						ClientEndpointCode = x,
						IsAuthenticated = false,
						Message = "Pending",
						UpdatedAtUtc = DateTime.UtcNow
					})
					.ToList()
			};
		}
	}

	public void SetEndpointAuthenticated(string clientEndpointCode, string message, string? correlationId)
	{
		lock (_sync)
		{
			var endpoints = CloneEndpoints(_state.Endpoints);
			var existing = endpoints.FirstOrDefault(x =>
				string.Equals(x.ClientEndpointCode, clientEndpointCode, StringComparison.OrdinalIgnoreCase));

			if (existing == null)
			{
				existing = new ClientEndpointBootstrapEndpointState
				{
					ClientEndpointCode = clientEndpointCode
				};
				endpoints.Add(existing);
			}

			existing.IsAuthenticated = true;
			existing.Message = message;
			existing.CorrelationId = correlationId;
			existing.UpdatedAtUtc = DateTime.UtcNow;

			_state = BuildAggregateState(endpoints, "Bootstrap updated.");
		}
	}

	public void SetEndpointFailed(string clientEndpointCode, string message, string? correlationId)
	{
		lock (_sync)
		{
			var endpoints = CloneEndpoints(_state.Endpoints);
			var existing = endpoints.FirstOrDefault(x =>
				string.Equals(x.ClientEndpointCode, clientEndpointCode, StringComparison.OrdinalIgnoreCase));

			if (existing == null)
			{
				existing = new ClientEndpointBootstrapEndpointState
				{
					ClientEndpointCode = clientEndpointCode
				};
				endpoints.Add(existing);
			}

			existing.IsAuthenticated = false;
			existing.Message = message;
			existing.CorrelationId = correlationId;
			existing.UpdatedAtUtc = DateTime.UtcNow;

			_state = BuildAggregateState(endpoints, "Bootstrap failed.");
		}
	}

	public ClientEndpointBootstrapState GetSnapshot()
	{
		lock (_sync)
		{
			return new ClientEndpointBootstrapState
			{
				IsAuthenticated = _state.IsAuthenticated,
				Message = _state.Message,
				UpdatedAtUtc = _state.UpdatedAtUtc,
				Endpoints = CloneEndpoints(_state.Endpoints)
			};
		}
	}

	private static ClientEndpointBootstrapState BuildAggregateState(
		List<ClientEndpointBootstrapEndpointState> endpoints,
		string fallbackMessage)
	{
		var allSucceeded = endpoints.Count > 0 && endpoints.All(x => x.IsAuthenticated);
		var failed = endpoints.Where(x => !x.IsAuthenticated).Select(x => x.ClientEndpointCode).ToList();

		var message = allSucceeded
			? "All bootstrap endpoints authenticated."
			: failed.Count > 0
				? $"Bootstrap failed for: {string.Join(", ", failed)}"
				: fallbackMessage;

		return new ClientEndpointBootstrapState
		{
			IsAuthenticated = allSucceeded,
			Message = message,
			UpdatedAtUtc = DateTime.UtcNow,
			Endpoints = endpoints
		};
	}

	private static List<ClientEndpointBootstrapEndpointState> CloneEndpoints(
		IEnumerable<ClientEndpointBootstrapEndpointState> endpoints)
	{
		return endpoints.Select(x => new ClientEndpointBootstrapEndpointState
		{
			ClientEndpointCode = x.ClientEndpointCode,
			IsAuthenticated = x.IsAuthenticated,
			Message = x.Message,
			CorrelationId = x.CorrelationId,
			UpdatedAtUtc = x.UpdatedAtUtc
		}).ToList();
	}
}

public sealed class ClientEndpointBootstrapState
{
	public bool IsAuthenticated { get; init; }
	public string Message { get; init; } = "Bootstrap not started.";
	public DateTime UpdatedAtUtc { get; init; } = DateTime.UtcNow;
	public List<ClientEndpointBootstrapEndpointState> Endpoints { get; init; } = new();
}

public sealed class ClientEndpointBootstrapEndpointState
{
	public string ClientEndpointCode { get; set; } = string.Empty;
	public bool IsAuthenticated { get; set; }
	public string Message { get; set; } = string.Empty;
	public string? CorrelationId { get; set; }
	public DateTime UpdatedAtUtc { get; set; } = DateTime.UtcNow;
}
