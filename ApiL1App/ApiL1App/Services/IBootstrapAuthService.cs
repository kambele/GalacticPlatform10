using ApiL1App.Models.Context;

namespace ApiL1App.Services;

public interface IBootstrapAuthService
{
	Task<ProviderContext> AuthenticateAsync(CancellationToken cancellationToken = default);
}