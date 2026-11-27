using ApiL1App.Models.ApiLayerApp;

namespace ApiL1App.Services;

public interface IApiLayerAppAuthenticationClient
{
	Task<ProviderLoginResponse> LoginAsync(ProviderLoginRequest request, CancellationToken cancellationToken = default);
}