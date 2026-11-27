namespace ApiLayerApp.Services
{
	public interface INonceStore
	{
		Task<bool> TryStoreAsync(
			string nonceKey,
			TimeSpan ttl,
			CancellationToken cancellationToken = default);
	}
}