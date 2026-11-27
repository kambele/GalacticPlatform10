using ApiL1App.Models.Config;
using ApiL1App.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.Configure<Layer1Options>(
	builder.Configuration.GetSection("Layer1"));

builder.Services.AddSingleton<ProviderSessionStore>();
builder.Services.AddSingleton<ISecureChannelRequestEnricher, SecureChannelRequestEnricher>();

builder.Services.AddScoped<IProviderLoginRequestFactory, ProviderLoginRequestFactory>();
builder.Services.AddScoped<IIngestAuthenticationEnvelopeFactory, IngestAuthenticationEnvelopeFactory>();
builder.Services.AddScoped<IPaymentPayloadProcessingService, PaymentPayloadProcessingService>();
builder.Services.AddScoped<IBootstrapAuthService, BootstrapAuthService>();

builder.Services.AddHostedService<ProviderLoginHostedService>();

builder.Services.AddHttpClient<IApiLayerAppAuthenticationClient, ApiLayerAppAuthenticationClient>();

builder.Services.AddHttpClient<IApiLayerAppPaymentProcessingClient, ApiLayerAppPaymentProcessingClient>()
	.ConfigurePrimaryHttpMessageHandler(sp =>
		sp.GetRequiredService<ISecureChannelRequestEnricher>().BuildHandler());

builder.Services.AddControllers();

var app = builder.Build();

app.UseHttpsRedirection();
app.MapControllers();

app.Run();
