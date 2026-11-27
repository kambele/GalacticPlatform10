using System.Text.Json;
using System.Text.Json.Nodes;
using ApiL1App.Services;
using Microsoft.AspNetCore.Mvc;

namespace ApiL1App.Controllers;

[ApiController]
[Route("v1/payment")]
public class PaymentLoadController : ControllerBase
{
	private readonly ProviderSessionStore _sessionStore;
	private readonly IPaymentPayloadProcessingService _processingService;
	private readonly IApiLayerAppPaymentProcessingClient _client;

	public PaymentLoadController(
		ProviderSessionStore sessionStore,
		IPaymentPayloadProcessingService processingService,
		IApiLayerAppPaymentProcessingClient client)
	{
		_sessionStore = sessionStore;
		_processingService = processingService;
		_client = client;
	}

	[HttpPost("load")]
	public async Task<IActionResult> Load(
		[FromBody] JsonObject payload,
		[FromQuery] string? mode,
		CancellationToken cancellationToken = default)
	{
		if (!_sessionStore.IsAuthenticated)
		{
			return Unauthorized(new
			{
				authenticated = false,
				message = "Startup login context is not available."
			});
		}

		var session = _sessionStore.Get();

		var resolvedMode = !string.IsNullOrWhiteSpace(mode)
			? mode
			: session?.ProviderEndpoint?.ProcessingMode ?? "LOCAL";

		var accountIdentifier = _processingService.TryExtractAccountIdentifier(payload);

		if (string.IsNullOrWhiteSpace(accountIdentifier))
		{
			return BadRequest(new
			{
				status = "REJECTED",
				message = "Could not resolve accountIdentifier from payload."
			});
		}

		if (!_sessionStore.TryGetClientAccount(accountIdentifier, out var clientAccount))
		{
			return StatusCode(StatusCodes.Status403Forbidden, new
			{
				status = "REJECTED",
				message = "accountIdentifier is not part of authenticated client accounts.",
				accountIdentifier
			});
		}

		if (string.Equals(resolvedMode, "CENTRAL", StringComparison.OrdinalIgnoreCase))
		{
			var central = _processingService.BuildCentral(payload);
			var result = await _client.SendCentralAsync(central, cancellationToken);

			return StatusCode(result.StatusCode, new
			{
				mode = "CENTRAL",
				status = result.Success ? "INGESTED" : "FAILED",
				accountIdentifier,
				clientAccountId = clientAccount!.ClientAccountId,
				payloadFormatId = central.PayloadFormatId,
				processingMode = central.ProcessingMode,
				response = NormalizeResponse(result.ParsedResponse, result.ResponseBody)
			});
		}

		var local = _processingService.BuildLocal(payload);
		var localResult = await _client.SendLocalAsync(local, cancellationToken);

		return StatusCode(localResult.StatusCode, new
		{
			mode = "LOCAL",
			status = localResult.Success ? "INGESTED" : "FAILED",
			accountIdentifier = local.AccountIdentifier,
			clientAccountId = clientAccount!.ClientAccountId,
			response = NormalizeResponse(localResult.ParsedResponse, localResult.ResponseBody)
		});
	}

	private static object NormalizeResponse(object? parsedResponse, string responseBody)
	{
		if (parsedResponse != null)
		{
			return parsedResponse;
		}

		if (string.IsNullOrWhiteSpace(responseBody))
		{
			return new
			{
				status = "UNKNOWN",
				message = "Empty response received from ApiLayerApp."
			};
		}

		try
		{
			var deserialized = JsonSerializer.Deserialize<object>(
				responseBody,
				new JsonSerializerOptions
				{
					PropertyNameCaseInsensitive = true
				});

			return deserialized ?? responseBody;
		}
		catch
		{
			return responseBody;
		}
	}
}