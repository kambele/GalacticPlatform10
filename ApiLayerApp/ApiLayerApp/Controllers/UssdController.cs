using ApiLayerApp.Services;
using Microsoft.AspNetCore.Mvc;

namespace ApiLayerApp.Controllers;

[ApiController]
[Route("api/v1/ussd")]
[Route("ussd")]
public sealed class UssdController : ControllerBase
{
	private readonly IUssdEngineService _ussdEngineService;
	private readonly ILogger<UssdController> _logger;

	public UssdController(IUssdEngineService ussdEngineService, ILogger<UssdController> logger)
	{
		_ussdEngineService = ussdEngineService;
		_logger = logger;
	}

	[HttpGet]
	public async Task<IActionResult> Handle(
		[FromQuery(Name = "msisdn")] string? msisdn,
		[FromQuery(Name = "msg")] string? msg,
		[FromQuery(Name = "sessionid")] string? sessionId,
		[FromQuery(Name = "type")] string? type,
		CancellationToken cancellationToken)
	{
		var request = new UssdGatewayRequest
		{
			Msisdn = msisdn,
			Msg = msg,
			SessionId = sessionId,
			Type = type
		};

		var response = await _ussdEngineService.ProcessAsync(request, HttpContext, cancellationToken);

		_logger.LogInformation(
			"USSD gateway response generated. SessionId: {SessionId}, Type: {Type}, MessageLength: {MessageLength}",
			sessionId,
			response.Type,
			response.Message?.Length ?? 0);

		return Content(response.Xml, "application/xml");
	}
}
