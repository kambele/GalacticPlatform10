using ApiLayerApp.ModelView;
using ApiLayerApp.Services;

namespace ApiLayerApp.Middleware
{
	public class ApiAuthenticationMiddleware
	{
		private readonly RequestDelegate _next;

		public ApiAuthenticationMiddleware(RequestDelegate next)
		{
			_next = next;
		}

		public async Task InvokeAsync(HttpContext context, IAuthenticationService authenticationService)
		{
			if (!RequiresAuthentication(context.Request.Path))
			{
				await _next(context);
				return;
			}

			var request = BuildAuthenticationRequest(context);

			if (string.IsNullOrWhiteSpace(request.ProviderEndpointCode))
			{
				context.Response.StatusCode = StatusCodes.Status401Unauthorized;
				context.Response.ContentType = "application/json";

				await context.Response.WriteAsJsonAsync(new
				{
					authenticated = false,
					message = "Missing provider endpoint header.",
					correlationId = context.TraceIdentifier
				});

				return;
			}

			if (string.IsNullOrWhiteSpace(request.AuthType))
			{
				context.Response.StatusCode = StatusCodes.Status401Unauthorized;
				context.Response.ContentType = "application/json";

				await context.Response.WriteAsJsonAsync(new
				{
					authenticated = false,
					message = "Missing authentication type header.",
					correlationId = context.TraceIdentifier
				});

				return;
			}

			var result = await authenticationService.AuthenticateAsync(
				request,
				context,
				context.RequestAborted);

			if (!result.IsAuthenticated)
			{
				context.Response.StatusCode = StatusCodes.Status401Unauthorized;
				context.Response.ContentType = "application/json";

				await context.Response.WriteAsJsonAsync(new
				{
					authenticated = false,
					message = result.Message,
					correlationId = context.TraceIdentifier
				});

				return;
			}

			context.Items["AuthenticatedProviderEndpointCode"] = result.ProviderEndpointCode;
			context.Items["AuthenticatedProviderEndpointId"] = result.ProviderEndpointId;
			context.Items["AuthenticatedProviderId"] = result.ProviderId;
			context.Items["AuthenticatedProviderCode"] = result.ProviderCode;
			context.Items["AuthenticatedAuthType"] = result.AuthenticationType;

			await _next(context);
		}

		private static bool RequiresAuthentication(PathString path)
		{
			// Provider operation ingest authenticates in ProviderOperationService using body envelope
			if (path.StartsWithSegments("/api/v1/payload/ingest", StringComparison.OrdinalIgnoreCase))
				return false;

			// Provider login authenticates in AuthController using body envelope
			if (path.StartsWithSegments("/api/v1/auth/provider/login", StringComparison.OrdinalIgnoreCase))
				return false;

			// Swagger and health must remain open
			if (path.StartsWithSegments("/swagger", StringComparison.OrdinalIgnoreCase))
				return false;

			if (path.StartsWithSegments("/health", StringComparison.OrdinalIgnoreCase))
				return false;

			// Apply header-based auth to remaining protected operational routes
			return path.StartsWithSegments("/api/v1/routing", StringComparison.OrdinalIgnoreCase)
				|| path.StartsWithSegments("/api/v1/delivery", StringComparison.OrdinalIgnoreCase);
		}

		private static AuthenticationRequest BuildAuthenticationRequest(HttpContext context)
		{
			var parameters = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

			foreach (var header in context.Request.Headers)
			{
				parameters[header.Key] = header.Value.ToString();
			}

			if (context.Request.Headers.TryGetValue("x-api-key", out var apiKey))
				parameters["API_KEY"] = apiKey.ToString();

			if (context.Request.Headers.TryGetValue("authorization", out var authHeader))
			{
				var authValue = authHeader.ToString();
				parameters["AUTHORIZATION"] = authValue;

				if (authValue.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
					parameters["TOKEN"] = authValue["Bearer ".Length..].Trim();

				if (authValue.StartsWith("Basic ", StringComparison.OrdinalIgnoreCase))
					parameters["BASIC_AUTH"] = authValue["Basic ".Length..].Trim();
			}

			if (context.Request.Headers.TryGetValue("x-signature", out var signature))
				parameters["SIGNATURE"] = signature.ToString();

			if (context.Request.Headers.TryGetValue("x-nonce", out var nonce))
				parameters["NONCE"] = nonce.ToString();

			if (context.Request.Headers.TryGetValue("x-timestamp", out var timestamp))
				parameters["TIMESTAMP"] = timestamp.ToString();

			return new AuthenticationRequest
			{
				ProviderEndpointCode = context.Request.Headers["x-client-code"].ToString(),
				AuthType = context.Request.Headers["x-auth-type"].ToString(),
				Parameters = parameters
			};
		}
	}
}