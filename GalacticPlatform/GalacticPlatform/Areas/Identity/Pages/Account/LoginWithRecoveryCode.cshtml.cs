using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ThePlatformCore.Services;

namespace ThePlatformCore.Areas.Identity.Pages.Account;

[AllowAnonymous]
public sealed class LoginWithRecoveryCodeModel(SignInManager<IdentityUser> signIn) : PageModel
{
    [BindProperty]
    public RecoveryInput Input { get; set; } = new();
    public string ReturnUrl { get; private set; } = "/";

    public async Task<IActionResult> OnGetAsync(string? returnUrl = null) =>
        await HasChallengeAsync(returnUrl) ? Page() : RedirectToPage("./Login", new { returnUrl = ReturnUrl });

    public async Task<IActionResult> OnPostAsync(string? returnUrl = null)
    {
        if (!await HasChallengeAsync(returnUrl)) return RedirectToPage("./Login", new { returnUrl = ReturnUrl });
        if (!ModelState.IsValid) return Page();

        var result = await signIn.TwoFactorRecoveryCodeSignInAsync(Input.Code.Replace(" ", string.Empty));
        if (result.Succeeded)
        {
            EntityProfileSession.ClearIdentity(HttpContext.Session);
            return RedirectToAction("ContinueSignIn", "Account", new { area = "", returnUrl = ReturnUrl });
        }
        if (result.IsLockedOut) return RedirectToPage("./Lockout");
        ModelState.AddModelError(string.Empty, "The recovery code is invalid or was already used.");
        return Page();
    }

    private async Task<bool> HasChallengeAsync(string? returnUrl)
    {
        ReturnUrl = EntityProfileSession.NormalizeReturnUrl(Url, returnUrl);
        return EntityProfileSession.HasWorkspace(HttpContext.Session) &&
            await signIn.GetTwoFactorAuthenticationUserAsync() != null;
    }

    public sealed class RecoveryInput
    {
        [Required, StringLength(50)]
        public string Code { get; set; } = string.Empty;
    }
}
