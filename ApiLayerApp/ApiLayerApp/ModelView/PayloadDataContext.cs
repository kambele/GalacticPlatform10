namespace ApiLayerApp.ModelView
{
	public class PayloadDataContext
	{
		public Dictionary<string, object?> Values { get; set; } =
			new(StringComparer.OrdinalIgnoreCase);

		public object? GetValue(string key)
		{
			return Values.TryGetValue(key, out var value) ? value : null;
		}
	}
}