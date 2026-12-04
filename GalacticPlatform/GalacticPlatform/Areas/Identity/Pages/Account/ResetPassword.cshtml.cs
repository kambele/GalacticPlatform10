using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ThePlatformCore.Services;
using ThePlatformCore.Services.Authentication;

namespace ThePlatformCore.Areas.Identity.Pages.Account;

[AllowAnonymous]
public sealed class ResetPasswordModel(UserManager<IdentityUser> users) : PageModel
{
    [BindProperty]
    public ResetInput Input { get; set; } = new();
    public bool LinkValid { get; private set; }
    public string? Application { get; private set; }
    public string ReturnUrl { get; private set; } = "/";

    public IActionResult OnGet(string? code, string? app, string? returnUrl = null)
    {
        ReturnUrl = EntityProfileSession.NormalizeReturnUrl(Url, returnUrl);
        Application = app;
        LinkValid = AccountWorkspace.TryDecodeToken(code, out _);
        if (!LinkValid) return Page();
        if (!AccountWorkspace.Matches(HttpContext.Session, app)) return AccountWorkspace.Choose(this);
        Input.Code = code!;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(string? app, string? returnUrl = null)
    {
        ReturnUrl = EntityProfileSession.NormalizeReturnUrl(Url, returnUrl);
        Application = app;
        LinkValid = AccountWorkspace.TryDecodeToken(Input.Code, out var token);
        if (!LinkValid) return Page();
        if (!AccountWorkspace.Matches(HttpContext.Session, app))
        {
            var restart = Url.Page("./ResetPassword", new { code = Input.Code, app, returnUrl = ReturnUrl });
            return AccountWorkspace.Choose(this, restart);
        }
        if (!ModelState.IsValid) return Page();

        var user = await users.FindByEmailAsync(Input.Email);
        if (user == null) return RedirectToPage("./ResetPasswordConfirmation", new { returnUrl = ReturnUrl });
        var result = await users.ResetPasswordAsync(user, token, Input.Password);
        if (result.Succeeded) return RedirectToPage("./ResetPasswordConfirmation", new { returnUrl = ReturnUrl });
        foreach (var error in result.Errors) ModelState.AddModelError(string.Empty, error.Description);
        return Page();
    }

    public sealed class ResetInput
    {
        [Required, EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required, DataType(DataType.Password), StringLength(100, MinimumLength = 6)]
        public string Password { get; set; } = string.Empty;

        [Required, DataType(DataType.Password), Display(Name = "Confirm password"), Compare(nameof(Password))]
        public string ConfirmPassword { get; set; } = string.Empty;

        [Required]
        public string Code { get; set; } = string.Empty;
    }
}
