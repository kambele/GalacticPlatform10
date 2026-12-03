// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
using BSAB_RegulatGen;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ThePlatformCore.Services;

namespace ThePlatformCore.Areas.Identity.Pages.Account;

[Authorize]
public class CompleteSetupModel : PageModel
{
    public long? Logo { get; private set; }
    public string EntityForm { get; private set; } = string.Empty;

    public IActionResult OnGet(string? returnUrl = null)
    {
        var session = HttpContext.Session;
        var destination = EntityProfileSession.NormalizeReturnUrl(Url, returnUrl ?? session.GetString("ReturnUrl"));
        if (!EntityProfileSession.HasWorkspace(session))
            return RedirectToPage("./Login", new { returnUrl = destination });

        using var db = new BSABEntities(session.GetString("ConnectionString"));
        var user = EntityProfileSession.FindUser(db, User.Identity?.Name);
        var selected = user == null ? null : EntityProfileSession.FindCurrent(db, user, session);
        if (selected == null)
            return RedirectToAction("ContinueSignIn", "Account", new { area = "", returnUrl = destination });

        EntityProfileSession.Select(session, selected);
        if (selected.UserProfile.profile_completed == true) return LocalRedirect(destination);

        var sessions = EntityProfileSession.Read(session);
        var module = db.modules.FirstOrDefault(item => item.slug == "entities");
        var pageName = string.Equals(selected.Entity.profile_type, "Company", StringComparison.OrdinalIgnoreCase)
            ? EntityProfileSession.CompanySetupPage : EntityProfileSession.IndividualSetupPage;
        var setupPage = module?.module_pages.FirstOrDefault(page => page.name == pageName && page.page_type_id == 2);
        if (module == null || setupPage == null)
            return StatusCode(StatusCodes.Status503ServiceUnavailable, "The entity profile setup form is not configured. Contact your administrator.");

        module.data_source = Helper.GetDataSessionConnectionString(sessions);
        var row = DatabaseHelp.GetQueryDataRow("SELECT * FROM entities WHERE id = " + selected.Entity.id, module.data_source, sessions);
        if (row == null) return NotFound();

        Logo = db.system_setting.FirstOrDefault()?.logo;
        var next = Url.Action("ContinueSignIn", "Account", new { area = "", returnUrl = destination });
        EntityForm = BuilderHelper.Form2html(setupPage, "Entity_" + selected.Entity.id, next, null, sessions, row,
            null, null, false, null, null, false, false, Url.Content("~/PostAjax/"), "", true, false, false, false);
        return Page();
    }
}
