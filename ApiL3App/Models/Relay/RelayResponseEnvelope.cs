namespace ApiL3App.Models.Relay;

public sealed class RelayResponseEnvelope
{
	public int StatusCode { get; set; }
	public string? ContentType { get; set; }
	public string Body { get; set; } = string.Empty;
	public Dictionary<string, string> Headers { get; set; } =
		new(StringComparer.OrdinalIgnoreCase);
}
