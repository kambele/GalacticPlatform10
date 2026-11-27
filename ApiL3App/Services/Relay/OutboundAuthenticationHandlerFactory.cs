namespace ApiL3App.Services.Relay;

public sealed class OutboundAuthenticationHandlerFactory
{
	private readonly Dictionary<string, IOutboundAuthenticationHandler> _handlers;

	public OutboundAuthenticationHandlerFactory(IEnumerable<IOutboundAuthenticationHandler> handlers)
	{
		_handlers = handlers.ToDictionary(x => x.Code, StringComparer.OrdinalIgnoreCase);
	}

	public IOutboundAuthenticationHandler Resolve(string code)
	{
		if (_handlers.TryGetValue(code, out var handler))
		{
			return handler;
		}

		throw new InvalidOperationException($"No outbound authentication handler registered for '{code}'.");
	}
}
