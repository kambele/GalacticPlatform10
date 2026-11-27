using ApiLayerApp.Services;
using Microsoft.AspNetCore.Mvc;

namespace ApiLayerApp.Controllers
{
	[ApiController]
	[Route("api/aml/compliance")]
	public sealed class AmlComplianceController : ControllerBase
	{
		private readonly IAmlService _amlService;

		public AmlComplianceController(IAmlService amlService)
		{
			_amlService = amlService;
		}

		[HttpPost("regulatory-submissions/process-pending")]
		public async Task<IActionResult> ProcessPendingRegulatorySubmissions(CancellationToken cancellationToken)
		{
			var processed = await _amlService.SubmitPendingRegulatorySubmissionsAsync(cancellationToken);

			return Ok(new
			{
				status = "COMPLETED",
				message = "Pending AML regulatory submissions were processed.",
				processed
			});
		}
	}
}
