using BSAB_RegulatGen;
using Microsoft.AspNetCore.Mvc;
using ThePlatformCore.ViewModel;

namespace ThePlatformCore.Services;

internal static class ModuleSearchAccess
{
    internal static async Task<LandingRecordPreview?> Preview(ModuleViewModel model, string recordId, CancellationToken cancellationToken)
    {
        var row = await ModuleSearchRows.Find(model, recordId, null, cancellationToken);
        if (row == null) return null;

        var display = model.Module.module_pages.Where(page => page.page_type_id == 3)
            .OrderBy(page => page.id).FirstOrDefault(page => Helper.IsInRole(model.Session, page));
        if (!string.IsNullOrWhiteSpace(display?.where_query) && display.where_query != model.Page.where_query &&
            await ModuleSearchRows.Find(model, recordId, display.where_query, cancellationToken) == null)
            display = null;
        return new LandingRecordPreview(model, display, row, recordId);
    }

    internal static (ModuleViewModel? Model, IActionResult? Error) Open(Controller controller, string? name, string? menu, bool refreshProfile = true, Guid? id = null)
    {
        var session = controller.HttpContext.Session;
        if (!EntityProfileSession.HasWorkspace(session))
            return (null, new RedirectToPageResult("/Account/Login", new { area = "Identity", returnUrl = controller.Url.Action("Search", "Module", new { name, menu }) }));
        if (id == null && string.IsNullOrWhiteSpace(name)) return (null, new NotFoundResult());

        var database = new BSABEntities(session.GetString("ConnectionString"));
        controller.Response.RegisterForDispose(database);
        var user = EntityProfileSession.FindUser(database, controller.User.Identity?.Name);
        var profile = user == null ? null : EntityProfileSession.FindCurrent(database, user, session);
        if (profile?.UserProfile.profile_completed != true)
            return (null, new RedirectToActionResult("ContinueSignIn", "Account", new { returnUrl = controller.Url.Action("Search", "Module", new { name, menu }) }));

        var module = database.modules.FirstOrDefault(item => !item.is_deleted && (id.HasValue ? item.id == id : item.slug == name));
        if (module == null) return (null, new NotFoundResult());

        BSABEntities? system = null;
        if (module.module_type_id == 1)
        {
            system = new BSABEntities();
            controller.Response.RegisterForDispose(system);
            module = system.modules.FirstOrDefault(item => !item.is_deleted && (id.HasValue ? item.id == id : item.slug == name));
            if (module == null) return (null, new NotFoundResult());
        }
        var page = module.module_pages.FirstOrDefault(item => item.page_type_id == 4);
        if (page == null || ModuleTextFilter.QuoteTable(module.database_table) == null) return (null, new NotFoundResult());

        if (refreshProfile) EntityProfileSession.Select(session, profile);
        var values = refreshProfile ? EntityProfileSession.Read(session) : EntityProfileSession.Read(session, profile);
        if (!Helper.IsInRole(values, page)) return (null, new ForbidResult());

        system_menus? selectedMenu = null;
        if (!string.IsNullOrWhiteSpace(menu))
        {
            if (!Guid.TryParse(menu, out var menuId)) return (null, new NotFoundResult());
            selectedMenu = database.system_menus.FirstOrDefault(item => item.id == menuId);
            if (selectedMenu == null) return (null, new NotFoundResult());
        }

        module.data_source = session.GetString("ConnectionStringIdentity");
        return (new ModuleViewModel
        {
            Db = database,
            SystemDb = system,
            Module = module,
            Page = page,
            Menu = selectedMenu,
            Session = values,
            AppUser = profile.User,
            Entity = profile.Entity,
            User_Profiles = profile.UserProfile,
            Form = new Dictionary<string, string>(),
            Title = page.name + " - " + module.name,
            ReturnUrl = controller.Url.Action("Search", "Module", new { name = module.slug, menu, page = page.name })
        }, null);
    }
}
