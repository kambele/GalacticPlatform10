using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.WebUtilities;

namespace ThePlatformCore.Services.Authentication;

internal static class AccountWorkspace
{
    internal static bool Matches(ISession session, string? application = null) =>
        EntityProfileSession.HasWorkspace(session) &&
        (string.IsNullOrEmpty(application) || string.Equals(session.GetString("System"), application, StringComparison.OrdinalIgnoreCase));

    internal static IActionResult Choose(PageModel page, string? destination = null)
    {
        destination ??= page.Request.PathBase + page.Request.Path + page.Request.QueryString;
        return page.RedirectToPage("./SelectApp", new { returnUrl = destination });
    }

    internal static bool IsAccountContinuation(IUrlHelper url, string? destination)
    {
        if (!url.IsLocalUrl(destination)) return false;
        var path = destination!.Split('?', '#')[0].TrimEnd('/');
        var prefix = url.Content("~/Identity/Account/");
        if (prefix == null || !path.StartsWith(prefix, StringComparison.OrdinalIgnoreCase)) return false;
        return path[prefix.Length..].ToUpperInvariant() is
            "REGISTER" or "FORGOTPASSWORD" or "RESETPASSWORD" or "CONFIRMEMAIL" or "RESENDEMAILCONFIRMATION";
    }

    internal static string? ApplicationIn(string destination)
    {
        var queryStart = destination.IndexOf('?');
        if (queryStart < 0) return null;
        return QueryHelpers.ParseQuery(destination[queryStart..])["app"].FirstOrDefault();
    }

    internal static bool TryDecodeToken(string? encoded, out string token)
    {
        token = string.Empty;
        if (string.IsNullOrWhiteSpace(encoded)) return false;
        try
        {
            token = System.Text.Encoding.UTF8.GetString(WebEncoders.Base64UrlDecode(encoded));
            return token.Length > 0;
        }
        catch (FormatException)
        {
            return false;
        }
    }
}
