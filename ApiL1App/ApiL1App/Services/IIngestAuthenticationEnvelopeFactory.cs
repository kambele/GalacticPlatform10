using ApiL1App.Models.Payments;

namespace ApiL1App.Services;

public interface IIngestAuthenticationEnvelopeFactory
{
	ProcessingAuthenticationEnvelope Build();
}