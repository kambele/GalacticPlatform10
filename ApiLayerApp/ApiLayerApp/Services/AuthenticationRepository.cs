using System.Data;
using ApiLayerApp.ModelView;
using ApiLayerApp.Services;
using Dapper;
using Microsoft.Extensions.Caching.Memory;

namespace ApiLayerApp.Repository
{
	public class AuthenticationRepository : IAuthenticationRepository
	{
		private readonly IDbConnection _db;
		private readonly IMemoryCache _memoryCache;

		public AuthenticationRepository(IDbConnection db, IMemoryCache memoryCache)
		{
			_db = db;
			_memoryCache = memoryCache;
		}

		public async Task<ProviderEndpointAuthProfile?> GetProviderEndpointAuthenticationProfileAsync(
			string providerEndpointCode,
			CancellationToken cancellationToken = default)
		{
			var cacheKey = $"provider-auth-profile:{providerEndpointCode.Trim().ToUpperInvariant()}";

			if (_memoryCache.TryGetValue(cacheKey, out ProviderEndpointAuthProfile? cached))
			{
				return cached;
			}

			var result = await _db.QueryFirstOrDefaultAsync<ProviderEndpointAuthProfile>(
				new CommandDefinition(@"
SELECT TOP 1
    pe.id AS ProviderEndpointId,
    pe.provider AS ProviderId,
    fp.reference AS ProviderCode,
    pe.endpoint_code AS ProviderEndpointCode,
    at.code AS AuthTypeCode,

    ISNULL(at.requires_certificate, 0) AS RequiresCertificate,
    ISNULL(at.requires_secret, 0) AS RequiresSecret,
    ISNULL(at.requires_token, 0) AS RequiresToken,
    ISNULL(at.requires_signature, 0) AS RequiresSignature,

    kvi.secret_reference AS Secret,
    kvi.secret_reference AS ApiKey,
    kvi.username AS Username,
    kvi.password AS Password,

    c.thumbprint AS CertificateThumbprint,
    ISNULL(pe.is_active, 1) AS IsEnabled,
    pe.processing_mode AS ProcessingMode,

    pe.secure_channel AS SecureChannelId,
    sc.code AS SecureChannelCode,
    sc.channel_type AS SecureChannelType,
    sc.base_url AS SecureChannelBaseUrl,
    sc.port AS SecureChannelPort,
    sc.transport_mode AS SecureChannelTransportMode,
    scat.code AS SecureChannelAuthTypeCode,
    ISNULL(sc.is_active, 0) AS SecureChannelIsActive,
    ISNULL(sc.require_timestamp_validation, 0) AS SecureChannelRequireTimestampValidation,
    ISNULL(sc.require_nonce_validation, 0) AS SecureChannelRequireNonceValidation,
    ISNULL(sc.replay_protection_enabled, 0) AS SecureChannelReplayProtectionEnabled,
    ISNULL(sc.allowed_skew_seconds, 0) AS SecureChannelAllowedSkewSeconds,
    ISNULL(sc.session_timeout_seconds, 0) AS SecureChannelSessionTimeoutSeconds,
    ISNULL(sc.ip_restriction_enabled, 0) AS SecureChannelIpRestrictionEnabled,
    sc.allowed_ip_ranges AS SecureChannelAllowedIpRanges,
    CAST(sc.allow_tls_version AS varchar(50)) AS SecureChannelTlsVersion,
    scauth.secret_reference AS SecureChannelSecret,
    scauth.secret_reference AS SecureChannelApiKey,
    scauth.username AS SecureChannelUsername,
    scauth.password AS SecureChannelPassword,
    sccert.vault_reference AS SecureChannelCertificateReference
FROM provider_endpoints pe
JOIN financial_providers fp
    ON pe.provider = fp.id
JOIN authentication_types at
    ON pe.authentication_type = at.id
LEFT JOIN key_vault_items kvi
    ON pe.key_vault_item = kvi.id
LEFT JOIN certificates c
    ON pe.certificate = c.id
LEFT JOIN secure_channels sc
    ON pe.secure_channel = sc.id
LEFT JOIN authentication_types scat
    ON sc.authentication_type = scat.id
LEFT JOIN key_vault_items scauth
    ON sc.signing_key = scauth.id
LEFT JOIN key_vault_items sccert
    ON sc.client_certificate = sccert.id
WHERE pe.endpoint_code = @ProviderEndpointCode
  AND ISNULL(pe.is_deleted, 0) = 0
", new
				{
					ProviderEndpointCode = providerEndpointCode
				}, cancellationToken: cancellationToken));

			if (result != null)
			{
				_memoryCache.Set(cacheKey, result, TimeSpan.FromMinutes(15));
			}

			return result;
		}

		public async Task<ClientEndpointAuthProfile?> GetClientEndpointAuthenticationProfileAsync(
			string clientEndpointCode,
			CancellationToken cancellationToken = default)
		{
			var cacheKey = $"client-auth-profile:{clientEndpointCode.Trim().ToUpperInvariant()}";

			if (_memoryCache.TryGetValue(cacheKey, out ClientEndpointAuthProfile? cached))
			{
				return cached;
			}

			var result = await _db.QueryFirstOrDefaultAsync<ClientEndpointAuthProfile>(
				new CommandDefinition(@"
SELECT TOP 1
    ce.id AS ClientEndpointId,
    c.id AS ClientId,
    c.reference AS ClientCode,
    c.client_name AS ClientName,
    ce.code AS EndpointCode,
    ce.name AS EndpointName,
    at.code AS AuthTypeCode,

    ISNULL(at.requires_certificate, 0) AS RequiresCertificate,
    ISNULL(at.requires_secret, 0) AS RequiresSecret,
    ISNULL(at.requires_token, 0) AS RequiresToken,
    ISNULL(at.requires_signature, 0) AS RequiresSignature,

    kvi.secret_reference AS Secret,
    kvi.secret_reference AS ApiKey,
    kvi.username AS Username,
    kvi.password AS Password,
    cert.vault_reference AS CertificateThumbprint,

    ISNULL(ce.is_enabled, 1) AS IsEnabled,
    ISNULL(ce.require_mutual_tls, 0) AS RequireMutualTls,
    ISNULL(ce.require_signature, 0) AS RequireSignatureValidation,
    ISNULL(ce.require_timestamp_validation, 0) AS RequireTimestampValidation,
    ISNULL(ce.require_nonce_validation, 0) AS RequireNonceValidation,
    ISNULL(ce.replay_protection_enabled, 0) AS ReplayProtectionEnabled,
    ISNULL(ce.allowed_clock_skew_seconds, 0) AS AllowedClockSkewSeconds
FROM client_endpoints ce
JOIN clients c
    ON ce.client = c.id
LEFT JOIN authentication_types at
    ON ce.authentication_type = at.id
LEFT JOIN key_vault_items kvi
    ON ce.key_vault_item = kvi.id
   AND ISNULL(kvi.is_deleted, 0) = 0
LEFT JOIN key_vault_items cert
    ON ce.certificate = cert.id
   AND ISNULL(cert.is_deleted, 0) = 0
WHERE ce.code = @ClientEndpointCode
  AND ISNULL(ce.is_deleted, 0) = 0
  AND ISNULL(c.is_deleted, 0) = 0
", new
				{
					ClientEndpointCode = clientEndpointCode
				}, cancellationToken: cancellationToken));

			if (result != null)
			{
				_memoryCache.Set(cacheKey, result, TimeSpan.FromMinutes(15));
			}

			return result;
		}
	}
}
