using ApiL1App.Models.Config;
using ApiL1App.Models.Payments;
using Microsoft.Extensions.Options;

namespace ApiL1App.Services;

public class IngestAuthenticationEnvelopeFactory : IIngestAuthenticationEnvelopeFactory
{
	private readonly Layer1Options _options;

	public IngestAuthenticationEnvelopeFactory(IOptions<Layer1Options> options)
	{
		_options = options.Value;
	}

	public ProcessingAuthenticationEnvelope Build()
	{
		var auth = _options.IngestAuthentication;

		if (string.IsNullOrWhiteSpace(auth.ProviderEndpoint))
			throw new InvalidOperationException("Layer1.IngestAuthentication.ProviderEndpoint is required.");

		if (string.IsNullOrWhiteSpace(auth.AuthenticationType))
			throw new InvalidOperationException("Layer1.IngestAuthentication.AuthenticationType is required.");

		return new ProcessingAuthenticationEnvelope
		{
			ProviderEndpoint = auth.ProviderEndpoint,
			AuthenticationType = auth.AuthenticationType,
			Parameters = new Dictionary<string, string>(auth.Parameters ?? new(), StringComparer.OrdinalIgnoreCase)
		};
	}
}