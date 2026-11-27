using ApiL3App.Models.Config;
using ApiL3App.Services;
using ApiL3App.Services.Authentication;
using ApiL3App.Services.Configuration;
using ApiL3App.Services.Relay;

var builder = WebApplication.CreateBuilder(args);

builder.Services.Configure<ApiL3Options>(
	builder.Configuration.GetSection(ApiL3Options.SectionName));

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSingleton<ClientEndpointBootstrapStateStore>();
builder.Services.AddSingleton<IClientConfigurationCache, InMemoryClientConfigurationCache>();

builder.Services.AddHttpClient<IApiLayerAppAuthenticationClient, ApiLayerAppAuthenticationClient>();

builder.Services.AddScoped<IRelayService, RelayService>();

builder.Services.AddSingleton<IOutboundAuthenticationHandler, NoneOutboundAuthenticationHandler>();
builder.Services.AddSingleton<IOutboundAuthenticationHandler, ApiKeyOutboundAuthenticationHandler>();
builder.Services.AddSingleton<IOutboundAuthenticationHandler, BasicAuthOutboundAuthenticationHandler>();
builder.Services.AddSingleton<IOutboundAuthenticationHandler, BearerTokenOutboundAuthenticationHandler>();
builder.Services.AddSingleton<IOutboundAuthenticationHandler, OAuth2OutboundAuthenticationHandler>();
builder.Services.AddSingleton<IOutboundAuthenticationHandler, JwtOutboundAuthenticationHandler>();
builder.Services.AddSingleton<IOutboundAuthenticationHandler, HmacOutboundAuthenticationHandler>();
builder.Services.AddSingleton<IOutboundAuthenticationHandler, MtlsOutboundAuthenticationHandler>();
builder.Services.AddSingleton<IOutboundAuthenticationHandler, MtlsSignatureOutboundAuthenticationHandler>();
builder.Services.AddSingleton<OutboundAuthenticationHandlerFactory>();

builder.Services.AddHostedService<ClientEndpointBootstrapHostedService>();

var app = builder.Build();

app.MapGet("/health", (ClientEndpointBootstrapStateStore stateStore, IClientConfigurationCache cache) =>
{
	var snapshot = cache.GetSnapshot();
	var state = stateStore.GetSnapshot();

	return Results.Ok(new
	{
		status = state.IsAuthenticated && snapshot != null ? "OK" : "STARTING",
		authenticated = state.IsAuthenticated,
		message = state.Message,
		bootstrapEndpoints = state.Endpoints.Select(x => new
		{
			clientEndpointCode = x.ClientEndpointCode,
			isAuthenticated = x.IsAuthenticated,
			message = x.Message,
			correlationId = x.CorrelationId,
			updatedAtUtc = x.UpdatedAtUtc
		}),
		loadedClients = snapshot?.Clients.Count ?? 0,
		loadedEndpoints = snapshot?.Endpoints.Count ?? 0,
		loadedEndpointCodes = snapshot?.Endpoints.Keys.OrderBy(x => x).ToList() ?? new List<string>(),
		loadedAtUtc = snapshot?.LoadedAtUtc,
		utc = DateTime.UtcNow
	});
});

app.UseHttpsRedirection();
app.MapControllers();
app.Run();
