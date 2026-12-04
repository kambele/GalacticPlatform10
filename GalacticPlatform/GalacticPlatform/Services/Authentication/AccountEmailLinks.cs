using System.Text;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.WebUtilities;

namespace ThePlatformCore.Services.Authentication;

public sealed class AccountEmailLinks(
    UserManager<IdentityUser> users,
    IEmailSender sender,
    ILogger<AccountEmailLinks> logger)
{
    public async Task SendConfirmationAsync(PageModel page, IdentityUser user, string returnUrl)
    {
        var code = await users.GenerateEmailConfirmationTokenAsync(user);
        var url = Link(page, "./ConfirmEmail", new { userId = user.Id, code = Encode(code), app = Application(page), returnUrl });
        await SendAsync(user, "Confirm your email", "Confirm email address", url);
    }

    public async Task SendPasswordResetAsync(PageModel page, IdentityUser user, string returnUrl)
    {
        var code = await users.GeneratePasswordResetTokenAsync(user);
        var url = Link(page, "./ResetPassword", new { code = Encode(code), app = Application(page), returnUrl });
        await SendAsync(user, "Reset your password", "Reset password", url);
    }

    private async Task SendAsync(IdentityUser user, string subject, string label, string? url)
    {
        if (url == null || string.IsNullOrWhiteSpace(user.Email)) return;
        try
        {
            await sender.SendEmailAsync(user.Email, subject, $"<p><a href=\"{HtmlEncoder.Default.Encode(url)}\">{label}</a></p>");
        }
        catch (Exception exception)
        {
            logger.LogWarning(exception, "Account email delivery failed for user {UserId}.", user.Id);
        }
    }

    private static string? Link(PageModel page, string name, object values) =>
        page.Url.Page(name, pageHandler: null, values, protocol: page.Request.Scheme);

    private static string? Application(PageModel page) => page.HttpContext.Session.GetString("System");

    private static string Encode(string value) => WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(value));
}
