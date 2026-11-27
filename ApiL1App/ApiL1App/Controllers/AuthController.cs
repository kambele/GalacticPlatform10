using ApiL1App.Services;
using Microsoft.AspNetCore.Mvc;

namespace ApiL1App.Controllers;

[ApiController]
[Route("api/l1/auth")]
public class AuthController : ControllerBase
{
	private readonly IBootstrapAuthService _bootstrapAuthService;

	public AuthController(IBootstrapAuthService bootstrapAuthService)
	{
		_bootstrapAuthService = bootstrapAuthService;
	}

	[HttpPost("bootstrap")]
	public async Task<IActionResult> Bootstrap(CancellationToken cancellationToken)
	{
		try
		{
			var context = await _bootstrapAuthService.AuthenticateAsync(cancellationToken);

			return Ok(new
			{
				authenticated = true,
				authenticationType = context.AuthenticationType,
				correlationId = context.CorrelationId,
				provider = new
				{
					id = context.ProviderId,
					code = context.ProviderCode,
					name = context.ProviderName,
					shortName = context.ProviderShortName,
					status = context.ProviderStatus
				},
				providerEndpoint = new
				{
					id = context.ProviderEndpointId,
					code = context.ProviderEndpointCode,
					name = context.ProviderEndpointName,
					authenticationType = context.AuthenticationType,
					baseUrl = context.ProviderEndpointBaseUrl,
					path = context.ProviderEndpointPath,
					httpMethod = context.ProviderEndpointHttpMethod,
					contentType = context.ProviderEndpointContentType,
					payloadFormatId = context.PayloadFormatId,
					processingMode = context.ProcessingMode
				},
				paymentChannels = context.PaymentChannels,
				clientAccounts = context.ClientAccounts,
				endpointPayloadObject = context.EndpointPayloadObject,
				authenticatedAtUtc = context.AuthenticatedAtUtc
			});
		}
		catch (UnauthorizedAccessException ex)
		{
			return Unauthorized(new
			{
				authenticated = false,
				message = ex.Message,
				correlationId = HttpContext.TraceIdentifier
			});
		}
	}
}