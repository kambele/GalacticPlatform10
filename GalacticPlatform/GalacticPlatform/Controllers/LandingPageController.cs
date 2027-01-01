using BSAB_RegulatGen;
using System.Data.SqlClient;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ThePlatformCore.Services;
using ThePlatformCore.Services.Licensing;
using ThePlatformCore.ViewModel;

namespace ThePlatformCore.Controllers;

[Authorize]
public class LandingPageController(ILogger<LandingPageController> logger) : Controller
{
    private const string ComponentSessionKey = "CURRENT_USER_MODULE_ID";

    [HttpGet]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public async Task<IActionResult> Index(string? q, long? componentId, Guid? afterModule, string? afterRecord, [FromQuery] WorkflowQueueQuery work,
        CancellationToken cancellationToken)
    {
        var session = HttpContext.Session;
        var destination = Request.PathBase + Request.Path + Request.QueryString;
        if (!EntityProfileSession.HasWorkspace(session))
            return RedirectToPage("/Account/Login", new { area = "Identity", returnUrl = destination });

        using var database = new BSABEntities(session.GetString("ConnectionString"));
        var profile = CurrentProfile(database);
        if (profile == null || profile.UserProfile.profile_completed != true)
            return RedirectToAction("ContinueSignIn", "Account", new { returnUrl = destination });

        EntityProfileSession.Select(session, profile);

        var showQueue = work.WorkItems is "mine" or "all";
        WorkflowQueuePanel? queue = null;
        if (showQueue)
        {
            if (!session.HasLicensedFeature(LicenseFeatureCatalog.Workflows)) return Forbid();
            queue = await WorkflowQueueData.Open(database, EntityProfileSession.Read(session, profile), profile.User.id,
                WorkflowQueueData.Filter(work, work.WorkItems == "mine"), embedded: true, logger, cancellationToken);
            if (queue == null) return Forbid();
        }

        var search = showQueue ? "" : SearchTerm(q);
        LandingRecordResults? results = null;
        if (search.Length > 0)
        {
            if (afterModule.HasValue != (afterRecord != null) || afterRecord != null && !LandingRecordSearch.IsRecordId(afterRecord))
                return BadRequest();
            try
            {
                results = await LandingRecordSearch.Find(database, EntityProfileSession.Read(session), search, afterModule,
                    afterRecord, logger, cancellationToken);
            }
            catch (SqlException exception)
            {
                logger.LogWarning("Landing record search could not connect. SQL error {Number}.", exception.Number);
                results = new([], false, true);
            }
        }

        var selectedArea = results != null || showQueue ? 0 : componentId ??
            (long.TryParse(session.GetString(ComponentSessionKey), out var component) ? component : 0);
        var catalogue = LoadCatalogue(database, search, selectedArea, results) with { WorkQueue = queue };
        ViewData["LandingContinuation"] = afterModule.HasValue;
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

    [HttpGet]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public async Task<IActionResult> Suggestions(string? q, CancellationToken cancellationToken)
    {
        var session = HttpContext.Session;
        if (!EntityProfileSession.HasWorkspace(session)) return Unauthorized();

        using var database = new BSABEntities(session.GetString("ConnectionString"));
        var profile = CurrentProfile(database);
        if (profile?.UserProfile.profile_completed != true) return Forbid();

        var term = SearchTerm(q);
        if (term.Length < 2) return Json(new { matches = Array.Empty<object>(), hasNext = false, incomplete = false });

        try
        {
            var results = await LandingRecordSearch.Find(database, EntityProfileSession.Read(session, profile),
                term, null, null, logger, cancellationToken, pageSize: 6);
            var matches = results.Matches.Select(match => new
            {
                match.Label,
                match.Module,
                Match = match.Fields.FirstOrDefault(),
                PreviewUrl = Url.Action(nameof(Record), new { moduleId = match.ModuleId, data = match.RecordId }),
                DetailsUrl = Url.Action("Details", "Module") +
                    QueryString.Create("id", Helper.Getbase64Url(match.ModuleId.ToString(), match.RecordId))
            }).ToArray();
            return Json(new { matches, results.HasNext, results.Incomplete });
        }
        catch (SqlException exception)
        {
            logger.LogWarning("Landing autocomplete could not connect. SQL error {Number}.", exception.Number);
            return StatusCode(StatusCodes.Status503ServiceUnavailable);
        }
    }

    [HttpGet]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public async Task<IActionResult> Record(Guid moduleId, string? data, CancellationToken cancellationToken)
    {
        if (!LandingRecordSearch.IsRecordId(data) || moduleId == Guid.Empty) return BadRequest();
        var (model, error) = ModuleSearchAccess.Open(this, null, null, refreshProfile: false, id: moduleId);
        if (error != null) return error;
        if (!LandingRecordSearch.Modules(model!.Db).Any(module => module.id == moduleId)) return NotFound();

        try
        {
            var preview = await ModuleSearchAccess.Preview(model, data!, cancellationToken);
            if (preview == null) return NotFound();
            ViewData["Title"] = model.Module.name;
            ViewData["HidePlatformPageHeading"] = true;
            return View(preview);
        }
        catch (SqlException exception)
        {
            logger.LogWarning("Landing preview for module {ModuleId} could not load. SQL error {Number}.", moduleId, exception.Number);
            return StatusCode(StatusCodes.Status503ServiceUnavailable);
        }
    }

    private Profile? CurrentProfile(BSABEntities database)
    {
        var user = EntityProfileSession.FindUser(database, User.Identity?.Name);
        return user == null ? null : EntityProfileSession.FindCurrent(database, user, HttpContext.Session);
    }

    private static string SearchTerm(string? query)
    {
        var term = query?.Trim() ?? string.Empty;
        return term.Length <= 100 ? term : term[..100];
    }

    private static LandingCatalogue LoadCatalogue(BSABEntities database, string search, long selectedArea, LandingRecordResults? results)
    {
        var components = database.system_components.Where(item => !item.is_deleted)
            .OrderBy(item => item.sort_order).ThenBy(item => item.name).ThenBy(item => item.id)
            .Select(item => new { item.id, item.name, item.icon }).ToList();
        var modules = LandingRecordSearch.Modules(database)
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

            areas.Add(new LandingArea(component.id, label, IconClass(component.icon, "ph-squares-four"), launches));
        }
        if (!areas.Any(item => item.Id == selectedArea)) selectedArea = 0;
        return new LandingCatalogue(search, selectedArea, areas, results);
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
