using System.Collections.Concurrent;
using System.Data;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Xml.Linq;
using ApiLayerApp.Models.Config;
using Dapper;
using Microsoft.Extensions.Options;

namespace ApiLayerApp.Services;

public sealed class UssdEngineService : IUssdEngineService
{
	private static readonly ConcurrentDictionary<string, bool> TableExistsCache = new(StringComparer.OrdinalIgnoreCase);
	private static readonly ConcurrentDictionary<string, HashSet<string>> TableColumnsCache = new(StringComparer.OrdinalIgnoreCase);

	private readonly IDbConnection _db;
	private readonly UssdOptions _options;
	private readonly ILogger<UssdEngineService> _logger;

	public UssdEngineService(
		IDbConnection db,
		IOptions<UssdOptions> options,
		ILogger<UssdEngineService> logger)
	{
		_db = db;
		_options = options.Value;
		_logger = logger;
	}

	public async Task<UssdGatewayResponse> ProcessAsync(
		UssdGatewayRequest request,
		HttpContext httpContext,
		CancellationToken cancellationToken = default)
	{
		if (request == null)
		{
			return BuildResponse(3, _options.UnexpectedErrorMessage, _options.DefaultPremiumCost, _options.DefaultPremiumReference);
		}

		try
		{
			var normalizedMsisdn = NormalizeMsisdn(request.Msisdn);
			var normalizedMessage = NormalizeMessage(request.Msg);
			var requestType = ParseRequestType(request.Type);
			var gatewaySessionId = (request.SessionId ?? string.Empty).Trim();

			if (string.IsNullOrWhiteSpace(normalizedMsisdn) || string.IsNullOrWhiteSpace(gatewaySessionId))
			{
				return BuildResponse(3, _options.UnexpectedErrorMessage, _options.DefaultPremiumCost, _options.DefaultPremiumReference);
			}

			if (!await HasCoreUssdTablesAsync(cancellationToken))
			{
				_logger.LogWarning("USSD request received before USSD tables were deployed. SessionId: {SessionId}", gatewaySessionId);
				return BuildResponse(3, _options.MaintenanceMessage, _options.DefaultPremiumCost, _options.DefaultPremiumReference);
			}

			var gateway = await LoadGatewayAsync(cancellationToken);
			var service = await LoadServiceAsync(gateway?.Id, cancellationToken);

			if (gateway == null || service == null)
			{
				_logger.LogWarning("No active USSD gateway/service configuration was found.");
				return BuildResponse(3, _options.MaintenanceMessage, _options.DefaultPremiumCost, _options.DefaultPremiumReference);
			}

			var effectiveLanguage = string.IsNullOrWhiteSpace(service.DefaultLanguage)
				? _options.DefaultLanguage
				: service.DefaultLanguage!;

			var isRegistered = await DetermineRegistrationStatusAsync(service.RegistrationLookupMode, normalizedMsisdn, cancellationToken);

			var session = await GetOrCreateSessionAsync(
				gateway.Id,
				gatewaySessionId,
				normalizedMsisdn,
				service,
				requestType,
				normalizedMessage,
				isRegistered,
				cancellationToken);

			var requestLogId = await LogRequestAsync(gateway, session, normalizedMsisdn, requestType, request.Msg, normalizedMessage, httpContext, cancellationToken);

			UssdMenuRecord? nextMenu;

			if (requestType == 3)
			{
				nextMenu = await ResolveTerminationMenuAsync(service, session, cancellationToken);
				await CloseSessionAsync(session.Id, "GATEWAY_CLOSE", cancellationToken);
			}
			else if (requestType == 1 || IsInitialRequest(normalizedMessage, gateway, service))
			{
				nextMenu = await ResolveEntryMenuAsync(service, isRegistered, cancellationToken);
			}
			else
			{
				nextMenu = await ResolveNextMenuAsync(service, session, normalizedMessage, requestType, effectiveLanguage, cancellationToken);
			}

			if (nextMenu == null)
			{
				var invalidSelection = await ResolveTranslatedMessageAsync(
					service.InvalidSelectionMenuMessageKey,
					effectiveLanguage,
					_options.InvalidSelectionMessage,
					cancellationToken);

				var failedResponse = BuildResponse(3, invalidSelection, gateway.DefaultPremiumCost ?? _options.DefaultPremiumCost, gateway.DefaultPremiumReference ?? _options.DefaultPremiumReference);

				await UpdateRequestLogAsync(requestLogId, "REJECTED", "No matching USSD menu could be resolved.", cancellationToken);
				await LogResponseAsync(gateway, session, null, failedResponse, cancellationToken);
				await CloseSessionAsync(session.Id, "ERROR", cancellationToken);

				return failedResponse;
			}

			var renderedMessage = await RenderMenuAsync(nextMenu, session.Id, effectiveLanguage, cancellationToken);
			var responseType = nextMenu.RequestTypeResponse ?? (string.Equals(nextMenu.MenuMode, "TERMINAL", StringComparison.OrdinalIgnoreCase) ? 3 : 2);
			var premiumCost = nextMenu.RequestCost ?? gateway.DefaultPremiumCost ?? _options.DefaultPremiumCost;
			var premiumReference = gateway.DefaultPremiumReference ?? _options.DefaultPremiumReference;

			var response = BuildResponse(responseType, renderedMessage, premiumCost, premiumReference);

			await UpdateSessionAsync(session.Id, nextMenu.Id, requestType, normalizedMessage, responseType == 3 ? "COMPLETED" : "WAITING_INPUT", cancellationToken);
			await UpdateRequestLogAsync(requestLogId, "PROCESSED", null, cancellationToken);
			await LogResponseAsync(gateway, session, nextMenu, response, cancellationToken);

			if (responseType == 3)
			{
				await CloseSessionAsync(session.Id, "NORMAL", cancellationToken);
			}

			return response;
		}
		catch (Exception ex)
		{
			_logger.LogError(ex, "USSD processing failed.");
			return BuildResponse(3, _options.UnexpectedErrorMessage, _options.DefaultPremiumCost, _options.DefaultPremiumReference);
		}
	}

	private async Task<bool> HasCoreUssdTablesAsync(CancellationToken cancellationToken)
	{
		var requiredTables = new[]
		{
			"ussd_gateways",
			"ussd_services",
			"ussd_menus",
			"ussd_sessions"
		};

		foreach (var table in requiredTables)
		{
			if (!await TableExistsAsync(table, cancellationToken))
			{
				return false;
			}
		}

		return true;
	}

	private async Task<bool> TableExistsAsync(string tableName, CancellationToken cancellationToken)
	{
		if (TableExistsCache.TryGetValue(tableName, out var exists))
		{
			return exists;
		}

		exists = await _db.ExecuteScalarAsync<int>(
			new CommandDefinition(@"
SELECT COUNT(1)
FROM INFORMATION_SCHEMA.TABLES
WHERE TABLE_NAME = @TableName
", new { TableName = tableName }, cancellationToken: cancellationToken)) > 0;

		TableExistsCache[tableName] = exists;
		return exists;
	}

	private async Task<HashSet<string>> GetTableColumnsAsync(string tableName, CancellationToken cancellationToken)
	{
		if (TableColumnsCache.TryGetValue(tableName, out var columns))
		{
			return columns;
		}

		var result = (await _db.QueryAsync<string>(
			new CommandDefinition(@"
SELECT COLUMN_NAME
FROM INFORMATION_SCHEMA.COLUMNS
WHERE TABLE_NAME = @TableName
", new { TableName = tableName }, cancellationToken: cancellationToken)))
			.ToHashSet(StringComparer.OrdinalIgnoreCase);

		TableColumnsCache[tableName] = result;
		return result;
	}

	private async Task<UssdGatewayRecord?> LoadGatewayAsync(CancellationToken cancellationToken)
	{
		if (!await TableExistsAsync("ussd_gateways", cancellationToken))
		{
			return null;
		}

		return await _db.QueryFirstOrDefaultAsync<UssdGatewayRecord>(
			new CommandDefinition(@"
SELECT TOP 1
	id AS Id,
	name AS Name,
	code AS Code,
	initial_request_code AS InitialRequestCode,
	timeout_message AS TimeoutMessage,
	default_premium_cost AS DefaultPremiumCost,
	default_premium_reference AS DefaultPremiumReference,
	msisdn_prefix_rule AS MsisdnPrefixRule,
	status AS Status
FROM ussd_gateways
WHERE status = 'ACTIVE'
  AND (@Code IS NULL OR code = @Code)
ORDER BY id
", new
			{
				Code = string.IsNullOrWhiteSpace(_options.DefaultGatewayCode) ? null : _options.DefaultGatewayCode
			}, cancellationToken: cancellationToken));
	}

	private async Task<UssdServiceRecord?> LoadServiceAsync(long? gatewayId, CancellationToken cancellationToken)
	{
		if (!await TableExistsAsync("ussd_services", cancellationToken))
		{
			return null;
		}

		return await _db.QueryFirstOrDefaultAsync<UssdServiceRecord>(
			new CommandDefinition(@"
SELECT TOP 1
	id AS Id,
	name AS Name,
	code AS Code,
	ussd_gateway AS UssdGatewayId,
	client AS ClientId,
	service_code AS ServiceCode,
	registered_entry_menu AS RegisteredEntryMenuId,
	unregistered_entry_menu AS UnregisteredEntryMenuId,
	invalid_selection_menu AS InvalidSelectionMenuId,
	timeout_menu AS TimeoutMenuId,
	default_language AS DefaultLanguage,
	registration_lookup_mode AS RegistrationLookupMode,
	normalize_msisdn AS NormalizeMsisdn,
	home_option_code AS HomeOptionCode,
	back_option_code AS BackOptionCode,
	terminate_option_code AS TerminateOptionCode,
	status AS Status
FROM ussd_services
WHERE status = 'ACTIVE'
  AND (@GatewayId IS NULL OR ussd_gateway = @GatewayId)
  AND (@Code IS NULL OR code = @Code OR service_code = @Code)
ORDER BY id
", new
			{
				GatewayId = gatewayId,
				Code = string.IsNullOrWhiteSpace(_options.DefaultServiceCode) ? null : _options.DefaultServiceCode
			}, cancellationToken: cancellationToken));
	}

	private async Task<bool> DetermineRegistrationStatusAsync(string? registrationLookupMode, string msisdn, CancellationToken cancellationToken)
	{
		var mode = (registrationLookupMode ?? "AML_CUSTOMER").Trim().ToUpperInvariant();

		return mode switch
		{
			"AML_CUSTOMER" => await ExistsByMsisdnAsync("aml_customers", msisdn, cancellationToken),
			"CUSTOMER_TABLE" => await ExistsByMsisdnAsync("clients", msisdn, cancellationToken),
			_ => false
		};
	}

	private async Task<bool> ExistsByMsisdnAsync(string tableName, string msisdn, CancellationToken cancellationToken)
	{
		if (!await TableExistsAsync(tableName, cancellationToken))
		{
			return false;
		}

		var columns = await GetTableColumnsAsync(tableName, cancellationToken);
		var candidateColumns = new[]
		{
			"msisdn",
			"mobile_number",
			"phone_number",
			"contact_number",
			"mobile",
			"phone"
		}.Where(columns.Contains).ToArray();

		if (candidateColumns.Length == 0)
		{
			return false;
		}

		var predicates = string.Join(" OR ", candidateColumns.Select(c => $"{c} = @Msisdn"));
		var sql = $@"
SELECT TOP 1 1
FROM {tableName}
WHERE ({predicates})
";

		return await _db.ExecuteScalarAsync<int?>(
			new CommandDefinition(sql, new { Msisdn = msisdn }, cancellationToken: cancellationToken)) == 1;
	}

	private async Task<UssdSessionRecord> GetOrCreateSessionAsync(
		long gatewayId,
		string gatewaySessionId,
		string msisdn,
		UssdServiceRecord service,
		int requestType,
		string normalizedMessage,
		bool isRegistered,
		CancellationToken cancellationToken)
	{
		var existing = await _db.QueryFirstOrDefaultAsync<UssdSessionRecord>(
			new CommandDefinition(@"
SELECT TOP 1
	us.id AS Id,
	rl.gateway_session_id AS GatewaySessionId,
	us.msisdn AS Msisdn,
	um.ussd_service AS UssdServiceId,
	us.menu AS CurrentMenuId,
	us.request_type AS RequestType,
	us.request_msg AS RequestMessage,
	CASE WHEN ISNULL(us.success, 0) = 1 THEN 'COMPLETED' ELSE 'OPEN' END AS SessionState,
	us.session_input AS SessionInputSnapshot,
	us.note AS Note
FROM ussd_request_logs rl
INNER JOIN ussd_sessions us ON us.id = rl.ussd_session
INNER JOIN ussd_menus um ON um.id = us.menu
WHERE rl.gateway_session_id = @GatewaySessionId
  AND rl.ussd_gateway = @GatewayId
  AND um.ussd_service = @ServiceId
  AND ISNULL(rl.is_deleted, 0) = 0
  AND ISNULL(us.is_deleted, 0) = 0
ORDER BY rl.id DESC
", new
			{
				GatewayId = gatewayId,
				GatewaySessionId = gatewaySessionId,
				ServiceId = service.Id
			}, cancellationToken: cancellationToken));

		if (existing != null)
		{
			return existing;
		}

		var entryMenu = await ResolveEntryMenuAsync(service, isRegistered, cancellationToken);
		if (entryMenu == null)
		{
			throw new InvalidOperationException("No USSD entry menu is configured for the active service.");
		}

		var newId = await _db.ExecuteScalarAsync<long>(
			new CommandDefinition(@"
INSERT INTO ussd_sessions (
	msisdn,
	menu,
	request_type,
	request_msg,
	session_input,
	success,
	note
)
VALUES (
	@Msisdn,
	@MenuId,
	@RequestType,
	@RequestMessage,
	@Snapshot,
	@Success,
	@Note
);
SELECT CAST(SCOPE_IDENTITY() AS BIGINT);
", new
			{
				Msisdn = msisdn,
				MenuId = entryMenu.Id,
				RequestType = requestType,
				RequestMessage = normalizedMessage,
				Snapshot = "{}",
				Success = 0,
				Note = $"Created by ApiLayerApp USSD engine. GatewaySessionId={gatewaySessionId}"
			}, cancellationToken: cancellationToken));

		return new UssdSessionRecord
		{
			Id = newId,
			GatewaySessionId = gatewaySessionId,
			Msisdn = msisdn,
			UssdServiceId = service.Id,
			CurrentMenuId = entryMenu.Id,
			RequestType = requestType,
			RequestMessage = normalizedMessage,
			SessionState = "OPEN",
			SessionInputSnapshot = "{}",
			Note = $"Created by ApiLayerApp USSD engine. GatewaySessionId={gatewaySessionId}"
		};
	}

	private async Task<long> LogRequestAsync(
		UssdGatewayRecord gateway,
		UssdSessionRecord session,
		string msisdn,
		int requestType,
		string? rawMessage,
		string normalizedMessage,
		HttpContext httpContext,
		CancellationToken cancellationToken)
	{
		if (!await TableExistsAsync("ussd_request_logs", cancellationToken))
		{
			return 0;
		}

		return await _db.ExecuteScalarAsync<long>(
			new CommandDefinition(@"
INSERT INTO ussd_request_logs (
	ussd_gateway,
	ussd_session,
	msisdn,
	gateway_session_id,
	request_type,
	message_payload,
	normalized_message,
	received_at,
	source_ip_address,
	processing_status,
	error_message,
	remarks
)
VALUES (
	@GatewayId,
	@SessionId,
	@Msisdn,
	@GatewaySessionId,
	@RequestType,
	@MessagePayload,
	@NormalizedMessage,
	GETDATE(),
	@SourceIp,
	'RECEIVED',
	'',
	''
);
SELECT CAST(SCOPE_IDENTITY() AS BIGINT);
", new
			{
				GatewayId = gateway.Id,
				SessionId = session.Id,
				Msisdn = msisdn,
				GatewaySessionId = session.GatewaySessionId,
				RequestType = requestType.ToString(),
				MessagePayload = rawMessage ?? string.Empty,
				NormalizedMessage = normalizedMessage,
				SourceIp = httpContext.Connection.RemoteIpAddress?.ToString()
			}, cancellationToken: cancellationToken));
	}

	private async Task UpdateRequestLogAsync(long requestLogId, string status, string? errorMessage, CancellationToken cancellationToken)
	{
		if (requestLogId <= 0 || !await TableExistsAsync("ussd_request_logs", cancellationToken))
		{
			return;
		}

		await _db.ExecuteAsync(
			new CommandDefinition(@"
UPDATE ussd_request_logs
SET processing_status = @Status,
	error_message = @ErrorMessage
WHERE id = @Id
", new
			{
				Id = requestLogId,
				Status = status,
				ErrorMessage = errorMessage ?? string.Empty
			}, cancellationToken: cancellationToken));
	}

	private async Task<UssdMenuRecord?> ResolveEntryMenuAsync(UssdServiceRecord service, bool isRegistered, CancellationToken cancellationToken)
	{
		var menuId = isRegistered ? service.RegisteredEntryMenuId : service.UnregisteredEntryMenuId;
		return menuId.HasValue ? await LoadMenuByIdAsync(menuId.Value, cancellationToken) : null;
	}

	private async Task<UssdMenuRecord?> ResolveTerminationMenuAsync(UssdServiceRecord service, UssdSessionRecord session, CancellationToken cancellationToken)
	{
		if (service.TimeoutMenuId.HasValue)
		{
			return await LoadMenuByIdAsync(service.TimeoutMenuId.Value, cancellationToken);
		}

		if (session.CurrentMenuId.HasValue)
		{
			var current = await LoadMenuByIdAsync(session.CurrentMenuId.Value, cancellationToken);
			if (current?.ExitMenuId != null)
			{
				return await LoadMenuByIdAsync(current.ExitMenuId.Value, cancellationToken);
			}

			return current;
		}

		return null;
	}

	private async Task<UssdMenuRecord?> ResolveNextMenuAsync(
		UssdServiceRecord service,
		UssdSessionRecord session,
		string normalizedMessage,
		int requestType,
		string language,
		CancellationToken cancellationToken)
	{
		var currentMenu = session.CurrentMenuId.HasValue
			? await LoadMenuByIdAsync(session.CurrentMenuId.Value, cancellationToken)
			: await ResolveEntryMenuAsync(service, true, cancellationToken);

		if (currentMenu == null)
		{
			return null;
		}

		if (MatchesControl(normalizedMessage, service.TerminateOptionCode))
		{
			if (currentMenu.ExitMenuId.HasValue)
			{
				return await LoadMenuByIdAsync(currentMenu.ExitMenuId.Value, cancellationToken);
			}

			return currentMenu;
		}

		if (MatchesControl(normalizedMessage, service.HomeOptionCode))
		{
			if (currentMenu.HomeMenuId.HasValue)
			{
				return await LoadMenuByIdAsync(currentMenu.HomeMenuId.Value, cancellationToken);
			}

			return await ResolveEntryMenuAsync(service, true, cancellationToken);
		}

		if (MatchesControl(normalizedMessage, service.BackOptionCode))
		{
			if (currentMenu.ParentMenuId.HasValue)
			{
				return await LoadMenuByIdAsync(currentMenu.ParentMenuId.Value, cancellationToken);
			}

			return await ResolveEntryMenuAsync(service, true, cancellationToken);
		}

		if (string.Equals(currentMenu.MenuMode, "INPUT", StringComparison.OrdinalIgnoreCase) && currentMenu.InputDefinitionId.HasValue)
		{
			var inputDefinition = await LoadInputDefinitionAsync(currentMenu.InputDefinitionId.Value, cancellationToken);
			if (inputDefinition == null)
			{
				return currentMenu.FailureMenuId.HasValue
					? await LoadMenuByIdAsync(currentMenu.FailureMenuId.Value, cancellationToken)
					: currentMenu;
			}

			var validated = ValidateInput(normalizedMessage, inputDefinition);
			if (!validated.IsValid)
			{
				if (!string.IsNullOrWhiteSpace(inputDefinition.FailureMessageKey))
				{
					var message = await ResolveTranslatedMessageAsync(inputDefinition.FailureMessageKey, language, _options.InvalidInputMessage, cancellationToken);
					currentMenu.DisplayFailureKey = null;
					currentMenu.DisplaySuccessKey = null;
					currentMenu.RuntimeOverrideMessage = message;
				}

				return currentMenu.FailureMenuId.HasValue
					? await LoadMenuByIdAsync(currentMenu.FailureMenuId.Value, cancellationToken)
					: currentMenu;
			}

			await CaptureSessionInputAsync(session, currentMenu, inputDefinition, normalizedMessage, validated.StoredValue, cancellationToken);
			await RunMenuActionIfConfiguredAsync(currentMenu, session, cancellationToken);

			if (currentMenu.SuccessMenuId.HasValue)
			{
				return await LoadMenuByIdAsync(currentMenu.SuccessMenuId.Value, cancellationToken);
			}

			return currentMenu;
		}

		var selectedOption = await LoadMenuOptionAsync(currentMenu.Id, normalizedMessage, cancellationToken);
		if (selectedOption == null)
		{
			if (service.InvalidSelectionMenuId.HasValue)
			{
				return await LoadMenuByIdAsync(service.InvalidSelectionMenuId.Value, cancellationToken);
			}

			return currentMenu;
		}

		if (selectedOption.RequestMappingId.HasValue)
		{
			var mapping = await LoadRequestMappingAsync(selectedOption.RequestMappingId.Value, normalizedMessage, cancellationToken);
			if (mapping != null)
			{
				await CaptureMappedSelectionAsync(session.Id, currentMenu.Id, mapping, selectedOption.OptionKey, cancellationToken);
			}
		}

		return selectedOption.NextMenuId.HasValue
			? await LoadMenuByIdAsync(selectedOption.NextMenuId.Value, cancellationToken)
			: currentMenu;
	}

	private async Task<UssdMenuRecord?> LoadMenuByIdAsync(long menuId, CancellationToken cancellationToken)
	{
		return await _db.QueryFirstOrDefaultAsync<UssdMenuRecord>(
			new CommandDefinition(@"
SELECT TOP 1
	id AS Id,
	name AS Name,
	ussd_service AS UssdServiceId,
	parent_menu AS ParentMenuId,
	registered_flow AS RegisteredFlow,
	menu_mode AS MenuMode,
	input_definition AS InputDefinitionId,
	request_type_response AS RequestTypeResponse,
	request_cost AS RequestCost,
	display_success_key AS DisplaySuccessKey,
	display_failure_key AS DisplayFailureKey,
	condition_rule AS ConditionRuleId,
	display_condition_rule AS DisplayConditionRuleId,
	action_profile AS ActionProfileId,
	success_menu AS SuccessMenuId,
	failure_menu AS FailureMenuId,
	exit_menu AS ExitMenuId,
	home_menu AS HomeMenuId,
	sort_order AS SortOrder,
	status AS Status
FROM ussd_menus
WHERE id = @Id
  AND status = 'ACTIVE'
", new { Id = menuId }, cancellationToken: cancellationToken));
	}

	private async Task<UssdInputDefinitionRecord?> LoadInputDefinitionAsync(long inputDefinitionId, CancellationToken cancellationToken)
	{
		return await _db.QueryFirstOrDefaultAsync<UssdInputDefinitionRecord>(
			new CommandDefinition(@"
SELECT TOP 1
	id AS Id,
	name AS Name,
	code AS Code,
	input_variable AS InputVariable,
	input_type AS InputType,
	minimum_length AS MinimumLength,
	maximum_length AS MaximumLength,
	validation_regex AS ValidationRegex,
	mask_input AS MaskInput,
	store_display_value AS StoreDisplayValue,
	retry_limit AS RetryLimit,
	failure_message_key AS FailureMessageKey,
	status AS Status
FROM ussd_input_definitions
WHERE id = @Id
  AND status = 'ACTIVE'
", new { Id = inputDefinitionId }, cancellationToken: cancellationToken));
	}

	private async Task<UssdMenuOptionRecord?> LoadMenuOptionAsync(long menuId, string requestCode, CancellationToken cancellationToken)
	{
		if (!await TableExistsAsync("ussd_menu_options", cancellationToken))
		{
			return null;
		}

		return await _db.QueryFirstOrDefaultAsync<UssdMenuOptionRecord>(
			new CommandDefinition(@"
SELECT TOP 1
	id AS Id,
	ussd_menu AS UssdMenuId,
	request_code AS RequestCode,
	option_key AS OptionKey,
	display_order AS DisplayOrder,
	next_menu AS NextMenuId,
	request_mapping AS RequestMappingId,
	option_type AS OptionType,
	requires_condition AS RequiresConditionId,
	status AS Status
FROM ussd_menu_options
WHERE ussd_menu = @MenuId
  AND request_code = @RequestCode
  AND status = 'ACTIVE'
ORDER BY display_order, id
", new
			{
				MenuId = menuId,
				RequestCode = requestCode
			}, cancellationToken: cancellationToken));
	}

	private async Task<UssdRequestMappingRecord?> LoadRequestMappingAsync(long requestMappingId, string requestCode, CancellationToken cancellationToken)
	{
		if (!await TableExistsAsync("ussd_request_mappings", cancellationToken))
		{
			return null;
		}

		return await _db.QueryFirstOrDefaultAsync<UssdRequestMappingRecord>(
			new CommandDefinition(@"
SELECT TOP 1
	id AS Id,
	ussd_menu AS UssdMenuId,
	message_value AS MessageValue,
	internal_value AS InternalValue,
	display_value AS DisplayValue,
	map_type AS MapType,
	sort_order AS SortOrder,
	status AS Status
FROM ussd_request_mappings
WHERE (id = @Id OR message_value = @RequestCode)
  AND status = 'ACTIVE'
ORDER BY sort_order, id
", new
			{
				Id = requestMappingId,
				RequestCode = requestCode
			}, cancellationToken: cancellationToken));
	}

	private InputValidationResult ValidateInput(string value, UssdInputDefinitionRecord definition)
	{
		var trimmed = value.Trim();

		if (definition.MinimumLength.HasValue && trimmed.Length < definition.MinimumLength.Value)
		{
			return InputValidationResult.Invalid();
		}

		if (definition.MaximumLength.HasValue && trimmed.Length > definition.MaximumLength.Value)
		{
			return InputValidationResult.Invalid();
		}

		if (!string.IsNullOrWhiteSpace(definition.ValidationRegex) && !Regex.IsMatch(trimmed, definition.ValidationRegex))
		{
			return InputValidationResult.Invalid();
		}

		var inputType = (definition.InputType ?? string.Empty).Trim().ToUpperInvariant();

		return inputType switch
		{
			"NUMBER" when !trimmed.All(char.IsDigit) => InputValidationResult.Invalid(),
			"AMOUNT" when !decimal.TryParse(trimmed, out _) => InputValidationResult.Invalid(),
			"MSISDN" when trimmed.Length < 8 => InputValidationResult.Invalid(),
			_ => InputValidationResult.Valid(trimmed)
		};
	}

	private async Task CaptureSessionInputAsync(
		UssdSessionRecord session,
		UssdMenuRecord menu,
		UssdInputDefinitionRecord definition,
		string rawValue,
		string storedValue,
		CancellationToken cancellationToken)
	{
		var sessionInputs = ParseSessionSnapshot(session.SessionInputSnapshot);
		var inputName = string.IsNullOrWhiteSpace(definition.InputVariable)
			? $"menu_{menu.Id}"
			: definition.InputVariable!;

		sessionInputs[inputName] = storedValue;
		var snapshot = JsonSerializer.Serialize(sessionInputs);

		await _db.ExecuteAsync(
			new CommandDefinition(@"
UPDATE ussd_sessions
SET session_input = @Snapshot
WHERE id = @Id
", new
			{
				Id = session.Id,
				Snapshot = snapshot
			}, cancellationToken: cancellationToken));

		if (await TableExistsAsync("ussd_session_inputs", cancellationToken))
		{
			await _db.ExecuteAsync(
				new CommandDefinition(@"
INSERT INTO ussd_session_inputs (
	ussd_session,
	ussd_menu,
	input_definition,
	input_name,
	raw_value,
	display_value,
	stored_value,
	sequence_number,
	captured_at,
	status,
	remarks
)
VALUES (
	@SessionId,
	@MenuId,
	@InputDefinitionId,
	@InputName,
	@RawValue,
	@DisplayValue,
	@StoredValue,
	@SequenceNumber,
	GETDATE(),
	'CAPTURED',
	''
)
", new
				{
					SessionId = session.Id,
					MenuId = menu.Id,
					InputDefinitionId = definition.Id,
					InputName = inputName,
					RawValue = rawValue,
					DisplayValue = definition.MaskInput ? MaskValue(rawValue) : rawValue,
					StoredValue = storedValue,
					SequenceNumber = sessionInputs.Count
				}, cancellationToken: cancellationToken));
		}
	}

	private async Task CaptureMappedSelectionAsync(
		long sessionId,
		long menuId,
		UssdRequestMappingRecord mapping,
		string? optionKey,
		CancellationToken cancellationToken)
	{
		if (!await TableExistsAsync("ussd_session_inputs", cancellationToken))
		{
			return;
		}

		await _db.ExecuteAsync(
			new CommandDefinition(@"
INSERT INTO ussd_session_inputs (
	ussd_session,
	ussd_menu,
	input_name,
	raw_value,
	display_value,
	stored_value,
	sequence_number,
	captured_at,
	status,
	remarks
)
VALUES (
	@SessionId,
	@MenuId,
	@InputName,
	@RawValue,
	@DisplayValue,
	@StoredValue,
	1,
	GETDATE(),
	'CAPTURED',
	''
)
", new
			{
				SessionId = sessionId,
				MenuId = menuId,
				InputName = string.IsNullOrWhiteSpace(optionKey) ? "selection" : optionKey,
				RawValue = mapping.MessageValue,
				DisplayValue = mapping.DisplayValue ?? mapping.MessageValue,
				StoredValue = mapping.InternalValue ?? mapping.MessageValue
			}, cancellationToken: cancellationToken));
	}

	private async Task RunMenuActionIfConfiguredAsync(UssdMenuRecord menu, UssdSessionRecord session, CancellationToken cancellationToken)
	{
		if (!menu.ActionProfileId.HasValue || !await TableExistsAsync("ussd_actions", cancellationToken))
		{
			return;
		}

		var action = await _db.QueryFirstOrDefaultAsync<UssdActionRecord>(
			new CommandDefinition(@"
SELECT TOP 1
	id AS Id,
	name AS Name,
	code AS Code,
	action_mode AS ActionMode,
	data_query AS DataQuery,
	update_query AS UpdateQuery,
	api_profile AS ApiProfileId,
	persist_session_snapshot AS PersistSessionSnapshot,
	allow_on_failure AS AllowOnFailure,
	success_message_key AS SuccessMessageKey,
	failure_message_key AS FailureMessageKey,
	status AS Status
FROM ussd_actions
WHERE id = @Id
  AND status = 'ACTIVE'
", new { Id = menu.ActionProfileId.Value }, cancellationToken: cancellationToken));

		if (action == null)
		{
			return;
		}

		if (!string.IsNullOrWhiteSpace(action.UpdateQuery))
		{
			var snapshot = ParseSessionSnapshot(session.SessionInputSnapshot);
			var parameters = new DynamicParameters();
			parameters.Add("SessionId", session.Id);
			parameters.Add("Msisdn", session.Msisdn);

			foreach (var pair in snapshot)
			{
				parameters.Add(pair.Key, pair.Value);
			}

			await _db.ExecuteAsync(
				new CommandDefinition(action.UpdateQuery, parameters, cancellationToken: cancellationToken));
		}
	}

	private async Task<string> RenderMenuAsync(UssdMenuRecord menu, long sessionId, string language, CancellationToken cancellationToken)
	{
		if (!string.IsNullOrWhiteSpace(menu.RuntimeOverrideMessage))
		{
			return menu.RuntimeOverrideMessage!;
		}

		var baseMessage = await ResolveTranslatedMessageAsync(menu.DisplaySuccessKey, language, menu.Name ?? _options.UnexpectedErrorMessage, cancellationToken);
		var optionLines = await LoadOptionLinesAsync(menu.Id, language, cancellationToken);
		var merged = optionLines.Count == 0
			? baseMessage
			: $"{baseMessage}\n{string.Join("\n", optionLines)}";

		var sessionSnapshot = await LoadSessionSnapshotAsync(sessionId, cancellationToken);
		return ReplaceTokens(merged, sessionSnapshot);
	}

	private async Task<List<string>> LoadOptionLinesAsync(long menuId, string language, CancellationToken cancellationToken)
	{
		if (!await TableExistsAsync("ussd_menu_options", cancellationToken))
		{
			return new List<string>();
		}

		var options = (await _db.QueryAsync<UssdMenuOptionRecord>(
			new CommandDefinition(@"
SELECT
	id AS Id,
	ussd_menu AS UssdMenuId,
	request_code AS RequestCode,
	option_key AS OptionKey,
	display_order AS DisplayOrder,
	next_menu AS NextMenuId,
	request_mapping AS RequestMappingId,
	option_type AS OptionType,
	requires_condition AS RequiresConditionId,
	status AS Status
FROM ussd_menu_options
WHERE ussd_menu = @MenuId
  AND status = 'ACTIVE'
ORDER BY display_order, id
", new { MenuId = menuId }, cancellationToken: cancellationToken))).ToList();

		var lines = new List<string>();
		foreach (var option in options)
		{
			var optionText = await ResolveTranslatedMessageAsync(option.OptionKey, language, option.OptionKey ?? option.RequestCode ?? string.Empty, cancellationToken);
			lines.Add($"{option.RequestCode}. {optionText}");
		}

		return lines;
	}

	private async Task<Dictionary<string, string>> LoadSessionSnapshotAsync(long sessionId, CancellationToken cancellationToken)
	{
		var snapshotJson = await _db.ExecuteScalarAsync<string?>(
			new CommandDefinition(@"
SELECT session_input
FROM ussd_sessions
WHERE id = @Id
", new { Id = sessionId }, cancellationToken: cancellationToken));

		return ParseSessionSnapshot(snapshotJson);
	}

	private static Dictionary<string, string> ParseSessionSnapshot(string? snapshotJson)
	{
		if (string.IsNullOrWhiteSpace(snapshotJson))
		{
			return new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
		}

		try
		{
			return JsonSerializer.Deserialize<Dictionary<string, string>>(snapshotJson)
				?? new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
		}
		catch
		{
			return new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
		}
	}

	private async Task<string> ResolveTranslatedMessageAsync(string? messageKey, string language, string fallback, CancellationToken cancellationToken)
	{
		if (string.IsNullOrWhiteSpace(messageKey) || !await TableExistsAsync("ussd_message_translations", cancellationToken))
		{
			return fallback;
		}

		var text = await _db.ExecuteScalarAsync<string?>(
			new CommandDefinition(@"
SELECT TOP 1 message_text
FROM ussd_message_translations
WHERE message_key = @MessageKey
  AND language = @Language
  AND status = 'ACTIVE'
ORDER BY id
", new
			{
				MessageKey = messageKey,
				Language = language
			}, cancellationToken: cancellationToken));

		return string.IsNullOrWhiteSpace(text) ? fallback : text!;
	}

	private async Task UpdateSessionAsync(long sessionId, long nextMenuId, int requestType, string requestMessage, string sessionState, CancellationToken cancellationToken)
	{
		await _db.ExecuteAsync(
			new CommandDefinition(@"
UPDATE ussd_sessions
SET menu = @CurrentMenu,
	request_type = @RequestType,
	request_msg = @RequestMessage,
	success = @Success
WHERE id = @Id
", new
			{
				Id = sessionId,
				CurrentMenu = nextMenuId,
				RequestType = requestType,
				RequestMessage = requestMessage,
				Success = string.Equals(sessionState, "COMPLETED", StringComparison.OrdinalIgnoreCase) ? 1 : 0
			}, cancellationToken: cancellationToken));
	}

	private async Task CloseSessionAsync(long sessionId, string terminationReason, CancellationToken cancellationToken)
	{
		await _db.ExecuteAsync(
			new CommandDefinition(@"
UPDATE ussd_sessions
SET success = CASE WHEN @TerminationReason IN ('NORMAL', 'GATEWAY_CLOSE') THEN 1 ELSE ISNULL(success, 0) END,
	note = CONCAT(
		ISNULL(note, ''),
		CASE WHEN ISNULL(note, '') = '' THEN '' ELSE ' | ' END,
		'Closed:',
		@TerminationReason,
		' @ ',
		CONVERT(varchar(19), GETDATE(), 120)
	)
WHERE id = @Id
", new
			{
				Id = sessionId,
				TerminationReason = terminationReason
			}, cancellationToken: cancellationToken));
	}

	private async Task LogResponseAsync(
		UssdGatewayRecord gateway,
		UssdSessionRecord session,
		UssdMenuRecord? menu,
		UssdGatewayResponse response,
		CancellationToken cancellationToken)
	{
		if (!await TableExistsAsync("ussd_response_logs", cancellationToken))
		{
			return;
		}

		await _db.ExecuteAsync(
			new CommandDefinition(@"
INSERT INTO ussd_response_logs (
	ussd_gateway,
	ussd_session,
	ussd_menu,
	response_type,
	response_message,
	premium_cost,
	premium_reference,
	response_xml,
	sent_at,
	delivery_status,
	error_message,
	remarks
)
VALUES (
	@GatewayId,
	@SessionId,
	@MenuId,
	@ResponseType,
	@ResponseMessage,
	@PremiumCost,
	@PremiumReference,
	@ResponseXml,
	GETDATE(),
	'SENT',
	'',
	''
)
", new
			{
				GatewayId = gateway.Id,
				SessionId = session.Id,
				MenuId = menu?.Id,
				ResponseType = response.Type.ToString(),
				ResponseMessage = response.Message,
				PremiumCost = response.PremiumCost,
				PremiumReference = response.PremiumReference,
				ResponseXml = response.Xml
			}, cancellationToken: cancellationToken));
	}

	private static string ReplaceTokens(string text, Dictionary<string, string> values)
	{
		var result = text;
		foreach (var pair in values)
		{
			result = result.Replace($"{{{{{pair.Key}}}}}", pair.Value ?? string.Empty, StringComparison.OrdinalIgnoreCase);
		}

		return result;
	}

	private UssdGatewayResponse BuildResponse(int type, string message, decimal premiumCost, string premiumReference)
	{
		var xml = new XElement("ussd",
			new XElement("type", type),
			new XElement("msg", message ?? string.Empty),
			new XElement("premium",
				new XElement("cost", premiumCost.ToString("0.##")),
				new XElement("ref", string.IsNullOrWhiteSpace(premiumReference) ? "1111" : premiumReference)));

		return new UssdGatewayResponse
		{
			Type = type,
			Message = message ?? string.Empty,
			PremiumCost = premiumCost,
			PremiumReference = string.IsNullOrWhiteSpace(premiumReference) ? "1111" : premiumReference,
			Xml = xml.ToString(SaveOptions.DisableFormatting)
		};
	}

	private string NormalizeMsisdn(string? msisdn)
	{
		var value = (msisdn ?? string.Empty).Trim();
		if (string.IsNullOrWhiteSpace(value))
		{
			return value;
		}

		if (!_options.NormalizeMsisdn)
		{
			return value;
		}

		var digits = new string(value.Where(char.IsDigit).ToArray());
		if (digits.StartsWith("264", StringComparison.Ordinal) && digits.Length >= 11)
		{
			return "0" + digits[3..];
		}

		return digits.Length > 0 ? digits : value;
	}

	private static string NormalizeMessage(string? msg)
	{
		var value = (msg ?? string.Empty).Trim();
		return string.Equals(value, "User timeout", StringComparison.OrdinalIgnoreCase) ? string.Empty : value;
	}

	private static int ParseRequestType(string? type)
	{
		return int.TryParse((type ?? string.Empty).Trim(), out var parsed) && parsed is >= 1 and <= 3
			? parsed
			: 1;
	}

	private bool IsInitialRequest(string normalizedMessage, UssdGatewayRecord gateway, UssdServiceRecord service)
	{
		if (string.IsNullOrWhiteSpace(normalizedMessage))
		{
			return true;
		}

		return string.Equals(normalizedMessage, gateway.InitialRequestCode, StringComparison.OrdinalIgnoreCase)
			|| string.Equals(normalizedMessage, service.ServiceCode, StringComparison.OrdinalIgnoreCase)
			|| string.Equals(normalizedMessage, _options.InitialRequestCode, StringComparison.OrdinalIgnoreCase);
	}

	private static bool MatchesControl(string requestValue, string? controlCode)
	{
		return !string.IsNullOrWhiteSpace(controlCode)
			&& string.Equals(requestValue.Trim(), controlCode.Trim(), StringComparison.OrdinalIgnoreCase);
	}

	private static string MaskValue(string value)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			return string.Empty;
		}

		if (value.Length <= 2)
		{
			return new string('*', value.Length);
		}

		return new string('*', value.Length - 2) + value[^2..];
	}

	private sealed class UssdGatewayRecord
	{
		public long Id { get; set; }
		public string? Name { get; set; }
		public string? Code { get; set; }
		public string? InitialRequestCode { get; set; }
		public string? TimeoutMessage { get; set; }
		public decimal? DefaultPremiumCost { get; set; }
		public string? DefaultPremiumReference { get; set; }
		public string? MsisdnPrefixRule { get; set; }
		public string? Status { get; set; }
	}

	private sealed class UssdServiceRecord
	{
		public long Id { get; set; }
		public string? Name { get; set; }
		public string? Code { get; set; }
		public long? UssdGatewayId { get; set; }
		public Guid? ClientId { get; set; }
		public string? ServiceCode { get; set; }
		public long? RegisteredEntryMenuId { get; set; }
		public long? UnregisteredEntryMenuId { get; set; }
		public long? InvalidSelectionMenuId { get; set; }
		public long? TimeoutMenuId { get; set; }
		public string? DefaultLanguage { get; set; }
		public string? RegistrationLookupMode { get; set; }
		public bool NormalizeMsisdn { get; set; }
		public string? HomeOptionCode { get; set; }
		public string? BackOptionCode { get; set; }
		public string? TerminateOptionCode { get; set; }
		public string? Status { get; set; }

		// Fallback logical key used when invalid selection menu is absent.
		public string? InvalidSelectionMenuMessageKey => "INVALID_SELECTION";
	}

	private sealed class UssdSessionRecord
	{
		public long Id { get; set; }
		public string? GatewaySessionId { get; set; }
		public string? Msisdn { get; set; }
		public long? UssdServiceId { get; set; }
		public long? CurrentMenuId { get; set; }
		public long? RequestType { get; set; }
		public string? RequestMessage { get; set; }
		public string? SessionState { get; set; }
		public string? SessionInputSnapshot { get; set; }
		public string? Note { get; set; }
	}

	private sealed class UssdMenuRecord
	{
		public long Id { get; set; }
		public string? Name { get; set; }
		public long? UssdServiceId { get; set; }
		public long? ParentMenuId { get; set; }
		public bool RegisteredFlow { get; set; }
		public string? MenuMode { get; set; }
		public long? InputDefinitionId { get; set; }
		public int? RequestTypeResponse { get; set; }
		public decimal? RequestCost { get; set; }
		public string? DisplaySuccessKey { get; set; }
		public string? DisplayFailureKey { get; set; }
		public long? ConditionRuleId { get; set; }
		public long? DisplayConditionRuleId { get; set; }
		public long? ActionProfileId { get; set; }
		public long? SuccessMenuId { get; set; }
		public long? FailureMenuId { get; set; }
		public long? ExitMenuId { get; set; }
		public long? HomeMenuId { get; set; }
		public int? SortOrder { get; set; }
		public string? Status { get; set; }
		public string? RuntimeOverrideMessage { get; set; }
	}

	private sealed class UssdMenuOptionRecord
	{
		public long Id { get; set; }
		public long UssdMenuId { get; set; }
		public string? RequestCode { get; set; }
		public string? OptionKey { get; set; }
		public int? DisplayOrder { get; set; }
		public long? NextMenuId { get; set; }
		public long? RequestMappingId { get; set; }
		public string? OptionType { get; set; }
		public long? RequiresConditionId { get; set; }
		public string? Status { get; set; }
	}

	private sealed class UssdInputDefinitionRecord
	{
		public long Id { get; set; }
		public string? Name { get; set; }
		public string? Code { get; set; }
		public string? InputVariable { get; set; }
		public string? InputType { get; set; }
		public int? MinimumLength { get; set; }
		public int? MaximumLength { get; set; }
		public string? ValidationRegex { get; set; }
		public bool MaskInput { get; set; }
		public bool StoreDisplayValue { get; set; }
		public int? RetryLimit { get; set; }
		public string? FailureMessageKey { get; set; }
		public string? Status { get; set; }
	}

	private sealed class UssdRequestMappingRecord
	{
		public long Id { get; set; }
		public long UssdMenuId { get; set; }
		public string? MessageValue { get; set; }
		public string? InternalValue { get; set; }
		public string? DisplayValue { get; set; }
		public string? MapType { get; set; }
		public int? SortOrder { get; set; }
		public string? Status { get; set; }
	}

	private sealed class UssdActionRecord
	{
		public long Id { get; set; }
		public string? Name { get; set; }
		public string? Code { get; set; }
		public string? ActionMode { get; set; }
		public string? DataQuery { get; set; }
		public string? UpdateQuery { get; set; }
		public long? ApiProfileId { get; set; }
		public bool PersistSessionSnapshot { get; set; }
		public bool AllowOnFailure { get; set; }
		public string? SuccessMessageKey { get; set; }
		public string? FailureMessageKey { get; set; }
		public string? Status { get; set; }
	}

	private readonly record struct InputValidationResult(bool IsValid, string StoredValue)
	{
		public static InputValidationResult Valid(string storedValue) => new(true, storedValue);
		public static InputValidationResult Invalid() => new(false, string.Empty);
	}
}
