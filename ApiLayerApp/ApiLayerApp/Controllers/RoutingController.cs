using ApiLayerApp.Services;
using Microsoft.AspNetCore.Mvc;

namespace ApiLayerApp.Controllers
{
	[ApiController]
	[Route("api/v1/routing")]
	public class RoutingController : ControllerBase
	{
		private readonly IRoutingService _routingService;

		public RoutingController(IRoutingService routingService)
		{
			_routingService = routingService;
		}

		[HttpPost("route/{paymentEventId:long}")]
		public async Task<IActionResult> RouteEvent(long paymentEventId, CancellationToken cancellationToken)
		{
			var result = await _routingService.RouteEventAsync(
				paymentEventId: paymentEventId,
				accountIdentifier: null,
				paymentChannelId: null,
				currencyId: null,
				cancellationToken: cancellationToken);

			return Ok(result);
		}
	}
}