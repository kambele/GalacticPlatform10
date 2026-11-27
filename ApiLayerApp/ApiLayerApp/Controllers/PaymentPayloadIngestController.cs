using System.Text.Json;
using ApiLayerApp.ModelView;
using ApiLayerApp.Services;
using ApiLayerApp.Services.Logging;
using Microsoft.AspNetCore.Mvc;

namespace ApiLayerApp.Controllers;

[ApiController]
[Route("api/v1/payload/ingest/payment")]
public class PaymentPayloadIngestController : ControllerBase
{
	private readonly ICentralPaymentPayloadTransformer _transformer;
	private readonly IPaymentEventValidator _validator;
	private readonly IPayloadService _payloadService;
	private readonly IPaymentDtoMapper _mapper;
	private readonly IAuthenticationService _authenticationService;
	private readonly ILogger<PaymentPayloadIngestController> _logger;

	public PaymentPayloadIngestController(
		ICentralPaymentPayloadTransformer transformer,
		IPaymentEventValidator validator,
		IPayloadService payloadService,
		IPaymentDtoMapper mapper,
		IAuthenticationService authenticationService,
		ILogger<PaymentPayloadIngestController> logger)
	{
		_transformer = transformer;
		_validator = validator;
		_payloadService = payloadService;
		_mapper = mapper;
		_authenticationService = authenticationService;
		_logger = logger;
	}

	[HttpPost("central")]
	public async Task<IActionResult> IngestCentral(
		[FromBody] CentralPaymentIngestRequest request,
		CancellationToken cancellationToken)
	{
		var requestCorrelationId = HttpContext.TraceIdentifier;

		_logger.LogInformation(
			"ApiLayerApp central ingest request. CorrelationId: {CorrelationId}, ProviderEndpoint: {ProviderEndpoint}, AuthenticationType: {AuthenticationType}, ParameterCount: {ParameterCount}, Parameters: {@Parameters}, Payload: {Payload}",
			requestCorrelationId,
			request?.ProviderEndpoint,
			request?.AuthenticationType,
			request?.Parameters?.Count ?? 0,
			request?.Parameters == null
				? new Dictionary<string, string>()
				: LogSanitizer.SanitizeHeaders(request.Parameters),
			LogSanitizer.SummarizeBody(request?.Payload?.ToJsonString()));

		if (request == null)
		{
			return BadRequest(new
			{
				status = "REJECTED",
				message = "Request body is required.",
				correlationId = requestCorrelationId
			});
		}

		if (request.Payload == null)
		{
			return BadRequest(new
			{
				status = "REJECTED",
				message = "Missing provider payload.",
				correlationId = requestCorrelationId
			});
		}

		var authError = await AuthenticateAndAttachContextAsync(
			request.ProviderEndpoint,
			request.AuthenticationType,
			request.Parameters,
			requestCorrelationId,
			cancellationToken);

		if (authError != null)
			return authError;

		NormalizedPaymentEventRequest normalized;

		try
		{
			normalized = await _transformer.TransformAsync(request, cancellationToken);
		}
		catch (Exception ex)
		{
			_logger.LogError(ex, "CENTRAL payload transformation failed.");

			return BadRequest(new
			{
				status = "REJECTED",
				message = $"CENTRAL payload transformation failed: {ex.Message}",
				correlationId = requestCorrelationId
			});
		}

		var validationErrors = _validator.Validate(normalized);

		if (validationErrors.Count > 0)
		{
			_logger.LogWarning(
				"ApiLayerApp central ingest validation failed. CorrelationId: {CorrelationId}, Errors: {Errors}, Normalized: {Normalized}",
				requestCorrelationId,
				string.Join(" | ", validationErrors),
				LogSanitizer.SummarizeBody(JsonSerializer.Serialize(normalized)));

			return BadRequest(new
			{
				status = "REJECTED",
				message = string.Join(" ", validationErrors),
				correlationId = requestCorrelationId,
				normalizedPaymentEvent = normalized
			});
		}

		var dto = _mapper.Map(normalized);

		var result = await _payloadService.IngestAsync(
			dto,
			HttpContext,
			cancellationToken);

		_logger.LogInformation(
			"ApiLayerApp central ingest response. CorrelationId: {CorrelationId}, Status: {Status}, Message: {Message}, PaymentEventId: {PaymentEventId}, EventId: {EventId}, AccountIdentifier: {AccountIdentifier}",
			result.CorrelationId,
			result.Status,
			result.Message,
			result.PaymentEventId,
			result.EventId,
			result.AccountIdentifier);

		return Ok(new
		{
			status = result.Status,
			message = result.Message,
			correlationId = result.CorrelationId,
			rawId = result.RawId,
			paymentEventId = result.PaymentEventId,
			eventId = result.EventId,
			accountIdentifier = result.AccountIdentifier,
			clientAccountId = result.ClientAccountId,
			aml = result.Aml,
			routing = result.Routing,
			delivery = result.Delivery
		});
	}

	[HttpPost("local")]
	public async Task<IActionResult> IngestLocal(
		[FromBody] ProviderOperationRequest request,
		CancellationToken cancellationToken)
	{
		var requestCorrelationId = HttpContext.TraceIdentifier;

		_logger.LogInformation(
			"ApiLayerApp local ingest request. CorrelationId: {CorrelationId}, ProviderEndpoint: {ProviderEndpoint}, AuthenticationType: {AuthenticationType}, ParameterCount: {ParameterCount}, Parameters: {@Parameters}, Body: {Body}",
			requestCorrelationId,
			request?.ProviderEndpoint,
			request?.AuthenticationType,
			request?.Parameters?.Count ?? 0,
			request?.Parameters == null
				? new Dictionary<string, string>()
				: LogSanitizer.SanitizeHeaders(request.Parameters),
			LogSanitizer.SummarizeBody(JsonSerializer.Serialize(request)));

		if (request == null)
		{
			return BadRequest(new
			{
				status = "REJECTED",
				message = "Request body is required.",
				correlationId = requestCorrelationId
			});
		}

		var authError = await AuthenticateAndAttachContextAsync(
			request.ProviderEndpoint,
			request.AuthenticationType,
			request.Parameters,
			requestCorrelationId,
			cancellationToken);

		if (authError != null)
			return authError;

		var dto = new PaymentIngestDto
		{
			EventId = request.EventId,
			EventType = request.EventType,
			AccountIdentifier = request.AccountIdentifier,
			Transaction = request.Transaction,
			Payer = request.Payer,
			Metadata = request.Metadata
		};

		var result = await _payloadService.IngestAsync(
			dto,
			HttpContext,
			cancellationToken);

		_logger.LogInformation(
			"ApiLayerApp local ingest response. CorrelationId: {CorrelationId}, Status: {Status}, Message: {Message}, PaymentEventId: {PaymentEventId}, EventId: {EventId}, AccountIdentifier: {AccountIdentifier}",
			result.CorrelationId,
			result.Status,
			result.Message,
			result.PaymentEventId,
			result.EventId,
			result.AccountIdentifier);

		return Ok(new
		{
			status = result.Status,
			message = result.Message,
			correlationId = result.CorrelationId,
			rawId = result.RawId,
			paymentEventId = result.PaymentEventId,
			eventId = result.EventId,
			accountIdentifier = result.AccountIdentifier,
			clientAccountId = result.ClientAccountId,
			aml = result.Aml,
			routing = result.Routing,
			delivery = result.Delivery
		});
	}

	private async Task<IActionResult?> AuthenticateAndAttachContextAsync(
		string? providerEndpoint,
		string? authenticationType,
		Dictionary<string, string>? parameters,
		string correlationId,
		CancellationToken cancellationToken)
	{
		var authRequest = new AuthenticationRequest
		{
			ProviderEndpointCode = providerEndpoint?.Trim(),
			AuthType = authenticationType?.Trim(),
			Parameters = parameters ?? new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
		};

		var authResult = await _authenticationService.AuthenticateAsync(
			authRequest,
			HttpContext,
			cancellationToken);

		if (!authResult.IsAuthenticated)
		{
			_logger.LogWarning(
				"ApiLayerApp ingest authentication failed. CorrelationId: {CorrelationId}, ProviderEndpoint: {ProviderEndpoint}, AuthenticationType: {AuthenticationType}, Message: {Message}",
				correlationId,
				providerEndpoint,
				authenticationType,
				authResult.Message);

			return Unauthorized(new
			{
				status = "REJECTED",
				message = authResult.Message,
				authenticationType = authResult.AuthenticationType,
				providerEndpointId = authResult.ProviderEndpointId,
				providerEndpointCode = authResult.ProviderEndpointCode,
				processingMode = authResult.ProcessingMode,
				correlationId
			});
		}

		HttpContext.Items["AuthenticatedProviderEndpointId"] = authResult.ProviderEndpointId;
		HttpContext.Items["AuthenticatedProviderId"] = authResult.ProviderId;
		HttpContext.Items["AuthenticatedProviderEndpointCode"] = authResult.ProviderEndpointCode;

		return null;
	}
}
