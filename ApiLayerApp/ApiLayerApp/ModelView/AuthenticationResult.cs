namespace ApiLayerApp.ModelView
{
	public class AuthenticationResult
	{
		public bool IsAuthenticated { get; set; }
		public string Message { get; set; } = string.Empty;

		public string? AuthenticationType { get; set; }

		public long? ProviderEndpointId { get; set; }
		public Guid? ProviderId { get; set; }

		public string? ProviderCode { get; set; }
		public string? ProviderEndpointCode { get; set; }

		public string? ProcessingMode { get; set; }
	}
}