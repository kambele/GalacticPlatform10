using ApiLayerApp.ModelView;

namespace ApiLayerApp.Services;

public interface IInboundPayloadValueResolver
{
	Task<string?> ResolveAsync(
		string? expression,
		InboundPayloadDataContext context,
		CancellationToken cancellationToken = default);
}