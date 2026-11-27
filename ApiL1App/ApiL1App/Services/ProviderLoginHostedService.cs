using Microsoft.Extensions.Hosting;

namespace ApiL1App.Services;

public class ProviderLoginHostedService : BackgroundService
{
	private readonly IServiceProvider _serviceProvider;
	private readonly ILogger<ProviderLoginHostedService> _logger;

	public ProviderLoginHostedService(
		IServiceProvider serviceProvider,
		ILogger<ProviderLoginHostedService> logger)
	{
		_serviceProvider = serviceProvider;
		_logger = logger;
	}

	protected override async Task ExecuteAsync(CancellationToken stoppingToken)
	{
		using var scope = _serviceProvider.CreateScope();

		var requestFactory = scope.ServiceProvider.GetRequiredService<IProviderLoginRequestFactory>();
		var authClient = scope.ServiceProvider.GetRequiredService<IApiLayerAppAuthenticationClient>();
		var sessionStore = scope.ServiceProvider.GetRequiredService<ProviderSessionStore>();

		try
		{
			var request = requestFactory.BuildStartupLoginRequest();
			var response = await authClient.LoginAsync(request, stoppingToken);

			if (!response.Authenticated)
			{
				_logger.LogError("Startup login failed: {Message}", response.Message);
				return;
			}

			sessionStore.Set(response);

			_logger.LogInformation(
				"Startup login succeeded. Provider: {ProviderName}, Endpoint: {ProviderEndpoint}",
				response.Provider?.Name,
				response.ProviderEndpoint?.Code);
		}
		catch (Exception ex)
		{
			_logger.LogError(ex, "Startup login failed with exception.");
		}
	}
}