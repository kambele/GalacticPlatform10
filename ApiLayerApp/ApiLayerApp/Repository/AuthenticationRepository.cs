//using System.Data;
//using ApiLayerApp.ModelView;
//using ApiLayerApp.Services;
//using Dapper;

//namespace ApiLayerApp.Repository
//{
//	public class AuthenticationRepository : IAuthenticationRepository
//	{
//		private readonly IDbConnection _db;

//		public AuthenticationRepository(IDbConnection db)
//		{
//			_db = db;
//		}

//		public async Task<ProviderEndpointAuthenticationProfile?> GetProviderEndpointAuthenticationProfileAsync(
//			string providerCode,
//			string providerEndpointCode,
//			string? environment,
//			CancellationToken cancellationToken = default)
//		{
//			return await _db.QueryFirstOrDefaultAsync<ProviderEndpointAuthenticationProfile>(
//				new CommandDefinition(@"
//SELECT TOP 1
//    pe.id AS ProviderEndpointId,
//    pe.provider AS ProviderId,
//    fp.reference AS ProviderCode,
//    pe.endpoint_name AS ProviderEndpointCode,
//    at.code AS EndpointAuthenticationTypeCode,
//    pe.authentication_type AS AuthenticationTypeId,
//    ISNULL(pe.require_timestamp_validation, 0) AS RequireTimestampValidation,
//    ISNULL(pe.require_nonce_validation, 0) AS RequireNonceValidation,
//    ISNULL(pe.replay_protection_enabled, 0) AS ReplayProtectionEnabled,
//    pe.allowed_clock_skew_seconds AS AllowedClockSkewSeconds,
//    pe.key_vault_item AS KeyVaultItemId,
//    kvi.api_key AS ApiKeySecret,
//    kvi.secret_reference AS SharedSecret,
//    kvi.secret_reference AS JwtSecret,
//    pe.certificate AS CertificateId,
//    c.thumbprint AS CertificateThumbprint,
//    ISNULL(pe.is_enabled, 0) AS IsEnabled,
//    pe.status AS Status
//FROM provider_endpoints pe
//INNER JOIN financial_providers fp
//    ON pe.provider = fp.id
//LEFT JOIN authentication_types at
//    ON pe.authentication_type = at.id
//LEFT JOIN key_vault_items kvi
//    ON pe.key_vault_item = kvi.id
//LEFT JOIN certificates c
//    ON pe.certificate = c.id
//WHERE fp.reference = @ProviderCode
//  AND pe.endpoint_name = @ProviderEndpointCode
//  AND ISNULL(fp.is_deleted, 0) = 0
//  AND ISNULL(pe.is_deleted, 0) = 0
//", new
//				{
//					ProviderCode = providerCode,
//					ProviderEndpointCode = providerEndpointCode,
//					Environment = environment
//				}, cancellationToken: cancellationToken));
//		}
//	}
//}