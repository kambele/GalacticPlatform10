using ApiLayerApp.Services;
using Microsoft.AspNetCore.Mvc;

namespace ApiLayerApp.Controllers
{
	[ApiController]
	[Route("api/v1/delivery")]
	public class DeliveryController : ControllerBase
	{
		private readonly IDeliveryService _deliveryService;

		public DeliveryController(IDeliveryService deliveryService)
		{
			_deliveryService = deliveryService;
		}

		[HttpPost("send/{paymentEventId:long}")]
		public async Task<IActionResult> Send(long paymentEventId, CancellationToken cancellationToken)
		{
			var result = await _deliveryService.DeliverEventAsync(paymentEventId, cancellationToken);
			return Ok(result);
		}
	}
}