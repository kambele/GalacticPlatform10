namespace ApiLayerApp.ModelView
{
    public class AuthenticationRequest
    {
        public string? ProviderEndpointCode { get; set; }
        public string? AuthType { get; set; }

        public Dictionary<string, string> Parameters { get; set; } =
            new(StringComparer.OrdinalIgnoreCase);
    }
}