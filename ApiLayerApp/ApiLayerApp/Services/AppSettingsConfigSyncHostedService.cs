using System.Data;
using System.Text.Json;
using ApiLayerApp.Models.Config;
using Dapper;
using Microsoft.Extensions.Options;

namespace ApiLayerApp.Services
{
	public sealed class AppSettingsConfigSyncHostedService : IHostedService
	{
		private static readonly JsonSerializerOptions SerializerOptions = new()
		{
			WriteIndented = true
		};

		private readonly IServiceProvider _serviceProvider;
		private readonly AppSettingsConfigSyncOptions _options;
		private readonly ILogger<AppSettingsConfigSyncHostedService> _logger;

		public AppSettingsConfigSyncHostedService(
			IServiceProvider serviceProvider,
			IOptions<AppSettingsConfigSyncOptions> options,
			ILogger<AppSettingsConfigSyncHostedService> logger)
		{
			_serviceProvider = serviceProvider;
			_options = options.Value;
			_logger = logger;
		}

		public async Task StartAsync(CancellationToken cancellationToken)
		{
			if (!_options.Enabled)
			{
				_logger.LogInformation("AppSettings config sync is disabled.");
				return;
			}

			using var scope = _serviceProvider.CreateScope();
			var db = scope.ServiceProvider.GetRequiredService<IDbConnection>();

			var providerColumnExists = await ColumnExistsAsync(
				db,
				"provider_endpoints",
				"appsettings_config",
				cancellationToken);

			var clientColumnExists = await ColumnExistsAsync(
				db,
				"clients",
				"appsettings_config",
				cancellationToken);

			if (!providerColumnExists && !clientColumnExists)
			{
				_logger.LogWarning("No appsettings_config columns were found on provider_endpoints or clients.");
				return;
			}

			if (providerColumnExists)
			{
				await SyncProviderEndpointConfigsAsync(db, cancellationToken);
			}

			if (clientColumnExists)
			{
				await SyncClientConfigsAsync(db, cancellationToken);
			}
		}

		public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;

		private async Task SyncProviderEndpointConfigsAsync(
			IDbConnection db,
			CancellationToken cancellationToken)
		{
			var rows = (await db.QueryAsync<ProviderEndpointSyncRow>(
				new CommandDefinition(@"
SELECT
    pe.id AS Id,
    pe.endpoint_code AS ProviderEndpointCode,
    at.code AS AuthenticationType,
    kvi.secret_reference AS SecretReference,
    kvi.username AS Username,
    kvi.password AS Password,

    sc.id AS SecureChannelId,
    sc.code AS SecureChannelCode,
    sc.channel_type AS SecureChannelType,
    sc.base_url AS SecureChannelBaseUrl,
    sc.port AS SecureChannelPort,
    sc.transport_mode AS SecureChannelTransportMode,
    scat.code AS SecureChannelAuthenticationType,
    ISNULL(sc.require_timestamp_validation, 0) AS SecureChannelRequireTimestampValidation,
    ISNULL(sc.require_nonce_validation, 0) AS SecureChannelRequireNonceValidation,
    ISNULL(sc.replay_protection_enabled, 0) AS SecureChannelReplayProtectionEnabled,
    ISNULL(sc.allowed_skew_seconds, 0) AS SecureChannelAllowedSkewSeconds,
    ISNULL(sc.session_timeout_seconds, 0) AS SecureChannelSessionTimeoutSeconds,
    ISNULL(sc.ip_restriction_enabled, 0) AS SecureChannelIpRestrictionEnabled,
    sc.allowed_ip_ranges AS SecureChannelAllowedIpRanges,
    CAST(sc.allow_tls_version AS varchar(50)) AS SecureChannelAllowedTlsVersion,
    sckvi.secret_reference AS SecureChannelSecretReference,
    sckvi.username AS SecureChannelUsername,
    sckvi.password AS SecureChannelPassword,
    sccert.vault_reference AS SecureChannelClientCertificateReference
FROM provider_endpoints pe
LEFT JOIN authentication_types at
    ON pe.authentication_type = at.id
LEFT JOIN key_vault_items kvi
    ON pe.key_vault_item = kvi.id
   AND ISNULL(kvi.is_deleted, 0) = 0
LEFT JOIN secure_channels sc
    ON pe.secure_channel = sc.id
LEFT JOIN authentication_types scat
    ON sc.authentication_type = scat.id
LEFT JOIN key_vault_items sckvi
    ON sc.signing_key = sckvi.id
   AND ISNULL(sckvi.is_deleted, 0) = 0
LEFT JOIN key_vault_items sccert
    ON sc.client_certificate = sccert.id
   AND ISNULL(sccert.is_deleted, 0) = 0
WHERE ISNULL(pe.is_deleted, 0) = 0
", cancellationToken: cancellationToken))).ToList();

			foreach (var row in rows)
			{
				var parameters = BuildParameters(
					row.AuthenticationType,
					row.SecretReference,
					row.Username,
					row.Password);

				var secureChannelParameters = BuildParameters(
					row.SecureChannelAuthenticationType,
					row.SecureChannelSecretReference,
					row.SecureChannelUsername,
					row.SecureChannelPassword);

				var payload = new
				{
					Layer1 = new
					{
						StartupLogin = new
						{
							ProviderEndpoint = row.ProviderEndpointCode,
							AuthenticationType = NormalizeAuthType(row.AuthenticationType),
							Parameters = parameters
						},
						IngestAuthentication = new
						{
							ProviderEndpoint = row.ProviderEndpointCode,
							AuthenticationType = NormalizeAuthType(row.AuthenticationType),
							Parameters = parameters
						},
						ApiLayerApp = new
						{
							BaseUrl = _options.Layer1.BaseUrl,
							LoginEndpoint = _options.Layer1.LoginEndpoint,
							LocalProcessingEndpoint = _options.Layer1.LocalProcessingEndpoint,
							CentralProcessingEndpoint = _options.Layer1.CentralProcessingEndpoint
						}
					}
				};


				var json = JsonSerializer.Serialize(payload, SerializerOptions);

				await db.ExecuteAsync(
					new CommandDefinition(@"
UPDATE provider_endpoints
SET appsettings_config = @AppSettingsConfig
WHERE id = @Id
", new
					{
						Id = row.Id,
						AppSettingsConfig = json
					}, cancellationToken: cancellationToken));
			}

			_logger.LogInformation(
				"Updated provider_endpoints.appsettings_config for {Count} provider endpoints.",
				rows.Count);
		}

		private async Task SyncClientConfigsAsync(
			IDbConnection db,
			CancellationToken cancellationToken)
		{
			var clients = (await db.QueryAsync<ClientSyncRow>(
				new CommandDefinition(@"
SELECT
    c.id AS Id,
    c.reference AS ClientCode
FROM clients c
WHERE ISNULL(c.is_deleted, 0) = 0
", cancellationToken: cancellationToken))).ToList();

			var endpoints = (await db.QueryAsync<ClientEndpointSyncRow>(
				new CommandDefinition(@"
SELECT
    ce.client AS ClientId,
    ce.code AS ClientEndpointCode,
    at.code AS AuthenticationType,
    kvi.secret_reference AS SecretReference,
    kvi.username AS Username,
    kvi.password AS Password
FROM client_endpoints ce
LEFT JOIN authentication_types at
    ON ce.authentication_type = at.id
LEFT JOIN key_vault_items kvi
    ON ce.key_vault_item = kvi.id
   AND ISNULL(kvi.is_deleted, 0) = 0
WHERE ISNULL(ce.is_deleted, 0) = 0
  AND ISNULL(ce.is_enabled, 1) = 1
  AND UPPER(ISNULL(ce.endpoint_type, '')) = 'L3_RELAY'
", cancellationToken: cancellationToken))).ToList();

			var groupedEndpoints = endpoints
				.GroupBy(x => x.ClientId)
				.ToDictionary(x => x.Key, x => x.ToList());

			foreach (var client in clients)
			{
				groupedEndpoints.TryGetValue(client.Id, out var clientEndpoints);
				clientEndpoints ??= new List<ClientEndpointSyncRow>();

				var bootstrap = clientEndpoints
					.Select(x => new
					{
						ClientEndpointCode = x.ClientEndpointCode,
						AuthenticationType = NormalizeAuthType(x.AuthenticationType),
						Parameters = BuildParameters(
							x.AuthenticationType,
							x.SecretReference,
							x.Username,
							x.Password)
					})
					.ToList();

				var payload = new
				{
					ApiL3 = new
					{
						ApiLayerApp = new
						{
							BaseUrl = _options.ApiL3.BaseUrl,
							ClientEndpointLoginPath = _options.ApiL3.ClientEndpointLoginPath
						},
						Bootstrap = bootstrap
					},
					Logging = new
					{
						LogLevel = new
						{
							Default = "Information",
							Microsoft_AspNetCore = "Warning"
						}
					},
					AllowedHosts = "*"
				};

				var json = JsonSerializer.Serialize(payload, SerializerOptions)
					.Replace("\"Microsoft_AspNetCore\"", "\"Microsoft.AspNetCore\"");

				await db.ExecuteAsync(
					new CommandDefinition(@"
UPDATE clients
SET appsettings_config = @AppSettingsConfig
WHERE id = @Id
", new
					{
						Id = client.Id,
						AppSettingsConfig = json
					}, cancellationToken: cancellationToken));
			}

			_logger.LogInformation(
				"Updated clients.appsettings_config for {Count} clients.",
				clients.Count);
		}

		private static async Task<bool> ColumnExistsAsync(
			IDbConnection db,
			string tableName,
			string columnName,
			CancellationToken cancellationToken)
		{
			var count = await db.ExecuteScalarAsync<int>(
				new CommandDefinition(@"
SELECT COUNT(1)
FROM INFORMATION_SCHEMA.COLUMNS
WHERE TABLE_NAME = @TableName
  AND COLUMN_NAME = @ColumnName
", new
				{
					TableName = tableName,
					ColumnName = columnName
				}, cancellationToken: cancellationToken));

			return count > 0;
		}

		private static string NormalizeAuthType(string? authenticationType)
		{
			return string.IsNullOrWhiteSpace(authenticationType)
				? "NONE"
				: authenticationType.Trim().ToUpperInvariant();
		}

		private static Dictionary<string, string> BuildParameters(
			string? authenticationType,
			string? secretReference,
			string? username,
			string? password)
		{
			var authType = NormalizeAuthType(authenticationType);
			var parameters = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

			switch (authType)
			{
				case "API_KEY":
					if (!string.IsNullOrWhiteSpace(secretReference))
						parameters["API_KEY"] = secretReference;
					break;

				case "BASIC_AUTH":
					if (!string.IsNullOrWhiteSpace(username))
						parameters["USERNAME"] = username;
					if (!string.IsNullOrWhiteSpace(password))
						parameters["PASSWORD"] = password;
					break;

				case "BEARER_TOKEN":
				case "JWT":
					if (!string.IsNullOrWhiteSpace(secretReference))
						parameters["TOKEN"] = secretReference;
					break;

				case "OAUTH2":
					if (!string.IsNullOrWhiteSpace(secretReference))
						parameters["ACCESS_TOKEN"] = secretReference;
					break;

				case "HMAC":
					if (!string.IsNullOrWhiteSpace(secretReference))
					{
						parameters["API_KEY"] = secretReference;
						parameters["SHARED_SECRET"] = secretReference;
					}
					break;
			}

			return parameters;
		}

		private sealed class ProviderEndpointSyncRow
		{
			public long Id { get; set; }
			public string? ProviderEndpointCode { get; set; }
			public string? AuthenticationType { get; set; }
			public string? SecretReference { get; set; }
			public string? Username { get; set; }
			public string? Password { get; set; }

			public long? SecureChannelId { get; set; }
			public string? SecureChannelCode { get; set; }
			public string? SecureChannelType { get; set; }
			public string? SecureChannelBaseUrl { get; set; }
			public int? SecureChannelPort { get; set; }
			public string? SecureChannelTransportMode { get; set; }
			public string? SecureChannelAuthenticationType { get; set; }
			public bool SecureChannelRequireTimestampValidation { get; set; }
			public bool SecureChannelRequireNonceValidation { get; set; }
			public bool SecureChannelReplayProtectionEnabled { get; set; }
			public int SecureChannelAllowedSkewSeconds { get; set; }
			public int SecureChannelSessionTimeoutSeconds { get; set; }
			public bool SecureChannelIpRestrictionEnabled { get; set; }
			public string? SecureChannelAllowedIpRanges { get; set; }
			public string? SecureChannelAllowedTlsVersion { get; set; }
			public string? SecureChannelSecretReference { get; set; }
			public string? SecureChannelUsername { get; set; }
			public string? SecureChannelPassword { get; set; }
			public string? SecureChannelClientCertificateReference { get; set; }
		}

		private sealed class ClientSyncRow
		{
			public Guid Id { get; set; }
			public string? ClientCode { get; set; }
		}

		private sealed class ClientEndpointSyncRow
		{
			public Guid ClientId { get; set; }
			public string? ClientEndpointCode { get; set; }
			public string? AuthenticationType { get; set; }
			public string? SecretReference { get; set; }
			public string? Username { get; set; }
			public string? Password { get; set; }
		}
	}
}
