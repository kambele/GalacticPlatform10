//using ApiLayerApp.ModelView;
//using ApiLayerApp.Services;
//using Microsoft.Extensions.Options;
//using System.Net;
//using System.Text.Json;

//namespace ApiLayerApp.Middleware
//{
//	public sealed class LayerTwoAuthenticationMiddleware
//	{
//		private readonly RequestDelegate _next;
//		private readonly LayerTwoAuthenticationOptions _options;
//		private readonly ILogger<LayerTwoAuthenticationMiddleware> _logger;

//		public LayerTwoAuthenticationMiddleware(
//			RequestDelegate next,
//			IOptions<LayerTwoAuthenticationOptions> options,
//			ILogger<LayerTwoAuthenticationMiddleware> logger)
//		{
//			_next = next;
//			_options = options.Value;
//			_logger = logger;
//		}

//		public async Task InvokeAsync(
//			HttpContext context,
//			IApiCallerConfigurationService configurationService,
//			IRequestBodyAccessor requestBodyAccessor,
//			INonceStore nonceStore)
//		{
//			if (IsExcluded(context.Request.Path))
//			{
//				await _next(context);
//				return;
//			}

//			var correlationId = GetOrCreateCorrelationId(context);
//			context.Response.Headers[_options.CorrelationIdHeader] = correlationId;

//			try
//			{
//				var request = context.Request;

//				var partyType = request.Headers[_options.PartyTypeHeader].ToString().Trim();
//				var partyCode = request.Headers[_options.PartyCodeHeader].ToString().Trim();
//				var clientCode = request.Headers[_options.ClientCodeHeader].ToString().Trim();
//				var authType = request.Headers[_options.AuthTypeHeader].ToString().Trim().ToUpperInvariant();

//				if (string.IsNullOrWhiteSpace(partyType) ||
//					string.IsNullOrWhiteSpace(partyCode) ||
//					string.IsNullOrWhiteSpace(clientCode))
//				{
//					await WriteUnauthorizedAsync(context, correlationId, "Missing party identification headers.");
//					return;
//				}

//				var config = await configurationService.GetConfigurationAsync(partyType, partyCode, clientCode, context.RequestAborted);

//				if (config is null || !config.IsActive)
//				{
//					await WriteUnauthorizedAsync(context, correlationId, "Unknown or inactive caller.");
//					return;
//				}

//				if (!string.Equals(authType, config.AuthenticationType, StringComparison.OrdinalIgnoreCase))
//				{
//					await WriteUnauthorizedAsync(context, correlationId, "Authentication type mismatch.");
//					return;
//				}

//				var body = await requestBodyAccessor.ReadBodyAsStringAsync(request, context.RequestAborted);

//				if (config.RequireTimestampValidation)
//				{
//					if (!TryValidateTimestamp(request, config, out var timestampError))
//					{
//						await WriteUnauthorizedAsync(context, correlationId, timestampError);
//						return;
//					}
//				}

//				//if (config.RequireNonceValidation)
//				//{
//				//	if (!await ValidateNonceAsync(request, config, nonceStore))
//				//	{
//				//		await WriteUnauthorizedAsync(context, correlationId, "Invalid or replayed nonce.");
//				//		return;
//				//	}
//				//}

//				var authValid = authType switch
//				{
//					"API_KEY" => ValidateApiKey(request, config),
//					"BEARER_TOKEN" => ValidateBearerToken(request, config),
//					"HMAC" => ValidateHmac(request, body, config),
//					_ => false
//				};

//				if (!authValid)
//				{
//					await WriteUnauthorizedAsync(context, correlationId, "Authentication failed.");
//					return;
//				}

//				var authContext = new AuthenticatedRequestContext
//				{
//					IsAuthenticated = true,
//					PartyType = config.PartyType,
//					PartyCode = config.PartyCode,
//					ClientCode = config.ClientCode,
//					AuthenticationType = config.AuthenticationType,
//					ApiClientId = config.ApiClientId,
//					ProviderId = config.ProviderId,
//					RecipientId = config.RecipientId,
//					RequireSignature = config.RequireSignature,
//					RequireNonceValidation = config.RequireNonceValidation,
//					RequireTimestampValidation = config.RequireTimestampValidation,
//					AllowedClockSkewSeconds = config.AllowedClockSkewSeconds,
//					CorrelationId = correlationId
//				};

//				context.Items[nameof(AuthenticatedRequestContext)] = authContext;

//				await _next(context);
//			}
//			catch (Exception ex)
//			{
//				_logger.LogError(ex, "Authentication middleware failed. CorrelationId: {CorrelationId}", correlationId);
//				await WriteErrorAsync(context, correlationId, "Authentication middleware error.");
//			}
//		}

//		private bool IsExcluded(PathString path)
//		{
//			return _options.ExcludedPaths.Contains(path.Value ?? string.Empty);
//		}

//		private string GetOrCreateCorrelationId(HttpContext context)
//		{
//			var incoming = context.Request.Headers[_options.CorrelationIdHeader].ToString().Trim();
//			return string.IsNullOrWhiteSpace(incoming) ? Guid.NewGuid().ToString("N") : incoming;
//		}

//		private bool ValidateApiKey(HttpRequest request, ApiCallerConfiguration config)
//		{
//			var apiKey = request.Headers[_options.ApiKeyHeader].ToString().Trim();
//			return !string.IsNullOrWhiteSpace(apiKey) &&
//				   !string.IsNullOrWhiteSpace(config.ApiKey) &&
//				   string.Equals(apiKey, config.ApiKey, StringComparison.Ordinal);
//		}

//		private bool ValidateBearerToken(HttpRequest request, ApiCallerConfiguration config)
//		{
//			var authHeader = request.Headers.Authorization.ToString().Trim();

//			if (string.IsNullOrWhiteSpace(authHeader) || !authHeader.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
//				return false;

//			var token = authHeader["Bearer ".Length..].Trim();

//			return !string.IsNullOrWhiteSpace(token) &&
//				   !string.IsNullOrWhiteSpace(config.BearerToken) &&
//				   string.Equals(token, config.BearerToken, StringComparison.Ordinal);
//		}

//		private bool ValidateHmac(HttpRequest request, string body, ApiCallerConfiguration config)
//		{
//			if (string.IsNullOrWhiteSpace(config.HmacSecret))
//				return false;

//			var timestamp = request.Headers[_options.TimestampHeader].ToString().Trim();
//			var nonce = request.Headers[_options.NonceHeader].ToString().Trim();
//			var providedSignature = request.Headers[_options.SignatureHeader].ToString().Trim();

//			if (string.IsNullOrWhiteSpace(timestamp) ||
//				string.IsNullOrWhiteSpace(nonce) ||
//				string.IsNullOrWhiteSpace(providedSignature))
//				return false;

//			var bodyHash = HmacSignatureHelper.ComputeBodySha256Base64(body);
//			var payload = SignaturePayloadBuilder.Build(
//				config.PartyType,
//				config.PartyCode,
//				config.ClientCode,
//				timestamp,
//				nonce,
//				request.Method,
//				request.Path.Value ?? string.Empty,
//				bodyHash);

//			var expectedSignature = HmacSignatureHelper.ComputeSha256Base64(config.HmacSecret, payload);

//			return HmacSignatureHelper.FixedTimeEquals(expectedSignature, providedSignature);
//		}

//		private bool TryValidateTimestamp(HttpRequest request, ApiCallerConfiguration config, out string error)
//		{
//			error = string.Empty;

//			var timestampText = request.Headers[_options.TimestampHeader].ToString().Trim();

//			if (string.IsNullOrWhiteSpace(timestampText) || !long.TryParse(timestampText, out var unixSeconds))
//			{
//				error = "Missing or invalid timestamp.";
//				return false;
//			}

//			var requestTime = DateTimeOffset.FromUnixTimeSeconds(unixSeconds);
//			var now = DateTimeOffset.UtcNow;
//			var delta = Math.Abs((now - requestTime).TotalSeconds);

//			if (delta > config.AllowedClockSkewSeconds)
//			{
//				error = "Timestamp outside allowed clock skew.";
//				return false;
//			}

//			return true;
//		}

//		private async Task<bool> ValidateNonceAsync(HttpRequest request, ApiCallerConfiguration config, INonceStore nonceStore)
//		{
//			var nonce = request.Headers[_options.NonceHeader].ToString().Trim();

//			if (string.IsNullOrWhiteSpace(nonce))
//				return false;

//			var exists = await nonceStore.ExistsAsync(
//				config.PartyType,
//				config.PartyCode,
//				config.ClientCode,
//				nonce,
//				request.HttpContext.RequestAborted);

//			if (exists)
//				return false;

//			var expiresAt = DateTime.UtcNow.AddSeconds(config.AllowedClockSkewSeconds * 2);

//			await nonceStore.StoreAsync(
//				config.PartyType,
//				config.PartyCode,
//				config.ClientCode,
//				nonce,
//				expiresAt,
//				request.HttpContext.RequestAborted);

//			return true;
//		}

//		private static async Task WriteUnauthorizedAsync(HttpContext context, string correlationId, string message)
//		{
//			context.Response.StatusCode = (int)HttpStatusCode.Unauthorized;
//			context.Response.ContentType = "application/json";

//			var payload = new
//			{
//				authenticated = false,
//				message,
//				correlationId
//			};

//			await context.Response.WriteAsync(JsonSerializer.Serialize(payload));
//		}

//		private static async Task WriteErrorAsync(HttpContext context, string correlationId, string message)
//		{
//			context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
//			context.Response.ContentType = "application/json";

//			var payload = new
//			{
//				authenticated = false,
//				message,
//				correlationId
//			};

//			await context.Response.WriteAsync(JsonSerializer.Serialize(payload));
//		}
//	}

//	public static class LayerTwoAuthenticationMiddlewareExtensions
//	{
//		public static IServiceCollection AddLayerTwoAuthentication(
//			this IServiceCollection services,
//			Action<LayerTwoAuthenticationOptions>? configure = null)
//		{
//			if (configure is not null)
//				services.Configure(configure);
//			else
//				services.Configure<LayerTwoAuthenticationOptions>(_ => { });

//			services.AddSingleton<INonceStore, InMemoryNonceStore>();
//			services.AddScoped<IRequestBodyAccessor, RequestBodyAccessor>();

//			return services;
//		}

//		public static IApplicationBuilder UseLayerTwoAuthentication(this IApplicationBuilder app)
//		{
//			return app.UseMiddleware<LayerTwoAuthenticationMiddleware>();
//		}
//	}

//	public sealed class DemoApiCallerConfigurationService : IApiCallerConfigurationService
//	{
//		public Task<ApiCallerConfiguration?> GetConfigurationAsync(
//			string partyType,
//			string partyCode,
//			string clientCode,
//			CancellationToken cancellationToken = default)
//		{
//			if (partyType.Equals("PROVIDER", StringComparison.OrdinalIgnoreCase) &&
//				partyCode == "BANK_X" &&
//				clientCode == "L1_BANK_X")
//			{
//				return Task.FromResult<ApiCallerConfiguration?>(new ApiCallerConfiguration
//				{
//					ApiClientId = 1,
//					PartyType = "PROVIDER",
//					PartyCode = "BANK_X",
//					ClientCode = "L1_BANK_X",
//					ProviderId = 10,
//					IsActive = true,
//					AuthenticationType = "HMAC",
//					HmacSecret = "super-secret-hmac-key",
//					RequireSignature = true,
//					RequireNonceValidation = true,
//					RequireTimestampValidation = true,
//					AllowedClockSkewSeconds = 120
//				});
//			}

//			if (partyType.Equals("CLIENT", StringComparison.OrdinalIgnoreCase) &&
//				partyCode == "CLIENT_A" &&
//				clientCode == "L3_CLIENT_A")
//			{
//				return Task.FromResult<ApiCallerConfiguration?>(new ApiCallerConfiguration
//				{
//					ApiClientId = 2,
//					PartyType = "CLIENT",
//					PartyCode = "CLIENT_A",
//					ClientCode = "L3_CLIENT_A",
//					RecipientId = 20,
//					IsActive = true,
//					AuthenticationType = "API_KEY",
//					ApiKey = "client-a-api-key",
//					RequireSignature = false,
//					RequireNonceValidation = false,
//					RequireTimestampValidation = false
//				});
//			}

//			return Task.FromResult<ApiCallerConfiguration?>(null);
//		}
//	}
//}
