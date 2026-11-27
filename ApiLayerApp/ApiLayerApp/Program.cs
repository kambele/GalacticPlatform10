using System.Data;
using ApiLayerApp.Middleware;
using ApiLayerApp.Models.Config;
using ApiLayerApp.Repository;
using ApiLayerApp.Services;
using ApiLayerApp.Services.Auth;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.Data.SqlClient;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

// Controllers
builder.Services.AddControllers();

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
	options.SwaggerDoc("v1", new OpenApiInfo
	{
		Title = "ApiLayerApp API",
		Version = "v1",
		Description = "Layer 2 Integration API"
	});
});

// Reverse proxy support
builder.Services.Configure<ForwardedHeadersOptions>(options =>
{
	options.ForwardedHeaders =
		ForwardedHeaders.XForwardedFor |
		ForwardedHeaders.XForwardedProto |
		ForwardedHeaders.XForwardedHost;

	options.KnownNetworks.Clear();
	options.KnownProxies.Clear();
});

// Appsettings config sync options
builder.Services.Configure<AppSettingsConfigSyncOptions>(
	builder.Configuration.GetSection(AppSettingsConfigSyncOptions.SectionName));
builder.Services.Configure<AmlRegulatoryOptions>(
	builder.Configuration.GetSection(AmlRegulatoryOptions.SectionName));
builder.Services.Configure<UssdOptions>(
	builder.Configuration.GetSection(UssdOptions.SectionName));

// Database
builder.Services.AddScoped<IDbConnection>(_ =>
{
	var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

	if (string.IsNullOrWhiteSpace(connectionString))
		throw new InvalidOperationException("Connection string 'DefaultConnection' is missing.");

	return new SqlConnection(connectionString);
});

// CORS
builder.Services.AddCors(options =>
{
	options.AddPolicy("AllowAll", policy =>
	{
		policy
			.AllowAnyOrigin()
			.AllowAnyHeader()
			.AllowAnyMethod();
	});
});

// Http clients
builder.Services.AddHttpClient("delivery");
builder.Services.AddHttpClient("goaml");

// In-memory cache
builder.Services.AddMemoryCache();

// Repositories
builder.Services.AddScoped<IAuthenticationRepository, AuthenticationRepository>();

// Authentication strategies
builder.Services.AddScoped<IAuthenticationStrategy, NoneAuthStrategy>();
builder.Services.AddScoped<IAuthenticationStrategy, ApiKeyStrategy>();
builder.Services.AddScoped<IAuthenticationStrategy, BasicAuthStrategy>();
builder.Services.AddScoped<IAuthenticationStrategy, BearerTokenStrategy>();
builder.Services.AddScoped<IAuthenticationStrategy, OAuth2Strategy>();
builder.Services.AddScoped<IAuthenticationStrategy, JwtStrategy>();
builder.Services.AddScoped<IAuthenticationStrategy, HmacStrategy>();
builder.Services.AddScoped<IAuthenticationStrategy, MtlsStrategy>();
builder.Services.AddScoped<IAuthenticationStrategy, MtlsSignatureStrategy>();

// Auth engine
builder.Services.AddScoped<AuthenticationStrategyFactory>();
builder.Services.AddScoped<ISecureChannelValidationService, SecureChannelValidationService>();
builder.Services.AddScoped<IAuthenticationService, AuthenticationService>();

// Login bootstrap
builder.Services.AddScoped<IProviderLoginContextService, ProviderLoginContextService>();
builder.Services.AddScoped<IClientLoginContextService, ClientLoginContextService>();

// Provider operation processing
builder.Services.AddScoped<IProviderOperationService, ProviderOperationService>();

// Core ingest services
builder.Services.AddScoped<IPayloadService, PayloadService>();
builder.Services.AddScoped<IRoutingService, RoutingService>();
builder.Services.AddScoped<IDeliveryService, DeliveryService>();
builder.Services.AddScoped<ICommissionService, CommissionService>();
builder.Services.AddScoped<INotificationService, NotificationService>();
builder.Services.AddScoped<IAmlService, AmlService>();
builder.Services.AddScoped<IUssdEngineService, UssdEngineService>();

// Payload rendering/parsing services
builder.Services.AddScoped<IPayloadDataContextService, PayloadDataContextService>();
builder.Services.AddScoped<IPayloadValueResolver, PayloadValueResolverService>();
builder.Services.AddScoped<IPayloadRendererService, PayloadRendererService>();

// CENTRAL / LOCAL payment ingest support
builder.Services.AddScoped<IInboundPayloadValueResolver, InboundPayloadValueResolver>();
builder.Services.AddScoped<ICentralPaymentPayloadTransformer, CentralPaymentPayloadTransformer>();
builder.Services.AddScoped<IPaymentEventValidator, PaymentEventValidator>();
builder.Services.AddScoped<IPaymentDtoMapper, PaymentDtoMapper>();

// Startup DB sync
builder.Services.AddHostedService<AppSettingsConfigSyncHostedService>();

var app = builder.Build();

// Forwarded headers
app.UseForwardedHeaders();

// Swagger
app.UseSwagger();
app.UseSwaggerUI(options =>
{
	options.SwaggerEndpoint("/swagger/v1/swagger.json", "ApiLayerApp API v1");
	options.RoutePrefix = "swagger";
});

// Health
app.MapGet("/health", () => Results.Ok(new
{
	status = "OK",
	utc = DateTime.UtcNow
}));

app.UseHttpsRedirection();

app.UseCors("AllowAll");

// Header-based middleware auth only for routes that still need it
app.UseMiddleware<ApiAuthenticationMiddleware>();

app.UseAuthorization();

app.MapControllers();

app.Run();
