using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ThePlatformCore.Services;
using ThePlatformCore.Services.Authentication;

namespace ThePlatformCore.Areas.Identity.Pages.Account;

[AllowAnonymous]
public sealed class ResendEmailConfirmationModel(UserManager<IdentityUser> users, AccountEmailLinks email) : PageModel
{
    [BindProperty]
    public EmailInput Input { get; set; } = new();
    public string ReturnUrl { get; private set; } = "/";

    public IActionResult OnGet(string? returnUrl = null)
    {
        ReturnUrl = EntityProfileSession.NormalizeReturnUrl(Url, returnUrl);
        return AccountWorkspace.Matches(HttpContext.Session) ? Page() : AccountWorkspace.Choose(this);
    }

    public async Task<IActionResult> OnPostAsync(string? returnUrl = null)
    {
        ReturnUrl = EntityProfileSession.NormalizeReturnUrl(Url, returnUrl);
        if (!AccountWorkspace.Matches(HttpContext.Session)) return AccountWorkspace.Choose(this);
        if (!ModelState.IsValid) return Page();

        var user = await users.FindByEmailAsync(Input.Email);
        if (user != null && !await users.IsEmailConfirmedAsync(user))
            await email.SendConfirmationAsync(this, user, ReturnUrl);
        return RedirectToPage("./RegisterConfirmation", new { returnUrl = ReturnUrl });
    }

    public sealed class EmailInput
    {
        [Required, EmailAddress]
        public string Email { get; set; } = string.Empty;
    }
}
