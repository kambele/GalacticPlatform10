using ApiLayerApp.ModelView;

namespace ApiLayerApp.Services
{
	public class ProviderOperationService : IProviderOperationService
	{
		private readonly IAuthenticationService _authenticationService;
		private readonly IPayloadService _payloadService;

		public ProviderOperationService(
			IAuthenticationService authenticationService,
			IPayloadService payloadService)
		{
			_authenticationService = authenticationService;
			_payloadService = payloadService;
		}

		public async Task<IngestResult> ProcessAsync(
			ProviderOperationRequest request,
			HttpContext httpContext,
			string? forcedProcessingMode = null,
			CancellationToken cancellationToken = default)
		{
			var correlationId = Guid.NewGuid().ToString("N");

			if (request == null)
				return Reject("Request body is required.", correlationId);

			if (string.IsNullOrWhiteSpace(request.ProviderEndpoint))
				return Reject("providerEndpoint is required.", correlationId);

			if (string.IsNullOrWhiteSpace(request.AuthenticationType))
				return Reject("authenticationType is required.", correlationId);

			var authRequest = new AuthenticationRequest
			{
				ProviderEndpointCode = request.ProviderEndpoint.Trim(),
				AuthType = request.AuthenticationType.Trim().ToUpperInvariant(),
				Parameters = request.Parameters ?? new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
			};

			var authResult = await _authenticationService.AuthenticateAsync(
				authRequest,
				httpContext,
				cancellationToken);

			if (!authResult.IsAuthenticated)
				return Reject(authResult.Message, correlationId);

			httpContext.Items["AuthenticatedProviderEndpointCode"] = authResult.ProviderEndpointCode;
			httpContext.Items["AuthenticatedProviderEndpointId"] = authResult.ProviderEndpointId;
			httpContext.Items["AuthenticatedProviderId"] = authResult.ProviderId;
			httpContext.Items["AuthenticatedProviderCode"] = authResult.ProviderCode;
			httpContext.Items["AuthenticatedAuthType"] = authResult.AuthenticationType;

			var effectiveProcessingMode = string.IsNullOrWhiteSpace(forcedProcessingMode)
				? authResult.ProcessingMode
				: forcedProcessingMode.ToUpperInvariant();

			httpContext.Items["ProcessingMode"] = effectiveProcessingMode;

			var ingestDto = new PaymentIngestDto
			{
				EventId = request.EventId,
				EventType = request.EventType,
				AccountIdentifier = request.AccountIdentifier,
				Transaction = request.Transaction,
				Payer = request.Payer,
				Metadata = request.Metadata
			};

			return await _payloadService.IngestAsync(
				ingestDto,
				httpContext,
				cancellationToken);
		}

		private static IngestResult Reject(string message, string correlationId)
		{
			return new IngestResult
			{
				Status = "REJECTED",
				Message = message,
				CorrelationId = correlationId
			};
		}
	}
}