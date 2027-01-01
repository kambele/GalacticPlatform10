using System.Data;
using System.Data.SqlClient;
using BSAB_RegulatGen;
using Microsoft.AspNetCore.Mvc;
using ThePlatformCore.Services;
using ThePlatformCore.ViewModel;

namespace ThePlatformCore.Controllers;

public partial class ModuleController
{
    [HttpGet]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public IActionResult Search(string name, string? menu, bool launch = false, bool embedded = false)
    {
        var (model, error) = OpenSearchModule(name, menu);
        ViewData["LaunchSearch"] = launch || embedded;
        ViewData["EmbeddedSearch"] = embedded;
        return error ?? View(model);
    }

    [HttpGet]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public async Task<IActionResult> SearchCount(string name, CancellationToken cancellationToken)
    {
        var (model, error) = OpenSearchModule(name, null, refreshProfile: false);
        if (error != null) return error;

        try
        {
            return Json(new { count = await ModuleSearchRows.Count(model!, cancellationToken) });
        }
        catch (SqlException exception)
        {
            _logger.LogWarning("Could not count search rows for module {ModuleId}. SQL error {Number}.", model!.Module.id, exception.Number);
            return StatusCode(StatusCodes.Status503ServiceUnavailable);
        }
    }

    [HttpGet]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public IActionResult SearchFilters(string name, string? menu)
    {
        var (model, error) = OpenSearchModule(name, menu);
        return error ?? PartialView("_SearchFilters", model);
    }

    [HttpGet]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public IActionResult SearchCreate(string name, string? menu)
    {
        var (model, error) = OpenSearchModule(name, menu);
        if (error != null) return error;
        return model!.Module.module_pages.Any(item => item.page_type_id == 1)
            ? PartialView("_SearchCreate", model)
            : NotFound();
    }

    [HttpGet]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public async Task<IActionResult> SearchRows(string name, string? menu, int resultPage = 1, int pageSize = 10,
        string? q = null, string? field = null, string? sort = null, bool descending = false, CancellationToken cancellationToken = default)
    {
        var (model, error) = OpenSearchModule(name, menu);
        if (error != null) return error;
        if (resultPage < 1 || pageSize is not (10 or 25 or 50) || q?.Length > 100) return BadRequest();

        try
        {
            bool hasNext;
            (model!.DataTable, hasNext) = await ModuleSearchRows.Load(model, resultPage, pageSize,
                q?.Trim(), field, sort, descending, cancellationToken);
            ViewBag.ResultPage = resultPage;
            ViewBag.ResultPageSize = pageSize;
            ViewBag.HasNextResultPage = hasNext;
            return PartialView("_SearchRows", model);
        }
        catch (SqlException exception)
        {
            _logger.LogWarning("Could not load search rows for module {ModuleId}. SQL error {Number}.", model!.Module.id, exception.Number);
            return StatusCode(StatusCodes.Status503ServiceUnavailable);
        }
    }

    private (ModuleViewModel? Model, IActionResult? Error) OpenSearchModule(string? name, string? menu, bool refreshProfile = true)
    {
        var session = HttpContext.Session;
        if (!EntityProfileSession.HasWorkspace(session))
            return (null, RedirectToPage("/Account/Login", new { area = "Identity", returnUrl = Url.Action(nameof(Search), new { name, menu }) }));
        if (string.IsNullOrWhiteSpace(name)) return (null, NotFound());

        var database = new BSABEntities(session.GetString("ConnectionString"));
        Response.RegisterForDispose(database);
        var user = EntityProfileSession.FindUser(database, User.Identity?.Name);
        var profile = user == null ? null : EntityProfileSession.FindCurrent(database, user, session);
        if (profile?.UserProfile.profile_completed != true)
            return (null, RedirectToAction("ContinueSignIn", "Account", new { returnUrl = Url.Action(nameof(Search), new { name, menu }) }));

        var module = database.modules.FirstOrDefault(item => item.slug == name && !item.is_deleted);
        if (module == null) return (null, NotFound());

        BSABEntities? system = null;
        if (module.module_type_id == 1)
        {
            system = new BSABEntities();
            Response.RegisterForDispose(system);
            module = system.modules.FirstOrDefault(item => item.slug == name && !item.is_deleted);
            if (module == null) return (null, NotFound());
        }
        var page = module.module_pages.FirstOrDefault(item => item.page_type_id == 4);
        if (page == null || ModuleTextFilter.QuoteTable(module.database_table) == null) return (null, NotFound());

        if (refreshProfile) EntityProfileSession.Select(session, profile);
        var values = refreshProfile ? EntityProfileSession.Read(session) : EntityProfileSession.Read(session, profile);
        if (!Helper.IsInRole(values, page)) return (null, Forbid());

        system_menus? selectedMenu = null;
        if (!string.IsNullOrWhiteSpace(menu))
        {
            if (!Guid.TryParse(menu, out var menuId)) return (null, NotFound());
            selectedMenu = database.system_menus.FirstOrDefault(item => item.id == menuId);
            if (selectedMenu == null) return (null, NotFound());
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
            ReturnUrl = Url.Action(nameof(Search), new { name, menu, page = page.name })
        }, null);
    }
}
