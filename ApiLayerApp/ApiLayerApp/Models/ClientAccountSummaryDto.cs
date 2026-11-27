namespace ApiLayerApp.ModelView
{
	public class ClientAccountSummaryDto
	{
		public Guid Id { get; set; }
		public Guid? ClientId { get; set; }
		public string? ClientName { get; set; }
		public string? AccountIdentifier { get; set; }
		public string? AccountName { get; set; }
		public string? CurrencyCode { get; set; }
		public bool IsActive { get; set; }
	}
}