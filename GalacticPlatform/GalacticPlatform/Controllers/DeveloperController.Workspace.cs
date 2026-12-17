using System.Data;
using Microsoft.AspNetCore.Mvc;
using ThePlatformCore.ViewModel;

namespace ThePlatformCore.Controllers;

public sealed partial class DeveloperController
{
    private const int CataloguePageSize = 15;

    [HttpGet("Workspace/Catalogue")]
    public IActionResult Catalogue(string? q, int p = 1, string? status = null)
    {
        if (!Licensed) return Forbid();
        var search = AdministrationController.Search(q);
        var modules = Database.modules.Where(module => !module.is_deleted);
        if (status == "active") modules = modules.Where(module => module.is_active);
        if (status == "inactive") modules = modules.Where(module => !module.is_active);
        if (search.Length > 0)
            modules = modules.Where(module => module.name.Contains(search) || module.slug.Contains(search));
        var total = modules.Count();
        var last = Math.Max(1, (total - 1) / CataloguePageSize + 1);
        var page = Math.Clamp(p, 1, last);
        var results = modules.OrderBy(module => module.name).ThenBy(module => module.id)
            .Skip((page - 1) * CataloguePageSize).Take(CataloguePageSize)
            .Select(module => new { module.id, module.name, module.slug, module.is_active }).ToList()
            .Select(module => new ModuleDeveloperCatalogueRow(module.id, module.name, module.slug, module.is_active)).ToList();
        return PartialView("~/Views/Module/_DeveloperCatalogue.cshtml", new ModuleDeveloperCatalogue(results, page, last, total));
    }

    [HttpGet("{id:guid}/Workspace")]
    public IActionResult WorkspacePanel(Guid id, string? tab, Guid? pageId)
    {
        if (!Licensed) return Forbid();
        var module = Find(id);
        if (module == null) return NotFound();
        var activeTab = tab?.ToLowerInvariant() switch
        {
            "fields" => "fields", "pages" => "pages", "layout" => "layout", "permissions" => "permissions", _ => "overview"
        };
        var model = new DeveloperModuleInput { Id = id, Tab = activeTab };
        if (activeTab == "fields") model.Fields = LoadFields(id);
        if (activeTab is "pages" or "layout" or "permissions") model.Pages = LoadPages(id);
        if (activeTab == "layout")
        {
            model.SelectedPage = pageId.HasValue ? model.Pages.FirstOrDefault(page => page.Id == pageId) : model.Pages.FirstOrDefault();
            if (pageId.HasValue && model.SelectedPage == null) return NotFound();
            if (model.SelectedPage != null) model.Layout = GetLayout(model.SelectedPage.Id);
        }

        var classic = activeTab == "overview" &&
            Database.modules.Any(item => !item.is_deleted && item.database_table == "modules" &&
                item.module_pages.Any(page => page.page_type_id == 1));
        var component = activeTab == "overview" && module.system_component.HasValue
            ? Database.system_components.Where(item => item.id == module.system_component && !item.is_deleted)
                .Select(item => item.name).FirstOrDefault()
            : null;
        var fieldCount = activeTab == "overview" ? Database.module_items.Count(item => item.module_id == id && !item.is_deleted) : 0;
        var pageCount = activeTab == "overview" ? Database.module_pages.Count(page => page.module_id == id) : 0;
        return PartialView("~/Views/Module/_DeveloperPanel.cshtml", new ModuleDeveloperPanel(id, module.name, module.database_table,
            module.description, module.is_active, activeTab, activeTab == "overview" ? module.module_types?.module_type_name : null,
            component, model, classic, fieldCount, pageCount));
    }

    [HttpPost("{id:guid}/Workspace/Fields/Sort")]
    public async Task<IActionResult> SortFields(Guid id, [FromBody] ModuleDeveloperOrder? request)
    {
        if (!Licensed) return Forbid();
        using var transaction = Database.Database.BeginTransaction(IsolationLevel.Serializable);
        if (Find(id) == null) return NotFound();
        var fields = Database.module_items.Where(item => item.module_id == id && !item.is_deleted)
            .OrderBy(item => item.sort_order).ThenBy(item => item.name).ThenBy(item => item.id).ToList();
        if (!IsCurrentOrder(request, fields.Select(field => field.id))) return OrderConflict();
        var byId = fields.ToDictionary(field => field.id);
        for (var i = 0; i < request!.Order!.Length; i++) byId[request.Order[i]].sort_order = i + 1;
        await Database.SaveChangesAsync();
        transaction.Commit();
        return Json(new { message = "Field order saved." });
    }

    [HttpPost("{id:guid}/Workspace/Pages/{pageId:guid}/Sort")]
    public async Task<IActionResult> SortLayout(Guid id, Guid pageId, [FromBody] ModuleDeveloperOrder? request)
    {
        if (!Licensed) return Forbid();
        using var transaction = Database.Database.BeginTransaction(IsolationLevel.Serializable);
        if (FindPage(id, pageId) == null) return NotFound();
        var controls = Database.module_page_items.Where(item => item.module_page_id == pageId && !item.is_deleted && item.is_show)
            .OrderBy(item => item.row).ThenBy(item => item.col).ThenBy(item => item.id).ToList();
        if (!IsCurrentOrder(request, controls.Select(control => control.id))) return OrderConflict();
        var slots = controls.Select(control => (control.row, control.col, control.rowspan, control.colspan)).ToArray();
        if (slots.Select(slot => (slot.row ?? 1, slot.col ?? 1)).Distinct().Count() != slots.Length)
            return Conflict(new { message = "Some controls share a grid position. Give each control a distinct row and column before sorting." });
        var byId = controls.ToDictionary(control => control.id);
        for (var i = 0; i < request!.Order!.Length; i++)
        {
            var control = byId[request.Order[i]];
            (control.row, control.col, control.rowspan, control.colspan) = slots[i];
        }
        await Database.SaveChangesAsync();
        transaction.Commit();
        return Json(new { message = "Page control order saved." });
    }

    private static bool IsCurrentOrder(ModuleDeveloperOrder? request, IEnumerable<Guid> current)
    {
        if (request?.Previous == null || request.Order == null || request.Order.Length != request.Previous.Length) return false;
        var submitted = request.Order.ToHashSet();
        return submitted.Count == request.Order.Length && submitted.SetEquals(request.Previous) && current.SequenceEqual(request.Previous);
    }

    private IActionResult OrderConflict() => Conflict(new { message = "The list changed before the order could be saved. Reload the panel and try again." });
}
