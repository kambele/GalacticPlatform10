#nullable disable

using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ThePlatformCore.Services.Authentication;

namespace ThePlatformCore.Areas.Identity.Pages.Account.Manage;

public sealed class TwoFactorAuthenticationModel : PageModel
{
    private readonly UserManager<IdentityUser> _userManager;
    private readonly IUserAuthenticationMethodService _authenticationMethodService;
    private readonly ILogger<TwoFactorAuthenticationModel> _logger;

    public TwoFactorAuthenticationModel(
        UserManager<IdentityUser> userManager,
        IUserAuthenticationMethodService authenticationMethodService,
        ILogger<TwoFactorAuthenticationModel> logger)
    {
        _userManager = userManager;
        _authenticationMethodService = authenticationMethodService;
        _logger = logger;
    }

    [BindProperty]
    public string AuthenticationMethod { get; set; }

    public bool HasAuthenticator { get; set; }
    public bool IsEnabled { get; set; }
    public bool HasConfirmedEmail { get; set; }
    public bool HasConfirmedPhone { get; set; }
    public string MaskedEmail { get; set; }
    public string MaskedPhone { get; set; }

    [TempData]
    public string StatusMessage { get; set; }

    public async Task<IActionResult> OnGetAsync()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null)
        {
            return NotFound($"Unable to load user with ID '{_userManager.GetUserId(User)}'.");
        }

        await LoadAsync(user);
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null)
        {
            return NotFound($"Unable to load user with ID '{_userManager.GetUserId(User)}'.");
        }

        if (string.IsNullOrWhiteSpace(AuthenticationMethod) ||
            !UserAuthenticationMethods.All.Contains(AuthenticationMethod.Trim()))
        {
            ModelState.AddModelError(string.Empty, "Select a valid authentication method.");
            await LoadAsync(user, preserveSelection: true);
            return Page();
        }

        AuthenticationMethod = UserAuthenticationMethods.Normalize(AuthenticationMethod);
        if (AuthenticationMethod == UserAuthenticationMethods.Authenticator &&
            await _authenticationMethodService.GetAsync(user) != UserAuthenticationMethods.Authenticator)
        {
            return RedirectToPage("./EnableAuthenticator");
        }

        var result = await _authenticationMethodService.SetAsync(user, AuthenticationMethod);
        if (!result.Succeeded)
        {
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }
            await LoadAsync(user, preserveSelection: true);
            return Page();
        }

        _logger.LogInformation(
            "User {UserId} selected {AuthenticationMethod} authentication.",
            user.Id,
            AuthenticationMethod);
        StatusMessage = $"Authentication method changed to {DisplayName(AuthenticationMethod)}.";
        return RedirectToPage();
    }

    private async Task LoadAsync(IdentityUser user, bool preserveSelection = false)
    {
        IsEnabled = await _userManager.GetTwoFactorEnabledAsync(user);
        if (!preserveSelection)
        {
            AuthenticationMethod = await _authenticationMethodService.GetAsync(user);
        }

        HasAuthenticator = !string.IsNullOrWhiteSpace(await _userManager.GetAuthenticatorKeyAsync(user));
        HasConfirmedEmail = await _userManager.IsEmailConfirmedAsync(user) &&
                            !string.IsNullOrWhiteSpace(await _userManager.GetEmailAsync(user));
        HasConfirmedPhone = await _userManager.IsPhoneNumberConfirmedAsync(user) &&
                            !string.IsNullOrWhiteSpace(await _userManager.GetPhoneNumberAsync(user));
        MaskedEmail = MaskEmail(await _userManager.GetEmailAsync(user));
        MaskedPhone = MaskPhone(await _userManager.GetPhoneNumberAsync(user));
    }

    private static string DisplayName(string method) => method switch
    {
        UserAuthenticationMethods.Authenticator => "authenticator app",
        UserAuthenticationMethods.Email => "email verification code",
        UserAuthenticationMethods.Sms => "SMS verification code",
        _ => "standard password"
    };

    private static string MaskEmail(string email)
    {
        if (string.IsNullOrWhiteSpace(email) || !email.Contains('@'))
        {
            return "not configured";
        }
        var parts = email.Split('@', 2);
        return $"{(parts[0].Length > 0 ? parts[0][..1] : "*")}***@{parts[1]}";
    }

    private static string MaskPhone(string phone)
    {
        var digits = new string((phone ?? string.Empty).Where(char.IsDigit).ToArray());
        return digits.Length <= 4 ? "not configured" : $"***{digits[^4..]}";
    }
}
