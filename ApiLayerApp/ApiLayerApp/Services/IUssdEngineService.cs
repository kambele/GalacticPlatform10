namespace ApiLayerApp.Services;

public interface IUssdEngineService
{
	Task<UssdGatewayResponse> ProcessAsync(UssdGatewayRequest request, HttpContext httpContext, CancellationToken cancellationToken = default);
}
