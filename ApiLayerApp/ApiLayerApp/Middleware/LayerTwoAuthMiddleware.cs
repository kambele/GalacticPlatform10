//using ApiLayerApp.ModelView;
//using ApiLayerApp.Services;

//namespace ApiLayerApp.Middleware
//{
//	public sealed class LayerTwoAuthMiddleware
//	{
//		private readonly RequestDelegate _next;

//		public LayerTwoAuthMiddleware(RequestDelegate next)
//		{
//			_next = next;
//		}

//		public async Task InvokeAsync(
//			HttpContext context,
//			ILayerTwoAuthenticationService authenticationService)
//		{
//			var request = context.Request;

//			var authRequest = new AuthenticationRequest
//			{
//				PartyCode = request.Headers["X-Party-Code"].ToString(),
//				ClientCode = request.Headers["X-Client-Code"].ToString(),
//				AuthenticationType = request.Headers["X-Auth-Type"].ToString(),
//				ApiKey = request.Headers["X-Api-Key"].ToString(),
//				BearerToken = request.Headers.Authorization.ToString().StartsWith("Bearer ")
//					? request.Headers.Authorization.ToString()["Bearer ".Length..].Trim()
//					: null,
//				JwtToken = request.Headers.Authorization.ToString().StartsWith("Bearer ")
//					? request.Headers.Authorization.ToString()["Bearer ".Length..].Trim()
//					: null,
//				Nonce = request.Headers["X-Nonce"].ToString(),
//				Signature = request.Headers["X-Signature"].ToString(),
//				HttpMethod = request.Method,
//				Path = request.Path.Value ?? "/",
//				ClientCertificateThumbprint = context.Connection.ClientCertificate?.Thumbprint
//			};

//			if (long.TryParse(request.Headers["X-Timestamp"], out var ts))
//				authRequest.Timestamp = ts;

//			request.EnableBuffering();
//			using var reader = new StreamReader(request.Body, leaveOpen: true);
//			authRequest.Body = await reader.ReadToEndAsync();
//			request.Body.Position = 0;

//			var result = await authenticationService.AuthenticateAsync(authRequest, context.RequestAborted);

//			if (!result.IsAuthenticated)
//			{
//				context.Response.StatusCode = 401;
//				context.Response.ContentType = "application/json";
//				await context.Response.WriteAsJsonAsync(new
//				{
//					authenticated = false,
//					message = result.Message
//				});
//				return;
//			}

//			context.Items["AuthContext"] = result;

//			await _next(context);
//		}
//	}
//}
