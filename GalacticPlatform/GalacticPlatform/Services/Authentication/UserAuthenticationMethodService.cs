using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using ThePlatformCore.Data;
using ThePlatformCore.Services.Sms;

namespace ThePlatformCore.Services.Authentication;

internal sealed class UserAuthenticationMethodService : IUserAuthenticationMethodService
{
    public const string LoginProvider = "GalacticPlatform";
    public const string TokenName = "AuthenticationMethod";

    private readonly UserManager<IdentityUser> _userManager;
    private readonly ApplicationDbContext _database;
    private readonly WorkspaceEmailSender _email;
    private readonly IConfiguration _configuration;
    private readonly SmsOptions _sms;

    public UserAuthenticationMethodService(UserManager<IdentityUser> userManager, ApplicationDbContext database,
        WorkspaceEmailSender email, IConfiguration configuration, IOptions<SmsOptions> sms)
    {
        _userManager = userManager;
        _database = database;
        _email = email;
        _configuration = configuration;
        _sms = sms.Value;
    }

    public async Task<string> GetAsync(IdentityUser user)
    {
        if (!await _userManager.GetTwoFactorEnabledAsync(user))
            return UserAuthenticationMethods.Standard;

        var storedMethod = await _userManager.GetAuthenticationTokenAsync(user, LoginProvider, TokenName);
        if (!string.IsNullOrWhiteSpace(storedMethod))
        {
            return UserAuthenticationMethods.Normalize(storedMethod);
        }

        // The application historically supported authenticator-app 2FA only.
        // Preserve that behavior for existing users until the enablement script
        // writes an explicit preference.
        return UserAuthenticationMethods.Authenticator;
    }

    public async Task<IdentityResult> ValidateAsync(IdentityUser user, string method)
    {
        if (string.IsNullOrWhiteSpace(method) || !UserAuthenticationMethods.All.Contains(method.Trim()))
        {
            return Failed("AuthenticationMethodInvalid", "Select a valid authentication method.");
        }

        method = UserAuthenticationMethods.Normalize(method);

        if (method == UserAuthenticationMethods.Authenticator &&
            string.IsNullOrWhiteSpace(await _userManager.GetAuthenticatorKeyAsync(user)))
        {
            return Failed(
                "AuthenticatorNotConfigured",
                "The user must configure and verify an authenticator app before this method can be selected.");
        }

        if (method == UserAuthenticationMethods.Email &&
            (string.IsNullOrWhiteSpace(await _userManager.GetEmailAsync(user)) ||
             !await _userManager.IsEmailConfirmedAsync(user)))
        {
            return Failed(
                "ConfirmedEmailRequired",
                "Email authentication requires a confirmed email address.");
        }

        if (method == UserAuthenticationMethods.Sms &&
            (string.IsNullOrWhiteSpace(await _userManager.GetPhoneNumberAsync(user)) ||
             !await _userManager.IsPhoneNumberConfirmedAsync(user)))
        {
            return Failed(
                "ConfirmedPhoneRequired",
                "SMS authentication requires a confirmed mobile number.");
        }

        if (method == UserAuthenticationMethods.Email && !await _email.IsConfiguredAsync())
            return Failed("EmailDeliveryUnavailable", "Email delivery is not configured for this application.");
        if (method == UserAuthenticationMethods.Sms && !_sms.HasConfiguredGateway(_configuration))
            return Failed("SmsDeliveryUnavailable", "SMS delivery is not configured for this application.");

        return IdentityResult.Success;
    }

    public async Task<IdentityResult> SetAsync(IdentityUser user, string method)
    {
        var validation = await ValidateAsync(user, method);
        if (!validation.Succeeded)
        {
            return validation;
        }

        method = UserAuthenticationMethods.Normalize(method);

        await using var transaction = await _database.Database.BeginTransactionAsync();
        var tokenResult = await _userManager.SetAuthenticationTokenAsync(
            user,
            LoginProvider,
            TokenName,
            method);
        if (!tokenResult.Succeeded)
        {
            return tokenResult;
        }

        var result = await _userManager.SetTwoFactorEnabledAsync(
            user,
            method != UserAuthenticationMethods.Standard);
        if (result.Succeeded)
            await transaction.CommitAsync();
        return result;
    }

    private static IdentityResult Failed(string code, string description) =>
        IdentityResult.Failed(new IdentityError { Code = code, Description = description });
}
