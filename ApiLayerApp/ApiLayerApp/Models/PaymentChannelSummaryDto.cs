namespace ApiLayerApp.ModelView
{
	public class PaymentChannelSummaryDto
	{
		public Guid Id { get; set; }
		public string? Code { get; set; }
		public string? Name { get; set; }
		public string? Reference { get; set; }
	}
}