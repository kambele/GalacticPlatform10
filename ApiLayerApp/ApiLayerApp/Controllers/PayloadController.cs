using ApiLayerApp.ModelView;
using ApiLayerApp.Services;
using Microsoft.AspNetCore.Mvc;

namespace ApiLayerApp.Controllers
{
	//[ApiController]
	//[Route("api/v1/payload/ingest/payment")]
	//[ApiExplorerSettings(IgnoreApi = true)]
	//public class PayloadController : ControllerBase
	//{
	//	private readonly IProviderOperationService _providerOperationService;

	//	public PayloadController(IProviderOperationService providerOperationService)
	//	{
	//		_providerOperationService = providerOperationService;
	//	}

	//	[HttpPost]
	//	public async Task<IActionResult> IngestPayment(
	//		[FromBody] ProviderOperationRequest request,
	//		CancellationToken cancellationToken)
	//	{
	//		var result = await _providerOperationService.ProcessAsync(
	//			request,
	//			HttpContext,
	//			null,
	//			cancellationToken);

	//		if (string.Equals(result.Status, "REJECTED", StringComparison.OrdinalIgnoreCase))
	//			return Unauthorized(result);

	//		return Ok(result);
	//	}

	//	[HttpPost("local")]
	//	public async Task<IActionResult> IngestPaymentLocal(
	//		[FromBody] ProviderOperationRequest request,
	//		CancellationToken cancellationToken)
	//	{
	//		var result = await _providerOperationService.ProcessAsync(
	//			request,
	//			HttpContext,
	//			ProcessingModes.Local,
	//			cancellationToken);

	//		if (string.Equals(result.Status, "REJECTED", StringComparison.OrdinalIgnoreCase))
	//			return Unauthorized(result);

	//		return Ok(result);
	//	}

	//	[HttpPost("central")]
	//	public async Task<IActionResult> IngestPaymentCentral(
	//		[FromBody] ProviderOperationRequest request,
	//		CancellationToken cancellationToken)
	//	{
	//		var result = await _providerOperationService.ProcessAsync(
	//			request,
	//			HttpContext,
	//			ProcessingModes.Central,
	//			cancellationToken);

	//		if (string.Equals(result.Status, "REJECTED", StringComparison.OrdinalIgnoreCase))
	//			return Unauthorized(result);

	//		return Ok(result);
	//	}
	//}


}