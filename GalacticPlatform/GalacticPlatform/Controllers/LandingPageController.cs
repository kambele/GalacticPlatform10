using BSAB_RegulatGen;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ThePlatformCore.Services;
using ThePlatformCore.ViewModel;

namespace ThePlatformCore.Controllers;

[Authorize]
public class LandingPageController : Controller
{
    private const string ComponentSessionKey = "CURRENT_USER_MODULE_ID";

    [HttpGet]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public IActionResult Index(string? q, long? componentId)
    {
        var session = HttpContext.Session;
        var destination = Request.PathBase + Request.Path + Request.QueryString;
        if (!EntityProfileSession.HasWorkspace(session))
            return RedirectToPage("/Account/Login", new { area = "Identity", returnUrl = destination });

        using var database = new BSABEntities(session.GetString("ConnectionString"));
        var user = EntityProfileSession.FindUser(database, User.Identity?.Name);
        var profile = user == null ? null : EntityProfileSession.FindCurrent(database, user, session);
        if (profile == null || profile.UserProfile.profile_completed != true)
            return RedirectToAction("ContinueSignIn", "Account", new { returnUrl = destination });

        EntityProfileSession.Select(session, profile);

        var search = q?.Trim() ?? string.Empty;
        if (search.Length > 100) search = search[..100];
        var catalogue = LoadCatalogue(database, search, componentId ??
            (long.TryParse(session.GetString(ComponentSessionKey), out var component) ? component : 0));
        if (Request.Headers["X-Landing-Workspace"] == "catalogue")
            return PartialView("_Catalogue", catalogue);

        var workspace = session.GetString("WorkspaceDisplayName") ?? session.GetString("SYSTEM_SETTING_APPLICATION_NAME");
        var entity = profile.Entity;
        var name = string.Join(" ", new[] { profile.User.first_name, profile.User.last_name }
            .Where(part => !string.IsNullOrWhiteSpace(part)).Select(part => part!.Trim()));
        return View(new LandingWorkspace(
            string.IsNullOrWhiteSpace(workspace) ? "GalacticPlatform" : workspace,
            name.Length > 0 ? name : profile.User.username ?? "Account",
            entity.entity_name ?? entity.registered_name ?? entity.email_address ?? "Selected profile",
            profile.User.is_admin == true, catalogue));
    }

    private static LandingCatalogue LoadCatalogue(BSABEntities database, string search, long selectedArea)
    {
        var components = database.system_components.Where(item => !item.is_deleted)
            .OrderBy(item => item.sort_order).ThenBy(item => item.name).ThenBy(item => item.id)
            .Select(item => new { item.id, item.name, item.icon }).ToList();
        var modules = database.modules.Where(module => !module.is_deleted && module.system_component.HasValue &&
                module.module_types.module_type_name == "Functional Module" && module.slug != null && module.slug != "")
            .OrderBy(module => module.sort_order).ThenBy(module => module.name).ThenBy(module => module.id)
            .Select(module => new { module.system_component, module.name, module.slug, module.icon })
            .ToList()
            .ToLookup(module => module.system_component!.Value);

        var areas = new List<LandingArea>();
        foreach (var component in components)
        {
            var label = string.IsNullOrWhiteSpace(component.name) ? "Unnamed area" : component.name;
            var launches = modules[component.id].Where(module => !string.IsNullOrWhiteSpace(module.slug))
                .Select(module => new LandingModule(string.IsNullOrWhiteSpace(module.name) ? module.slug : module.name,
                    module.slug, IconClass(module.icon, "ph-cube")))
                .ToList();
            if (launches.Count == 0 && component.id != selectedArea) continue;

            var matches = search.Length == 0 || label.Contains(search, StringComparison.OrdinalIgnoreCase)
                ? launches
                : launches.Where(module => module.Name.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                    module.Slug.Contains(search, StringComparison.OrdinalIgnoreCase)).ToList();
            areas.Add(new LandingArea(component.id, label, IconClass(component.icon, "ph-squares-four"), launches.Count, matches));
        }
        if (!areas.Any(item => item.Id == selectedArea)) selectedArea = 0;
        return new LandingCatalogue(search, selectedArea, areas);
    }

    private static string IconClass(string? value, string fallback)
    {
        var icon = value?.Trim();
        if (string.IsNullOrEmpty(icon) || icon.Any(character => !char.IsAsciiLetterOrDigit(character) && character is not ('-' or '_')))
            return fallback;
        if (icon.StartsWith("ph-", StringComparison.Ordinal) || icon.StartsWith("icon-", StringComparison.Ordinal)) return icon;
        if (icon.StartsWith("fa-", StringComparison.Ordinal)) return "fas " + icon;
        return icon.StartsWith("mi-", StringComparison.Ordinal) ? "mi " + icon : fallback;
    }
}
