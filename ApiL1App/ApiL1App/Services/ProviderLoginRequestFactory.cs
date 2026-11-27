using ApiL1App.Models.ApiLayerApp;
using ApiL1App.Models.Config;
using Microsoft.Extensions.Options;

namespace ApiL1App.Services;

public class ProviderLoginRequestFactory : IProviderLoginRequestFactory
{
	private readonly Layer1Options _options;

	public ProviderLoginRequestFactory(IOptions<Layer1Options> options)
	{
		_options = options.Value;
	}

	public ProviderLoginRequest BuildStartupLoginRequest()
	{
		return Build(_options.StartupLogin);
	}

	public ProviderLoginRequest BuildIngestLoginRequest()
	{
		return Build(_options.IngestAuthentication);
	}

	private static ProviderLoginRequest Build(AuthenticationProfileOptions auth)
	{
		if (string.IsNullOrWhiteSpace(auth.ProviderEndpoint))
			throw new InvalidOperationException("ProviderEndpoint is required.");

		if (string.IsNullOrWhiteSpace(auth.AuthenticationType))
			throw new InvalidOperationException("AuthenticationType is required.");

		return new ProviderLoginRequest
		{
			ProviderEndpoint = auth.ProviderEndpoint,
			AuthenticationType = auth.AuthenticationType,
			Parameters = auth.Parameters ?? new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
		};
	}
}