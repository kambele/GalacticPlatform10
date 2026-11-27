using ApiLayerApp.ModelView;

namespace ApiLayerApp.Services
{
	public interface IPayloadValueResolver
	{
		Task<string?> ResolveAsync(
			string? expression,
			PayloadDataContext context,
			CancellationToken cancellationToken = default);
	}
}