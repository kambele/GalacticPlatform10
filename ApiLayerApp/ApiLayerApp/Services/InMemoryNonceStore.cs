using System.Collections.Concurrent;

namespace ApiLayerApp.Services
{
	public class InMemoryNonceStore : INonceStore
	{
		private readonly ConcurrentDictionary<string, DateTime> _store = new();

		public Task<bool> TryStoreAsync(
			string nonceKey,
			TimeSpan ttl,
			CancellationToken cancellationToken = default)
		{
			var now = DateTime.UtcNow;

			foreach (var item in _store)
			{
				if (item.Value <= now)
				{
					_store.TryRemove(item.Key, out _);
				}
			}

			var expiry = now.Add(ttl);
			var added = _store.TryAdd(nonceKey, expiry);

			return Task.FromResult(added);
		}
	}
}