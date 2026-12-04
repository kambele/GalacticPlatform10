using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ThePlatformCore.Services;

namespace ThePlatformCore.Areas.Identity.Pages.Account;

[AllowAnonymous]
public sealed class RegisterConfirmationModel : PageModel
{
    public string ReturnUrl { get; private set; } = "/";
    public void OnGet(string? returnUrl = null) => ReturnUrl = EntityProfileSession.NormalizeReturnUrl(Url, returnUrl);
}
