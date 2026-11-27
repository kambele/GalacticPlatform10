using ApiL1App.Models.ApiLayerApp;
using ApiL1App.Models.Context;

namespace ApiL1App.Services;

public class BootstrapAuthService : IBootstrapAuthService
{
	private readonly IProviderLoginRequestFactory _requestFactory;
	private readonly IApiLayerAppAuthenticationClient _authenticationClient;
	private readonly ProviderSessionStore _sessionStore;
	private readonly ILogger<BootstrapAuthService> _logger;

	public BootstrapAuthService(
		IProviderLoginRequestFactory requestFactory,
		IApiLayerAppAuthenticationClient authenticationClient,
		ProviderSessionStore sessionStore,
		ILogger<BootstrapAuthService> logger)
	{
		_requestFactory = requestFactory;
		_authenticationClient = authenticationClient;
		_sessionStore = sessionStore;
		_logger = logger;
	}

	public async Task<ProviderContext> AuthenticateAsync(CancellationToken cancellationToken = default)
	{
		var request = _requestFactory.BuildStartupLoginRequest();
		var result = await _authenticationClient.LoginAsync(request, cancellationToken);

		if (!result.Authenticated)
		{
			throw new UnauthorizedAccessException(
				string.IsNullOrWhiteSpace(result.Message) ? "Authentication failed." : result.Message);
		}

		var context = new ProviderContext
		{
			IsAuthenticated = true,

			ProviderId = result.Provider?.Id ?? string.Empty,
			ProviderCode = result.Provider?.Code ?? string.Empty,
			ProviderName = result.Provider?.Name ?? string.Empty,
			ProviderShortName = result.Provider?.ShortName ?? string.Empty,
			ProviderStatus = result.Provider?.Status ?? string.Empty,

			ProviderEndpointId = result.ProviderEndpoint?.Id ?? 0,
			ProviderEndpointCode = result.ProviderEndpoint?.Code ?? string.Empty,
			ProviderEndpointName = result.ProviderEndpoint?.Name ?? string.Empty,
			AuthenticationType = result.AuthenticationType ?? string.Empty,
			ProviderEndpointBaseUrl = result.ProviderEndpoint?.BaseUrl ?? string.Empty,
			ProviderEndpointPath = result.ProviderEndpoint?.Path ?? string.Empty,
			ProviderEndpointHttpMethod = result.ProviderEndpoint?.HttpMethod ?? string.Empty,
			ProviderEndpointContentType = result.ProviderEndpoint?.ContentType ?? string.Empty,
			PayloadFormatId = result.ProviderEndpoint?.PayloadFormatId,
			ProcessingMode = string.IsNullOrWhiteSpace(result.ProviderEndpoint?.ProcessingMode)
				? "LOCAL"
				: result.ProviderEndpoint!.ProcessingMode,

			PaymentChannels = (result.PaymentChannels ?? new List<PaymentChannelInfo>())
				.Select(x => new PaymentChannelProfile
				{
					Id = x.Id,
					Code = x.Code,
					Name = x.Name,
					Reference = x.Reference
				})
				.ToList(),

			ClientAccounts = (result.ClientAccounts ?? new List<ClientAccountInfo>())
				.Select(x => new ClientAccountProfile
				{
					ClientAccountId = x.ClientAccountId,
					ClientId = x.ClientId,
					ClientName = x.ClientName,
					AccountIdentifier = x.AccountIdentifier,
					AccountName = x.AccountName,
					CurrencyCode = x.CurrencyCode,
					IsActive = x.IsActive
				})
				.ToList(),

			EndpointPayloadObject = new EndpointPayloadObjectProfile
			{
				Id = result.EndpointPayloadObject?.Id ?? 0,
				Code = result.EndpointPayloadObject?.Code ?? string.Empty,
				Name = result.EndpointPayloadObject?.Name ?? string.Empty,
				ContentType = result.EndpointPayloadObject?.ContentType ?? string.Empty,
				FormatType = result.EndpointPayloadObject?.FormatType ?? string.Empty,
				Payload = result.EndpointPayloadObject?.Payload ?? string.Empty,
				SchemaVersion = result.EndpointPayloadObject?.SchemaVersion ?? string.Empty,
				RootNode = result.EndpointPayloadObject?.RootNode ?? string.Empty,
				Fields = (result.EndpointPayloadObject?.Fields ?? new List<EndpointPayloadFieldInfo>())
					.Select(f => new EndpointPayloadFieldProfile
					{
						Id = f.Id,
						MappedPaymentEventFieldId = f.MappedPaymentEventFieldId,
						FieldName = f.FieldName,
						FieldCode = f.FieldCode,
						DisplayName = f.DisplayName,
						FieldPath = f.FieldPath,
						NodeType = f.NodeType,
						DataType = f.DataType,
						Length = f.Length,
						Precision = f.Precision,
						Scale = f.Scale,
						Required = f.Required,
						IsKey = f.IsKey,
						DefaultValue = f.DefaultValue,
						EnumValues = f.EnumValues,
						FormatRule = f.FormatRule,
						SortOrder = f.SortOrder,
						Description = f.Description,
						MappedPaymentEventField = f.MappedPaymentEventField == null
							? null
							: new PaymentEventFieldProfile
							{
								Id = f.MappedPaymentEventField.Id,
								ParentField = f.MappedPaymentEventField.ParentField,
								FieldName = f.MappedPaymentEventField.FieldName,
								FieldCode = f.MappedPaymentEventField.FieldCode,
								DisplayName = f.MappedPaymentEventField.DisplayName,
								FieldPath = f.MappedPaymentEventField.FieldPath,
								NodeType = f.MappedPaymentEventField.NodeType,
								DataType = f.MappedPaymentEventField.DataType,
								Length = f.MappedPaymentEventField.Length,
								Precision = f.MappedPaymentEventField.Precision,
								Scale = f.MappedPaymentEventField.Scale,
								Required = f.MappedPaymentEventField.Required,
								IsKey = f.MappedPaymentEventField.IsKey,
								DefaultValue = f.MappedPaymentEventField.DefaultValue,
								EnumValues = f.MappedPaymentEventField.EnumValues,
								FormatRule = f.MappedPaymentEventField.FormatRule,
								SortOrder = f.MappedPaymentEventField.SortOrder,
								Description = f.MappedPaymentEventField.Description
							}
					})
					.ToList()
			},

			AuthenticatedAtUtc = DateTime.UtcNow,
			CorrelationId = result.CorrelationId ?? string.Empty
		};

		_sessionStore.Set(result);

		_logger.LogInformation(
			"Layer1 startup login succeeded. Provider: {ProviderName}, Endpoint: {ProviderEndpointCode}, ProcessingMode: {ProcessingMode}",
			context.ProviderName,
			context.ProviderEndpointCode,
			context.ProcessingMode);

		return context;
	}
}