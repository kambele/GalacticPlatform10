using System.Data;
using BSAB_RegulatGen;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using ThePlatformCore.Services;
using ThePlatformCore.Services.Licensing;
using ThePlatformCore.ViewModel;

namespace ThePlatformCore.Controllers;

[Authorize, ServiceFilter(typeof(AdministrationAccess)), AutoValidateAntiforgeryToken]
[Route("Developer")]
public sealed partial class DeveloperController(AdministrationAccess access) : Controller
{
    private BSABEntities Database => access.Database;
    private bool Licensed => HttpContext.Session.HasLicensedFeature(LicenseFeatureCatalog.Developer);
    private bool DrawerRequest => Request.Headers["X-Module-Developer"] == "drawer";

    [HttpGet("")]
    public IActionResult Index(string? q, long? typeId, string? status, int p = 1, string? display = null,
        Guid? id = null, string? tab = null, Guid? pageId = null)
    {
        if (!Licensed) return Forbid();
        if (id.HasValue) return RedirectToAction(nameof(Edit), new { id, tab, pageId });
        var search = AdministrationController.Search(q);
        var filter = status is "active" or "inactive" ? status : "";
        var allModules = Database.modules.Where(item => !item.is_deleted);
        var metrics = new DeveloperMetrics(allModules.Count(), allModules.Count(item => item.is_active),
            Database.module_items.Count(item => !item.is_deleted && allModules.Any(module => module.id == item.module_id)),
            Database.module_pages.Count(item => allModules.Any(module => module.id == item.module_id)));
        var moduleTypes = allModules.GroupBy(item => item.module_types.module_type_name)
            .Select(group => new { Label = group.Key, Count = group.Count() }).ToList();
        WorkspaceChart[] charts =
        [
            WorkspaceChart.Breakdown("Modules by type", "All module definitions in this application", "Modules",
                moduleTypes.Select(type => (type.Label, type.Count))),
            WorkspaceChart.ModuleStatus(metrics.Active, Math.Max(0, metrics.Modules - metrics.Active))
        ];
        var modules = allModules;
        if (search.Length > 0)
            modules = modules.Where(item => item.name.Contains(search) || item.slug.Contains(search) || item.database_table.Contains(search));
        if (typeId.HasValue) modules = modules.Where(item => item.module_type_id == typeId);
        if (filter == "active") modules = modules.Where(item => item.is_active);
        if (filter == "inactive") modules = modules.Where(item => !item.is_active);
        var total = modules.Count();
        var page = AdministrationController.PageWithin(p, total);
        var rows = modules.OrderBy(item => item.name).ThenBy(item => item.id)
            .Skip((page - 1) * AdministrationDirectory.PageSize).Take(AdministrationDirectory.PageSize)
            .Select(item => new
            {
                item.id, item.name, item.slug, item.database_table, item.is_active,
                Type = item.module_types.module_type_name,
                Component = Database.system_components.Where(component => component.id == item.system_component && !component.is_deleted)
                    .Select(component => component.name).FirstOrDefault(),
                Fields = item.module_items.Count(field => !field.is_deleted),
                Pages = item.module_pages.Count
            }).ToList().Select(item => new DeveloperModuleRow(item.id, item.name, item.slug, item.Type,
                item.database_table, item.is_active, item.Fields, item.Pages, item.Component)).ToList();
        return View(new DeveloperDirectory(search, typeId, filter, display == "table" ? "table" : "cards",
            page, total, ModuleTypes(), rows, metrics, charts));
    }

    [HttpGet("{id:guid}", Order = -1), HttpGet("New")]
    public IActionResult Edit([FromRoute] Guid? id, string? tab, Guid? pageId)
    {
        if (!Licensed) return Forbid();
        var model = new DeveloperModuleInput();
        if (id.HasValue)
        {
            var module = Find(id.Value);
            if (module == null) return NotFound();
            model = new()
            {
                Id = module.id, Name = module.name, Slug = module.slug, Table = module.database_table,
                Description = module.description, TypeId = module.module_type_id, ComponentId = module.system_component,
                Active = module.is_active, Show = module.is_show
            };
            model.Tab = tab?.ToLowerInvariant() switch
            {
                "fields" => "fields", "pages" => "pages", "layout" => "layout", "permissions" => "permissions", _ => "overview"
            };
        }

        LoadEditor(model);
        if (model.Tab == "layout")
        {
            model.SelectedPage = pageId.HasValue ? model.Pages.FirstOrDefault(page => page.Id == pageId) : model.Pages.FirstOrDefault();
            if (pageId.HasValue && model.SelectedPage == null) return NotFound();
            if (model.SelectedPage != null) model.Layout = GetLayout(model.SelectedPage.Id);
        }
        return View(model);
    }

    [HttpPost("{id:guid}", Order = -1), HttpPost("New")]
    public async Task<IActionResult> Edit([FromRoute] Guid? id, DeveloperModuleInput model)
    {
        if (!Licensed) return Forbid();
        model.Id = id;
        using var transaction = Database.Database.BeginTransaction(IsolationLevel.Serializable);
        var module = id.HasValue ? Find(id.Value) : null;
        if (id.HasValue && module == null) return NotFound();
        if (module != null)
        {
            model.Slug = module.slug;
            model.Table = module.database_table;
            ModelState.Remove(nameof(model.Slug));
            ModelState.Remove(nameof(model.Table));
        }
        else if (ModelState.IsValid && Database.modules.Any(item => !item.is_deleted && item.slug == model.Slug))
        {
            ModelState.AddModelError(nameof(model.Slug), "A module already uses this slug.");
        }
        if (!model.TypeId.HasValue || !Database.module_types.Any(item => item.id == model.TypeId))
            ModelState.AddModelError(nameof(model.TypeId), "Select an available module type.");
        if (model.ComponentId.HasValue && !Database.system_components.Any(item => item.id == model.ComponentId && !item.is_deleted))
            ModelState.AddModelError(nameof(model.ComponentId), "Select an available component.");
        if (!ModelState.IsValid)
        {
            LoadEditor(model);
            return View(model);
        }

        if (module == null)
        {
            module = new module
            {
                id = Guid.NewGuid(), slug = model.Slug.Trim(), database_table = model.Table.Trim(), alias = "id", icon = "ph-cube"
            };
            Database.modules.Add(module);
        }

        module.name = model.Name.Trim();
        module.description = model.Description?.Trim();
        module.module_type_id = model.TypeId;
        module.system_component = model.ComponentId;
        module.is_active = model.Active;
        module.is_show = model.Show;
        await Database.SaveChangesAsync();
        transaction.Commit();
        return DefinitionSaved(module.id, "overview", "Module configuration saved.");
    }

    private module? Find(Guid id) => Database.modules.FirstOrDefault(item => item.id == id && !item.is_deleted);

    private List<SelectListItem> ModuleTypes() => Database.module_types.OrderBy(item => item.module_type_name)
        .Select(item => new { item.id, item.module_type_name }).ToList()
        .Select(item => new SelectListItem(item.module_type_name, item.id.ToString())).ToList();

    private void LoadEditor(DeveloperModuleInput model)
    {
        model.Types = ModuleTypes();
        model.Components = Database.system_components.Where(item => !item.is_deleted).OrderBy(item => item.name)
            .Select(item => new { item.id, item.name }).ToList()
            .Select(item => new SelectListItem(item.name, item.id.ToString())).ToList();
        if (!model.Id.HasValue || DrawerRequest) return;

        model.Fields = LoadFields(model.Id.Value);
        model.Pages = LoadPages(model.Id.Value);
    }

    private List<DeveloperFieldRow> LoadFields(Guid id) =>
        Database.module_items.Where(item => item.module_id == id && !item.is_deleted)
            .OrderBy(item => item.sort_order).ThenBy(item => item.name).ThenBy(item => item.id)
            .Select(item => new { item.id, item.name, item.database_column, Control = item.control_types.name,
                Data = item.data_types.name, item.sort_order, item.is_required, item.@readonly })
            .ToList().Select(item => new DeveloperFieldRow(item.id, item.name, item.database_column, item.Control,
                item.Data, item.sort_order, item.is_required, item.@readonly)).ToList();
    private List<DeveloperPageRow> LoadPages(Guid id) =>
        Database.module_pages.Where(item => item.module_id == id).OrderBy(item => item.name).ThenBy(item => item.id)
            .Select(item => new { item.id, item.name, item.label, PageType = item.page_types.name,
                Controls = item.module_page_items.Count(control => !control.is_deleted), item.permissions }).ToList()
            .Select(item => new DeveloperPageRow(item.id, item.name, item.label, item.PageType, item.Controls, item.permissions)).ToList();
}
