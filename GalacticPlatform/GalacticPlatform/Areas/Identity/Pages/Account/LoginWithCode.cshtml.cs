#nullable disable

using System.ComponentModel.DataAnnotations;
using System.Net;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ThePlatformCore.Services.Authentication;
using ThePlatformCore.Services;
using ThePlatformCore.Services.Sms;

namespace ThePlatformCore.Areas.Identity.Pages.Account;

public sealed class LoginWithCodeModel : PageModel
{
    private const int ResendCooldownSeconds = 30;

    private readonly SignInManager<IdentityUser> _signInManager;
    private readonly UserManager<IdentityUser> _userManager;
    private readonly IUserAuthenticationMethodService _authenticationMethodService;
    private readonly IEmailSender _emailSender;
    private readonly ISmsSender _smsSender;
    private readonly ILogger<LoginWithCodeModel> _logger;

    public LoginWithCodeModel(
        SignInManager<IdentityUser> signInManager,
        UserManager<IdentityUser> userManager,
        IUserAuthenticationMethodService authenticationMethodService,
        IEmailSender emailSender,
        ISmsSender smsSender,
        ILogger<LoginWithCodeModel> logger)
    {
        _signInManager = signInManager;
        _userManager = userManager;
        _authenticationMethodService = authenticationMethodService;
        _emailSender = emailSender;
        _smsSender = smsSender;
        _logger = logger;
    }

    [BindProperty]
    public InputModel Input { get; set; }

    public bool RememberMe { get; set; }
    public string ReturnUrl { get; set; }
    public string AuthenticationMethod { get; set; }
    public string MaskedDestination { get; set; }

    [TempData]
    public string StatusMessage { get; set; }

    public sealed class InputModel
    {
        [Required]
        [StringLength(8, MinimumLength = 6)]
        [Display(Name = "Verification code")]
        public string Code { get; set; }

        [Display(Name = "Remember this machine")]
        public bool RememberMachine { get; set; }
    }

    public async Task<IActionResult> OnGetAsync(bool rememberMe, string returnUrl = null)
    {
        returnUrl = EntityProfileSession.NormalizeReturnUrl(Url, returnUrl);
        var state = await LoadStateAsync(rememberMe, returnUrl);
        if (state.Result != null)
        {
            return state.Result;
        }

        await TrySendCodeAsync(state.User, force: false);
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(bool rememberMe, string returnUrl = null)
    {
        returnUrl = EntityProfileSession.NormalizeReturnUrl(Url, returnUrl);
        var state = await LoadStateAsync(rememberMe, returnUrl);
        if (state.Result != null)
        {
            return state.Result;
        }

        if (!ModelState.IsValid)
        {
            return Page();
        }

        var provider = UserAuthenticationMethods.GetTokenProvider(AuthenticationMethod);
        var code = Input.Code.Replace(" ", string.Empty).Replace("-", string.Empty);
        var result = await _signInManager.TwoFactorSignInAsync(
            provider,
            code,
            rememberMe,
            Input.RememberMachine);

        if (result.Succeeded)
        {
            _logger.LogInformation(
                "User {UserId} signed in using the {AuthenticationMethod} two-factor channel.",
                state.User.Id,
                AuthenticationMethod);
            ClearSendTimestamp(state.User.Id, AuthenticationMethod);
            EntityProfileSession.ClearIdentity(HttpContext.Session);
            return RedirectToAction("ContinueSignIn", "Account", new { area = "", returnUrl });
        }

        if (result.IsLockedOut)
        {
            _logger.LogWarning("User {UserId} was locked out during two-factor sign-in.", state.User.Id);
            return RedirectToPage("./Lockout");
        }

        ModelState.AddModelError(string.Empty, "The verification code is invalid or has expired.");
        return Page();
    }

    public async Task<IActionResult> OnPostResendAsync(bool rememberMe, string returnUrl = null)
    {
        // The resend button does not post a verification code. Remove the
        // validation error produced by the required Input.Code property.
        ModelState.Remove("Input.Code");

        returnUrl = EntityProfileSession.NormalizeReturnUrl(Url, returnUrl);
        var state = await LoadStateAsync(rememberMe, returnUrl);
        if (state.Result != null)
        {
            return state.Result;
        }

        await TrySendCodeAsync(state.User, force: true);
        return Page();
    }

    private async Task<(IdentityUser User, IActionResult Result)> LoadStateAsync(
        bool rememberMe,
        string returnUrl)
    {
        ReturnUrl = returnUrl;
        RememberMe = rememberMe;

        if (!EntityProfileSession.HasWorkspace(HttpContext.Session))
            return (null, await RestartLoginAsync(returnUrl));

        var user = await _signInManager.GetTwoFactorAuthenticationUserAsync();
        if (user == null)
        {
            return (null, await RestartLoginAsync(returnUrl));
        }

        AuthenticationMethod = await _authenticationMethodService.GetAsync(user);
        if (AuthenticationMethod == UserAuthenticationMethods.Authenticator)
        {
            return (user, RedirectToPage("./LoginWith2fa", new { ReturnUrl = returnUrl, RememberMe = rememberMe }));
        }

        if (AuthenticationMethod != UserAuthenticationMethods.Email &&
            AuthenticationMethod != UserAuthenticationMethods.Sms)
        {
            return (user, await RestartLoginAsync(returnUrl));
        }

        var destination = AuthenticationMethod == UserAuthenticationMethods.Email
            ? await _userManager.GetEmailAsync(user)
            : await _userManager.GetPhoneNumberAsync(user);
        if (string.IsNullOrWhiteSpace(destination))
        {
            ModelState.AddModelError(
                string.Empty,
                $"No {AuthenticationMethod.ToLowerInvariant()} destination is configured for this account.");
        }

        MaskedDestination = AuthenticationMethod == UserAuthenticationMethods.Email
            ? MaskEmail(destination)
            : MaskPhone(destination);

        return (user, null);
    }

    private async Task TrySendCodeAsync(IdentityUser user, bool force)
    {
        var elapsed = GetElapsedSinceLastSend(user.Id, AuthenticationMethod);
        if (elapsed.HasValue && elapsed.Value.TotalSeconds < ResendCooldownSeconds)
        {
            var remaining = ResendCooldownSeconds - (int)elapsed.Value.TotalSeconds;
            StatusMessage = force
                ? $"Please wait {Math.Max(1, remaining)} seconds before requesting another code."
                : $"A verification code was recently sent to {MaskedDestination}.";
            return;
        }

        var provider = UserAuthenticationMethods.GetTokenProvider(AuthenticationMethod);
        var validProviders = await _userManager.GetValidTwoFactorProvidersAsync(user);
        if (!validProviders.Contains(provider, StringComparer.Ordinal))
        {
            ModelState.AddModelError(
                string.Empty,
                $"The {AuthenticationMethod.ToLowerInvariant()} authentication method is not available for this account.");
            return;
        }

        SetSendTimestamp(user.Id, AuthenticationMethod);
        try
        {
            var code = await _userManager.GenerateTwoFactorTokenAsync(user, provider);
            if (AuthenticationMethod == UserAuthenticationMethods.Email)
            {
                var email = await _userManager.GetEmailAsync(user);
                await _emailSender.SendEmailAsync(
                    email,
                    "Your GalacticPlatform verification code",
                    $"<p>Your verification code is:</p><p style=\"font-size:24px;font-weight:700;letter-spacing:4px\">{WebUtility.HtmlEncode(code)}</p><p>This code expires shortly. If you did not attempt to sign in, you can ignore this message.</p>");
            }
            else
            {
                var phoneNumber = await _userManager.GetPhoneNumberAsync(user);
                await _smsSender.SendSmsAsync(
                    phoneNumber,
                    $"Your GalacticPlatform verification code is {code}. It expires shortly.",
                    HttpContext.RequestAborted);
            }

            StatusMessage = $"A verification code was sent to {MaskedDestination}.";
        }
        catch (Exception exception)
        {
            _logger.LogError(
                exception,
                "Could not send a {AuthenticationMethod} two-factor code for user {UserId}.",
                AuthenticationMethod,
                user.Id);
            ModelState.AddModelError(
                string.Empty,
                "The verification code could not be sent. Check the delivery configuration or try again.");
        }
    }

    private TimeSpan? GetElapsedSinceLastSend(string userId, string method)
    {
        var value = HttpContext.Session.GetString(GetSendTimestampKey(userId, method));
        return long.TryParse(value, out var timestamp)
            ? DateTimeOffset.UtcNow - DateTimeOffset.FromUnixTimeSeconds(timestamp)
            : null;
    }

    private void SetSendTimestamp(string userId, string method) =>
        HttpContext.Session.SetString(
            GetSendTimestampKey(userId, method),
            DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString());

    private void ClearSendTimestamp(string userId, string method) =>
        HttpContext.Session.Remove(GetSendTimestampKey(userId, method));

    private static string GetSendTimestampKey(string userId, string method) =>
        $"TwoFactorCodeSent:{userId}:{method}";

    private async Task<IActionResult> RestartLoginAsync(string returnUrl)
    {
        await HttpContext.SignOutAsync(IdentityConstants.TwoFactorUserIdScheme);
        StatusMessage = null;
        TempData["ErrorMessage"] = "Your two-factor sign-in session has expired. Please sign in again.";
        return RedirectToPage("./Login", new { ReturnUrl = returnUrl });
    }

    private static string MaskEmail(string email)
    {
        if (string.IsNullOrWhiteSpace(email) || !email.Contains('@'))
        {
            return "your email address";
        }

        var parts = email.Split('@', 2);
        var local = parts[0];
        var visible = local.Length == 0 ? "*" : local[..1];
        return $"{visible}***@{parts[1]}";
    }

    private static string MaskPhone(string phoneNumber)
    {
        var digits = new string((phoneNumber ?? string.Empty).Where(char.IsDigit).ToArray());
        return digits.Length <= 4 ? "your mobile number" : $"***{digits[^4..]}";
    }
}
