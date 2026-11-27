namespace ApiLayerApp.ModelView
{
	public class RenderedPayloadResult
	{
		public string Body { get; set; } = string.Empty;
		public string ContentType { get; set; } = string.Empty;
		public string FormatType { get; set; } = string.Empty;
		public string? RootNode { get; set; }
		public Dictionary<string, string> Headers { get; set; } = new();
	}
}