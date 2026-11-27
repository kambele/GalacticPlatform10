using System.Text;
using ApiL3App.Models.Relay;
using ApiL3App.Services.Logging;
using ApiL3App.Services.Relay;
using Microsoft.AspNetCore.Mvc;

namespace ApiL3App.Controllers;

[ApiController]
[Route("api/v1/relay")]
public sealed class RelayController : ControllerBase
{
	private readonly IRelayService _relayService;
	private readonly ILogger<RelayController> _logger;

	public RelayController(IRelayService relayService, ILogger<RelayController> logger)
	{
		_relayService = relayService;
		_logger = logger;
	}

	[AcceptVerbs("GET", "POST", "PUT", "PATCH", "DELETE")]
	[Route("{endpointCode}")]
	public async Task<IActionResult> Relay(string endpointCode, CancellationToken cancellationToken)
	{
		var resolvedEndpointCode = Uri.UnescapeDataString(endpointCode ?? string.Empty);

		string body = string.Empty;

		if (Request.ContentLength.GetValueOrDefault() > 0)
		{
			using var reader = new StreamReader(Request.Body, Encoding.UTF8);
			body = await reader.ReadToEndAsync(cancellationToken);
		}

		var request = new RelayRequestEnvelope
		{
			Method = Request.Method,
			ContentType = Request.ContentType,
			Body = body,
			QueryString = Request.QueryString.Value ?? string.Empty,
			Headers = Request.Headers.ToDictionary(
				x => x.Key,
				x => x.Value.ToString(),
				StringComparer.OrdinalIgnoreCase)
		};

		_logger.LogInformation(
			"ApiL3 inbound relay request. RawEndpointCode: {RawEndpointCode}, ResolvedEndpointCode: {ResolvedEndpointCode}, Method: {Method}, ContentType: {ContentType}, QueryString: {QueryString}, HeaderCount: {HeaderCount}, BodyLength: {BodyLength}, Headers: {@Headers}, Body: {Body}",
			endpointCode,
			resolvedEndpointCode,
			request.Method,
			request.ContentType,
			request.QueryString,
			request.Headers.Count,
			request.Body.Length,
			LogSanitizer.SanitizeHeaders(request.Headers),
			LogSanitizer.SummarizeBody(request.Body));

		var result = await _relayService.RelayAsync(resolvedEndpointCode, request, cancellationToken);

		_logger.LogInformation(
			"ApiL3 outbound relay response. EndpointCode: {EndpointCode}, StatusCode: {StatusCode}, ContentType: {ContentType}, HeaderCount: {HeaderCount}, BodyLength: {BodyLength}, Headers: {@Headers}, Body: {Body}",
			resolvedEndpointCode,
			result.StatusCode,
			result.ContentType,
			result.Headers.Count,
			result.Body.Length,
			LogSanitizer.SanitizeHeaders(result.Headers),
			LogSanitizer.SummarizeBody(result.Body));

		Response.StatusCode = result.StatusCode;
		foreach (var header in result.Headers)
		{
			Response.Headers[header.Key] = header.Value;
		}

		if (string.IsNullOrWhiteSpace(result.ContentType))
		{
			return Content(result.Body);
		}

		return Content(result.Body, result.ContentType);
	}


}
