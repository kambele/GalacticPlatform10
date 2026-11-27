namespace ApiLayerApp.ModelView
{
	public class ProviderSummaryDto
	{
		public Guid Id { get; set; }
		public string? Code { get; set; }
		public string? Name { get; set; }
		public string? ShortName { get; set; }
		public string? Status { get; set; }
	}
}