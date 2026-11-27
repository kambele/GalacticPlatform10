using ApiL3App.Services;
using ApiL3App.Services.Configuration;
using Microsoft.AspNetCore.Mvc;

namespace ApiL3App.Controllers;

[ApiController]
[Route("api/v1/bootstrap")]
public sealed class BootstrapController : ControllerBase
{
	private readonly ClientEndpointBootstrapStateStore _stateStore;
	private readonly IClientConfigurationCache _cache;

	public BootstrapController(
		ClientEndpointBootstrapStateStore stateStore,
		IClientConfigurationCache cache)
	{
		_stateStore = stateStore;
		_cache = cache;
	}

	[HttpGet("status")]
	public IActionResult Status()
	{
		var state = _stateStore.GetSnapshot();
		var snapshot = _cache.GetSnapshot();

		return Ok(new
		{
			state.IsAuthenticated,
			state.Message,
			state.UpdatedAtUtc,
			endpoints = state.Endpoints.Select(x => new
			{
				x.ClientEndpointCode,
				x.IsAuthenticated,
				x.Message,
				x.CorrelationId,
				x.UpdatedAtUtc
			}),
			loadedClients = snapshot?.Clients.Count ?? 0,
			loadedEndpoints = snapshot?.Endpoints.Count ?? 0,
			loadedEndpointCodes = snapshot?.Endpoints.Keys.OrderBy(x => x).ToList() ?? new List<string>(),
			loadedAtUtc = snapshot?.LoadedAtUtc
		});
	}
}
