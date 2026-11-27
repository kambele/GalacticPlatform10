using ApiLayerApp.ModelView;
using ApiLayerApp.Services.Auth;

namespace ApiLayerApp.Services
{
	public class AuthenticationService : IAuthenticationService
	{
		private readonly IAuthenticationRepository _repo;
		private readonly AuthenticationStrategyFactory _factory;
		private readonly ISecureChannelValidationService _secureChannelValidationService;

		public AuthenticationService(
			IAuthenticationRepository repo,
			AuthenticationStrategyFactory factory,
			ISecureChannelValidationService secureChannelValidationService)
		{
			_repo = repo;
			_factory = factory;
			_secureChannelValidationService = secureChannelValidationService;
		}

		public async Task<AuthenticationResult> AuthenticateAsync(
			AuthenticationRequest request,
			HttpContext context,
			CancellationToken cancellationToken = default)
		{
			if (string.IsNullOrWhiteSpace(request.ProviderEndpointCode))
			{
				return new AuthenticationResult
				{
					IsAuthenticated = false,
					Message = "Provider endpoint is required."
				};
			}

			var profile = await _repo.GetProviderEndpointAuthenticationProfileAsync(
				request.ProviderEndpointCode,
				cancellationToken);

			if (profile == null)
			{
				return new AuthenticationResult
				{
					IsAuthenticated = false,
					Message = "Provider endpoint not found."
				};
			}

			if (!profile.IsEnabled)
			{
				return new AuthenticationResult
				{
					IsAuthenticated = false,
					Message = "Provider endpoint is disabled.",
					ProviderEndpointId = profile.ProviderEndpointId,
					ProviderId = profile.ProviderId,
					ProviderCode = profile.ProviderCode,
					ProviderEndpointCode = profile.ProviderEndpointCode,
					ProcessingMode = profile.ProcessingMode
				};
			}

			if (string.IsNullOrWhiteSpace(profile.AuthTypeCode))
			{
				return new AuthenticationResult
				{
					IsAuthenticated = false,
					Message = "Authentication type is not configured.",
					ProviderEndpointId = profile.ProviderEndpointId,
					ProviderId = profile.ProviderId,
					ProviderCode = profile.ProviderCode,
					ProviderEndpointCode = profile.ProviderEndpointCode,
					ProcessingMode = profile.ProcessingMode
				};
			}

			if (!string.Equals(profile.AuthTypeCode, request.AuthType, StringComparison.OrdinalIgnoreCase))
			{
				return new AuthenticationResult
				{
					IsAuthenticated = false,
					Message = $"Authentication type mismatch. Endpoint expects {profile.AuthTypeCode}.",
					AuthenticationType = profile.AuthTypeCode,
					ProviderEndpointId = profile.ProviderEndpointId,
					ProviderId = profile.ProviderId,
					ProviderCode = profile.ProviderCode,
					ProviderEndpointCode = profile.ProviderEndpointCode,
					ProcessingMode = profile.ProcessingMode
				};
			}

			try
			{
				var strategy = _factory.Resolve(profile.AuthTypeCode);
				var result = await strategy.AuthenticateAsync(
					request,
					profile,
					context,
					cancellationToken);

				if (!result.IsAuthenticated)
				{
					result.AuthenticationType = profile.AuthTypeCode;
					result.ProviderEndpointId = profile.ProviderEndpointId;
					result.ProviderId = profile.ProviderId;
					result.ProviderCode = profile.ProviderCode;
					result.ProviderEndpointCode = profile.ProviderEndpointCode;
					result.ProcessingMode = profile.ProcessingMode;
					return result;
				}

				var skipSecureChannelBootstrap =
					context.Request.Path.StartsWithSegments("/api/v1/auth/provider/login", StringComparison.OrdinalIgnoreCase) &&
					string.IsNullOrWhiteSpace(context.Request.Headers["x-secure-channel-code"]);

				if (!skipSecureChannelBootstrap)
				{
					var secureChannelResult = await _secureChannelValidationService.ValidateAsync(
						profile,
						context,
						cancellationToken);

					if (!secureChannelResult.IsAuthenticated)
					{
						secureChannelResult.AuthenticationType = profile.AuthTypeCode;
						secureChannelResult.ProviderEndpointId = profile.ProviderEndpointId;
						secureChannelResult.ProviderId = profile.ProviderId;
						secureChannelResult.ProviderCode = profile.ProviderCode;
						secureChannelResult.ProviderEndpointCode = profile.ProviderEndpointCode;
						secureChannelResult.ProcessingMode = profile.ProcessingMode;
						return secureChannelResult;
					}
				}

				result.AuthenticationType = profile.AuthTypeCode;
				result.ProviderEndpointId = profile.ProviderEndpointId;
				result.ProviderId = profile.ProviderId;
				result.ProviderCode = profile.ProviderCode;
				result.ProviderEndpointCode = profile.ProviderEndpointCode;
				result.ProcessingMode = profile.ProcessingMode;

				return result;
			}
			catch (Exception ex)
			{
				return new AuthenticationResult
				{
					IsAuthenticated = false,
					Message = ex.Message,
					AuthenticationType = profile.AuthTypeCode,
					ProviderEndpointId = profile.ProviderEndpointId,
					ProviderId = profile.ProviderId,
					ProviderCode = profile.ProviderCode,
					ProviderEndpointCode = profile.ProviderEndpointCode,
					ProcessingMode = profile.ProcessingMode
				};
			}
		}

		public async Task<AuthenticationResult> AuthenticateClientAsync(
			AuthenticationRequest request,
			HttpContext context,
			CancellationToken cancellationToken = default)
		{
			if (string.IsNullOrWhiteSpace(request.ProviderEndpointCode))
			{
				return new AuthenticationResult
				{
					IsAuthenticated = false,
					Message = "Client endpoint is required."
				};
			}

			var profile = await _repo.GetClientEndpointAuthenticationProfileAsync(
				request.ProviderEndpointCode,
				cancellationToken);

			if (profile == null)
			{
				return new AuthenticationResult
				{
					IsAuthenticated = false,
					Message = "Client endpoint not found."
				};
			}

			if (!profile.IsEnabled)
			{
				return new AuthenticationResult
				{
					IsAuthenticated = false,
					Message = "Client endpoint is disabled.",
					ProviderEndpointId = profile.ClientEndpointId,
					ProviderId = profile.ClientId,
					ProviderCode = profile.ClientCode,
					ProviderEndpointCode = profile.EndpointCode
				};
			}

			if (string.IsNullOrWhiteSpace(profile.AuthTypeCode))
			{
				return new AuthenticationResult
				{
					IsAuthenticated = false,
					Message = "Authentication type is not configured.",
					ProviderEndpointId = profile.ClientEndpointId,
					ProviderId = profile.ClientId,
					ProviderCode = profile.ClientCode,
					ProviderEndpointCode = profile.EndpointCode
				};
			}

			if (!string.Equals(profile.AuthTypeCode, request.AuthType, StringComparison.OrdinalIgnoreCase))
			{
				return new AuthenticationResult
				{
					IsAuthenticated = false,
					Message = $"Authentication type mismatch. Endpoint expects {profile.AuthTypeCode}.",
					AuthenticationType = profile.AuthTypeCode,
					ProviderEndpointId = profile.ClientEndpointId,
					ProviderId = profile.ClientId,
					ProviderCode = profile.ClientCode,
					ProviderEndpointCode = profile.EndpointCode
				};
			}

			try
			{
				var strategy = _factory.Resolve(profile.AuthTypeCode);
				var mappedProfile = MapClientProfile(profile);
				var result = await strategy.AuthenticateAsync(
					request,
					mappedProfile,
					context,
					cancellationToken);

				result.AuthenticationType = profile.AuthTypeCode;
				result.ProviderEndpointId = profile.ClientEndpointId;
				result.ProviderId = profile.ClientId;
				result.ProviderCode = profile.ClientCode;
				result.ProviderEndpointCode = profile.EndpointCode;
				result.ProcessingMode = "LAYER3";

				return result;
			}
			catch (Exception ex)
			{
				return new AuthenticationResult
				{
					IsAuthenticated = false,
					Message = ex.Message,
					AuthenticationType = profile.AuthTypeCode,
					ProviderEndpointId = profile.ClientEndpointId,
					ProviderId = profile.ClientId,
					ProviderCode = profile.ClientCode,
					ProviderEndpointCode = profile.EndpointCode,
					ProcessingMode = "LAYER3"
				};
			}
		}

		private static ProviderEndpointAuthProfile MapClientProfile(ClientEndpointAuthProfile profile)
		{
			return new ProviderEndpointAuthProfile
			{
				ProviderEndpointId = profile.ClientEndpointId,
				ProviderId = profile.ClientId,
				ProviderCode = profile.ClientCode,
				ProviderEndpointCode = profile.EndpointCode,
				AuthTypeCode = profile.AuthTypeCode,
				RequiresCertificate = profile.RequiresCertificate || profile.RequireMutualTls,
				RequiresSecret = profile.RequiresSecret,
				RequiresToken = profile.RequiresToken,
				RequiresSignature = profile.RequiresSignature || profile.RequireSignatureValidation,
				Secret = profile.Secret,
				ApiKey = profile.ApiKey,
				Username = profile.Username,
				Password = profile.Password,
				CertificateThumbprint = profile.CertificateThumbprint,
				IsEnabled = profile.IsEnabled,
				ProcessingMode = "LAYER3"
			};
		}
	}
}
