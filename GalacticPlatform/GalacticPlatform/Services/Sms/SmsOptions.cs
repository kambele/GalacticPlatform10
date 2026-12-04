namespace ThePlatformCore.Services.Sms;

public sealed class SmsOptions
{
    public string UrlTemplate { get; set; } = string.Empty;
    public string RequestMethod { get; set; } = "GET";
    public string ApiKeyHeader { get; set; } = string.Empty;
    public string ApiKey { get; set; } = string.Empty;

    internal string? GetTemplate(IConfiguration configuration) =>
        string.IsNullOrWhiteSpace(UrlTemplate) ? configuration["SMS_URL"] : UrlTemplate;

    internal bool HasConfiguredGateway(IConfiguration configuration)
    {
        var template = GetTemplate(configuration);
        return template != null && template.Contains("[number]", StringComparison.OrdinalIgnoreCase) &&
            template.Contains("[message]", StringComparison.OrdinalIgnoreCase);
    }
}
