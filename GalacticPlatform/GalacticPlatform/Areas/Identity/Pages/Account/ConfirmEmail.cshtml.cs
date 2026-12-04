using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ThePlatformCore.Services;
using ThePlatformCore.Services.Authentication;

namespace ThePlatformCore.Areas.Identity.Pages.Account;

[AllowAnonymous]
public sealed class ConfirmEmailModel(UserManager<IdentityUser> users) : PageModel
{
    public bool Confirmed { get; private set; }
    public string StatusMessage { get; private set; } = "This confirmation link is invalid or has expired.";
    public string ReturnUrl { get; private set; } = "/";

    public async Task<IActionResult> OnGetAsync(string? userId, string? code, string? app, string? returnUrl = null)
    {
        ReturnUrl = EntityProfileSession.NormalizeReturnUrl(Url, returnUrl);
        if (string.IsNullOrWhiteSpace(userId) || !AccountWorkspace.TryDecodeToken(code, out var token)) return Page();
        if (!AccountWorkspace.Matches(HttpContext.Session, app)) return AccountWorkspace.Choose(this);
        var user = await users.FindByIdAsync(userId);
        if (user != null)
            Confirmed = (await users.ConfirmEmailAsync(user, token)).Succeeded;
        if (Confirmed) StatusMessage = "Your email address is confirmed.";
        return Page();
    }
}
