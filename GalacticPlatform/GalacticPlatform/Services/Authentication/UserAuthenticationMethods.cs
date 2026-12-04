using Microsoft.AspNetCore.Identity;

namespace ThePlatformCore.Services.Authentication;

public static class UserAuthenticationMethods
{
    public const string Standard = "Standard";
    public const string Authenticator = "Authenticator";
    public const string Email = "Email";
    public const string Sms = "Sms";

    public static readonly IReadOnlySet<string> All = new HashSet<string>(
        new[] { Standard, Authenticator, Email, Sms },
        StringComparer.OrdinalIgnoreCase);

    public static string Normalize(string? method) => method?.Trim().ToUpperInvariant() switch
    {
        "AUTHENTICATOR" or "2FA" or "TOTP" => Authenticator,
        "EMAIL" => Email,
        "SMS" or "PHONE" => Sms,
        _ => Standard
    };

    public static string GetTokenProvider(string method) => Normalize(method) switch
    {
        Authenticator => TokenOptions.DefaultAuthenticatorProvider,
        Email => TokenOptions.DefaultEmailProvider,
        Sms => TokenOptions.DefaultPhoneProvider,
        _ => string.Empty
    };
}
