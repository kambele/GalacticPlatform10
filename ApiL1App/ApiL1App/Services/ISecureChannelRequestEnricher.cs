namespace ApiL1App.Services;

public interface ISecureChannelRequestEnricher
{
	string ResolveBaseUrl();
	HttpMessageHandler BuildHandler();
	void Apply(HttpRequestMessage request, string body);
}
