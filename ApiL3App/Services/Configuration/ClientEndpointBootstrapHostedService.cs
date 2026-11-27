using ApiL3App.Models.Auth;
using ApiL3App.Models.Config;
using ApiL3App.Models.Relay;
using ApiL3App.Services.Authentication;
using Microsoft.Extensions.Options;

namespace ApiL3App.Services.Configuration;

public sealed class ClientEndpointBootstrapHostedService : IHostedService
{
	private readonly IApiLayerAppAuthenticationClient _authenticationClient;
	private readonly IClientConfigurationCache _cache;
	private readonly ClientEndpointBootstrapStateStore _stateStore;
	private readonly ApiL3Options _options;
	private readonly ILogger<ClientEndpointBootstrapHostedService> _logger;

	public ClientEndpointBootstrapHostedService(
		IApiLayerAppAuthenticationClient authenticationClient,
		IClientConfigurationCache cache,
		ClientEndpointBootstrapStateStore stateStore,
		IOptions<ApiL3Options> options,
		ILogger<ClientEndpointBootstrapHostedService> logger)
	{
		_authenticationClient = authenticationClient;
		_cache = cache;
		_stateStore = stateStore;
		_options = options.Value;
		_logger = logger;
	}

	public async Task StartAsync(CancellationToken cancellationToken)
	{
		if (_options.Bootstrap == null || _options.Bootstrap.Count == 0)
		{
			throw new InvalidOperationException("ApiL3 bootstrap endpoint list is required.");
		}

		var validBootstraps = _options.Bootstrap
			.Where(x => !string.IsNullOrWhiteSpace(x.ClientEndpointCode))
			.ToList();

		if (validBootstraps.Count == 0)
		{
			throw new InvalidOperationException("ApiL3 bootstrap endpoint list is empty.");
		}

		_stateStore.SetInProgress(validBootstraps.Select(x => x.ClientEndpointCode));

		var mergedClients = new Dictionary<Guid, ClientDefinition>();
		var mergedEndpoints = new Dictionary<string, ClientEndpointRuntimeProfile>(StringComparer.OrdinalIgnoreCase);

		foreach (var bootstrap in validBootstraps)
		{
			var request = new ClientEndpointStartupAuthRequest
			{
				ClientEndpoint = bootstrap.ClientEndpointCode,
				AuthenticationType = bootstrap.AuthenticationType,
				Parameters = bootstrap.Parameters
			};

			_logger.LogInformation(
				"ApiL3 bootstrap starting. ClientEndpointCode: {ClientEndpointCode}, AuthenticationType: {AuthenticationType}",
				request.ClientEndpoint,
				request.AuthenticationType);

			var authResponse = await _authenticationClient.AuthenticateAsync(request, cancellationToken);
			if (!authResponse.Authenticated)
			{
				_stateStore.SetEndpointFailed(
					bootstrap.ClientEndpointCode,
					authResponse.Message,
					authResponse.CorrelationId);

				throw new InvalidOperationException(
					$"ApiL3 startup authentication failed for '{bootstrap.ClientEndpointCode}': {authResponse.Message}");
			}

			var partialSnapshot = BuildSnapshot(authResponse, bootstrap.ClientEndpointCode);

			foreach (var client in partialSnapshot.Clients)
			{
				mergedClients[client.Id] = client;
			}

			foreach (var endpoint in partialSnapshot.Endpoints)
			{
				mergedEndpoints[endpoint.Key] = endpoint.Value;
			}

			_stateStore.SetEndpointAuthenticated(
				bootstrap.ClientEndpointCode,
				authResponse.Message,
				authResponse.CorrelationId);

			_logger.LogInformation(
				"ApiL3 bootstrap succeeded. ClientEndpointCode: {ClientEndpointCode}, ReturnedEndpoints: {EndpointCount}, CorrelationId: {CorrelationId}",
				bootstrap.ClientEndpointCode,
				partialSnapshot.Endpoints.Count,
				authResponse.CorrelationId);
		}

		var primaryClientId = mergedClients.Count > 0
			? mergedClients.Keys.First()
			: Guid.Empty;

		var snapshot = new ClientConfigurationSnapshot
		{
			LoadedAtUtc = DateTime.UtcNow,
			ClientId = primaryClientId,
			BootstrapEndpointCode = string.Join(",", validBootstraps.Select(x => x.ClientEndpointCode)),
			Clients = mergedClients.Values.ToList(),
			Endpoints = mergedEndpoints
		};

		_cache.SetSnapshot(snapshot);

		_logger.LogInformation(
			"ApiL3 startup bootstrap completed. ConfiguredBootstrapCount: {BootstrapCount}, LoadedClients: {ClientCount}, LoadedEndpoints: {EndpointCount}",
			validBootstraps.Count,
			snapshot.Clients.Count,
			snapshot.Endpoints.Count);
	}

	public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;

	private ClientConfigurationSnapshot BuildSnapshot(
		ClientEndpointStartupAuthResponse authResponse,
		string bootstrapEndpointCode)
	{
		if (authResponse.Endpoints != null && authResponse.Endpoints.Count > 0)
		{
			var bootstrapEndpoint = authResponse.Endpoints.FirstOrDefault(x =>
				string.Equals(x.Code, bootstrapEndpointCode, StringComparison.OrdinalIgnoreCase));

			if (bootstrapEndpoint == null)
			{
				throw new InvalidOperationException(
					$"Bootstrap endpoint '{bootstrapEndpointCode}' was not returned by ApiLayerApp.");
			}

			return new ClientConfigurationSnapshot
			{
				LoadedAtUtc = DateTime.UtcNow,
				ClientId = authResponse.Client?.Id ?? bootstrapEndpoint.ClientId,
				BootstrapEndpointCode = bootstrapEndpointCode,
				Clients = authResponse.Clients ?? new List<ClientDefinition>(),
				Endpoints = authResponse.Endpoints.ToDictionary(
					x => x.Code,
					x => x,
					StringComparer.OrdinalIgnoreCase)
			};
		}

		if (authResponse.Client == null || authResponse.ClientEndpointProfile == null)
		{
			throw new InvalidOperationException("ApiLayerApp returned no client endpoint configuration.");
		}

		_logger.LogWarning(
			"ApiLayerApp returned legacy client/login response without endpoints list for bootstrap endpoint {ClientEndpointCode}. Building minimal in-memory configuration from clientEndpointProfile.",
			bootstrapEndpointCode);

		var client = new ClientDefinition
		{
			Id = authResponse.Client.Id,
			Reference = authResponse.Client.Code,
			ClientName = authResponse.Client.Name,
			RegisteredName = authResponse.Client.Name,
			ClientShortName = authResponse.Client.Code,
			Status = "ACTIVE"
		};

		var endpoint = new ClientEndpointRuntimeProfile
		{
			Id = authResponse.ClientEndpointProfile.Id,
			ClientId = authResponse.Client.Id,
			Code = authResponse.ClientEndpointProfile.Code,
			Name = authResponse.ClientEndpointProfile.Name,
			BaseUrl = authResponse.ClientEndpointProfile.BaseUrl,
			Path = authResponse.ClientEndpointProfile.Path,
			HttpMethod = string.IsNullOrWhiteSpace(authResponse.ClientEndpointProfile.HttpMethod)
				? "POST"
				: authResponse.ClientEndpointProfile.HttpMethod,
			ContentType = string.IsNullOrWhiteSpace(authResponse.ClientEndpointProfile.ContentType)
				? "application/json"
				: authResponse.ClientEndpointProfile.ContentType,
			IsEnabled = true,
			RequiresLayer3 = true,
			Authentication = new AuthenticationRuntimeProfile
			{
				Code = string.IsNullOrWhiteSpace(authResponse.AuthenticationType)
					? "NONE"
					: authResponse.AuthenticationType
			}
		};

		return new ClientConfigurationSnapshot
		{
			LoadedAtUtc = DateTime.UtcNow,
			ClientId = authResponse.Client.Id,
			BootstrapEndpointCode = bootstrapEndpointCode,
			Clients = new List<ClientDefinition> { client },
			Endpoints = new Dictionary<string, ClientEndpointRuntimeProfile>(
				StringComparer.OrdinalIgnoreCase)
			{
				[endpoint.Code] = endpoint
			}
		};
	}
}
