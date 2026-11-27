namespace ApiL1App.Models.Auth
{
	public class BootstrapAuthRequest
	{
		public string Username { get; set; } = string.Empty;
		public string Password { get; set; } = string.Empty;
		public string? ApiKey { get; set; }
	}
}
