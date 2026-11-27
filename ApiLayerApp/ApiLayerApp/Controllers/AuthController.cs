using ApiLayerApp.ModelView;
using ApiLayerApp.Services;
using ApiLayerApp.Services.Logging;
using Microsoft.AspNetCore.Mvc;

namespace ApiLayerApp.Controllers
{
	[ApiController]
	[Route("api/v1/auth")]
	public class AuthController : ControllerBase
	{
		private readonly IAuthenticationService _authenticationService;
		private readonly IProviderLoginContextService _providerLoginContextService;
		private readonly IClientLoginContextService _clientLoginContextService;
		private readonly ILogger<AuthController> _logger;

		public AuthController(
			IAuthenticationService authenticationService,
			IProviderLoginContextService providerLoginContextService,
			IClientLoginContextService clientLoginContextService,
			ILogger<AuthController> logger)
		{
			_authenticationService = authenticationService;
			_providerLoginContextService = providerLoginContextService;
			_clientLoginContextService = clientLoginContextService;
			_logger = logger;
		}

		[HttpPost("provider/login")]
		public async Task<IActionResult> ProviderLogin(
			[FromBody] ProviderLoginRequest request,
			CancellationToken cancellationToken)
		{
			_logger.LogInformation(
				"ApiLayerApp provider login request. CorrelationId: {CorrelationId}, ProviderEndpoint: {ProviderEndpoint}, AuthenticationType: {AuthenticationType}, ParameterCount: {ParameterCount}, Parameters: {@Parameters}",
				HttpContext.TraceIdentifier,
				request?.ProviderEndpoint,
				request?.AuthenticationType,
				request?.Parameters?.Count ?? 0,
				request?.Parameters == null
					? new Dictionary<string, string>()
					: LogSanitizer.SanitizeHeaders(request.Parameters));

			if (request == null)
			{
				return BadRequest(new ProviderLoginResponse
				{
					Authenticated = false,
					Message = "Request body is required.",
					CorrelationId = HttpContext.TraceIdentifier
				});
			}

			if (string.IsNullOrWhiteSpace(request.ProviderEndpoint))
			{
				return BadRequest(new ProviderLoginResponse
				{
					Authenticated = false,
					Message = "providerEndpoint is required.",
					CorrelationId = HttpContext.TraceIdentifier
				});
			}

			if (string.IsNullOrWhiteSpace(request.AuthenticationType))
			{
				return BadRequest(new ProviderLoginResponse
				{
					Authenticated = false,
					Message = "authenticationType is required.",
					CorrelationId = HttpContext.TraceIdentifier
				});
			}

			var authRequest = new AuthenticationRequest
			{
				ProviderEndpointCode = request.ProviderEndpoint.Trim(),
				AuthType = request.AuthenticationType.Trim().ToUpperInvariant(),
				Parameters = request.Parameters ?? new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
			};

			var authResult = await _authenticationService.AuthenticateAsync(
				authRequest,
				HttpContext,
				cancellationToken);

			if (!authResult.IsAuthenticated)
			{
				_logger.LogWarning(
					"ApiLayerApp provider login rejected. CorrelationId: {CorrelationId}, ProviderEndpoint: {ProviderEndpoint}, AuthenticationType: {AuthenticationType}, Message: {Message}",
					HttpContext.TraceIdentifier,
					request.ProviderEndpoint,
					request.AuthenticationType,
					authResult.Message);

				return Unauthorized(new ProviderLoginResponse
				{
					Authenticated = false,
					Message = authResult.Message,
					AuthenticationType = authResult.AuthenticationType,
					CorrelationId = HttpContext.TraceIdentifier
				});
			}

			var response = await _providerLoginContextService.BuildAsync(
				authResult.ProviderEndpointId!.Value,
				authResult.ProviderId!.Value,
				authResult.AuthenticationType ?? request.AuthenticationType,
				HttpContext.TraceIdentifier,
				cancellationToken);

			response.Message = authResult.Message;

			_logger.LogInformation(
				"ApiLayerApp provider login response. CorrelationId: {CorrelationId}, Authenticated: {Authenticated}, ProviderCode: {ProviderCode}, ProviderEndpointCode: {ProviderEndpointCode}, SecureChannelCode: {SecureChannelCode}, PaymentChannelCount: {PaymentChannelCount}, ClientAccountCount: {ClientAccountCount}",
				HttpContext.TraceIdentifier,
				response.Authenticated,
				response.Provider?.Code,
				response.ProviderEndpoint?.Code,
				response.SecureChannel?.Code,
				response.PaymentChannels?.Count ?? 0,
				response.ClientAccounts?.Count ?? 0);

			return Ok(response);
		}

		[HttpPost("client/login")]
		public async Task<IActionResult> ClientLogin(
			[FromBody] ClientLoginRequest request,
			CancellationToken cancellationToken)
		{
			_logger.LogInformation(
				"ApiLayerApp client login request. CorrelationId: {CorrelationId}, ClientEndpoint: {ClientEndpoint}, AuthenticationType: {AuthenticationType}, ParameterCount: {ParameterCount}, Parameters: {@Parameters}",
				HttpContext.TraceIdentifier,
				request?.ClientEndpoint,
				request?.AuthenticationType,
				request?.Parameters?.Count ?? 0,
				request?.Parameters == null
					? new Dictionary<string, string>()
					: LogSanitizer.SanitizeHeaders(request.Parameters));

			if (request == null)
			{
				return BadRequest(new ClientLoginResponse
				{
					Authenticated = false,
					Message = "Request body is required.",
					CorrelationId = HttpContext.TraceIdentifier
				});
			}

			if (string.IsNullOrWhiteSpace(request.ClientEndpoint))
			{
				return BadRequest(new ClientLoginResponse
				{
					Authenticated = false,
					Message = "clientEndpoint is required.",
					CorrelationId = HttpContext.TraceIdentifier
				});
			}

			if (string.IsNullOrWhiteSpace(request.AuthenticationType))
			{
				return BadRequest(new ClientLoginResponse
				{
					Authenticated = false,
					Message = "authenticationType is required.",
					CorrelationId = HttpContext.TraceIdentifier
				});
			}

			var authRequest = new AuthenticationRequest
			{
				ProviderEndpointCode = request.ClientEndpoint.Trim(),
				AuthType = request.AuthenticationType.Trim().ToUpperInvariant(),
				Parameters = request.Parameters ?? new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
			};

			var authResult = await _authenticationService.AuthenticateClientAsync(
				authRequest,
				HttpContext,
				cancellationToken);

			if (!authResult.IsAuthenticated)
			{
				_logger.LogWarning(
					"ApiLayerApp client login rejected. CorrelationId: {CorrelationId}, ClientEndpoint: {ClientEndpoint}, AuthenticationType: {AuthenticationType}, Message: {Message}",
					HttpContext.TraceIdentifier,
					request.ClientEndpoint,
					request.AuthenticationType,
					authResult.Message);

				return Unauthorized(new ClientLoginResponse
				{
					Authenticated = false,
					Message = authResult.Message,
					AuthenticationType = authResult.AuthenticationType,
					CorrelationId = HttpContext.TraceIdentifier
				});
			}

			var response = await _clientLoginContextService.BuildAsync(
				authResult.ProviderEndpointId!.Value,
				authResult.ProviderId!.Value,
				authResult.AuthenticationType ?? request.AuthenticationType,
				HttpContext.TraceIdentifier,
				cancellationToken);

			response.Message = authResult.Message;

			_logger.LogInformation(
				"ApiLayerApp client login response. CorrelationId: {CorrelationId}, Authenticated: {Authenticated}, ClientCode: {ClientCode}, ClientEndpointCode: {ClientEndpointCode}",
				HttpContext.TraceIdentifier,
				response.Authenticated,
				response.Client?.Code,
				response.ClientEndpointProfile?.Code);

			return Ok(response);
		}
	}
}
