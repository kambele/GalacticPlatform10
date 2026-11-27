using ApiL1App.Models.ApiLayerApp;

namespace ApiL1App.Services;

public interface IProviderLoginRequestFactory
{
	ProviderLoginRequest BuildStartupLoginRequest();
	ProviderLoginRequest BuildIngestLoginRequest();
}