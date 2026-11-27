using ApiL3App.Models.Auth;

namespace ApiL3App.Services.Authentication;

public interface IApiLayerAppAuthenticationClient
{
	Task<ClientEndpointStartupAuthResponse> AuthenticateAsync(
		ClientEndpointStartupAuthRequest request,
		CancellationToken cancellationToken = default);
}
