using Microsoft.Extensions.Options;

namespace ThePlatformCore.Services.Sms;

public sealed class UrlTemplateSmsSender : ISmsSender
{
    private readonly HttpClient _httpClient;
    private readonly IConfiguration _configuration;
    private readonly SmsOptions _options;
    private readonly ILogger<UrlTemplateSmsSender> _logger;

    public UrlTemplateSmsSender(
        HttpClient httpClient,
        IConfiguration configuration,
        IOptions<SmsOptions> options,
        ILogger<UrlTemplateSmsSender> logger)
    {
        _httpClient = httpClient;
        _configuration = configuration;
        _options = options.Value;
        _logger = logger;
    }

    public async Task SendSmsAsync(
        string phoneNumber,
        string message,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(phoneNumber))
        {
            throw new ArgumentException("Recipient mobile number is required.", nameof(phoneNumber));
        }

        var template = _options.GetTemplate(_configuration);
        if (string.IsNullOrWhiteSpace(template))
        {
            throw new InvalidOperationException(
                "SMS delivery is not configured. Set Sms:UrlTemplate or SMS_URL.");
        }

        var requestUrl = template
            .Replace("[number]", Uri.EscapeDataString(phoneNumber), StringComparison.OrdinalIgnoreCase)
            .Replace("[message]", Uri.EscapeDataString(message), StringComparison.OrdinalIgnoreCase);
        var method = string.Equals(_options.RequestMethod, "POST", StringComparison.OrdinalIgnoreCase)
            ? HttpMethod.Post
            : HttpMethod.Get;

        using var request = new HttpRequestMessage(method, requestUrl);
        if (!string.IsNullOrWhiteSpace(_options.ApiKeyHeader) &&
            !string.IsNullOrWhiteSpace(_options.ApiKey))
        {
            request.Headers.TryAddWithoutValidation(_options.ApiKeyHeader, _options.ApiKey);
        }

        using var response = await _httpClient.SendAsync(request, cancellationToken);
        response.EnsureSuccessStatusCode();

        _logger.LogInformation("Two-factor SMS sent successfully to {MaskedPhoneNumber}.", Mask(phoneNumber));
    }

    private static string Mask(string value)
    {
        var digits = new string(value.Where(char.IsDigit).ToArray());
        return digits.Length <= 4 ? "****" : $"***{digits[^4..]}";
    }
}
