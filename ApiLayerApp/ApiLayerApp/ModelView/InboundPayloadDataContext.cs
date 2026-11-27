namespace ApiLayerApp.ModelView;

public class InboundPayloadDataContext
{
	public Dictionary<string, object?> Values { get; set; } =
		new(StringComparer.OrdinalIgnoreCase);

	public object? GetValue(string key)
	{
		if (Values.TryGetValue(key, out var value))
			return value;

		return null;
	}
}