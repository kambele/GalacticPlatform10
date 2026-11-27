namespace ApiL3App.Models.Relay;

public sealed class RelayRequestEnvelope
{
	public string Method { get; set; } = "POST";
	public string? ContentType { get; set; }
	public string Body { get; set; } = string.Empty;
	public string QueryString { get; set; } = string.Empty;
	public Dictionary<string, string> Headers { get; set; } =
		new(StringComparer.OrdinalIgnoreCase);
}
