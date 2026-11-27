namespace ApiLayerApp.Services.Auth
{
	public class AuthenticationStrategyFactory
	{
		private readonly Dictionary<string, IAuthenticationStrategy> _strategies;

		public AuthenticationStrategyFactory(IEnumerable<IAuthenticationStrategy> strategies)
		{
			_strategies = strategies.ToDictionary(x => x.Code, StringComparer.OrdinalIgnoreCase);
		}

		public IAuthenticationStrategy Resolve(string code)
		{
			if (_strategies.TryGetValue(code, out var strategy))
				return strategy;

			throw new InvalidOperationException($"No authentication strategy registered for '{code}'.");
		}
	}
}