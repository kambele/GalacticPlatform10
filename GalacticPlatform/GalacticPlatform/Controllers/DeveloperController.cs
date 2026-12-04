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
public sealed class DeveloperController(AdministrationAccess access) : Controller
{
    private BSABEntities Database => access.Database;
    private bool Licensed => HttpContext.Session.HasLicensedFeature(LicenseFeatureCatalog.Developer);

    [HttpGet("")]
    public IActionResult Index(string? q, long? typeId, string? status, int p = 1)
    {
        if (!Licensed) return Forbid();
        var search = AdministrationController.Search(q);
        var filter = status is "active" or "inactive" ? status : "";
        var modules = Database.modules.Where(item => !item.is_deleted);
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
                Fields = item.module_items.Count(field => !field.is_deleted),
                Pages = item.module_pages.Count
            }).ToList().Select(item => new DeveloperModuleRow(item.id, item.name, item.slug, item.Type,
                item.database_table, item.is_active, item.Fields, item.Pages)).ToList();
        return View(new DeveloperDirectory(search, typeId, filter, page, total, ModuleTypes(), rows));
    }

    [HttpGet("{id:guid}", Order = -1), HttpGet("New")]
    public IActionResult Edit([FromRoute] Guid? id)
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
        }

        LoadEditor(model);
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
        TempData["AdministrationMessage"] = "Module configuration saved.";
        return RedirectToAction(nameof(Edit), new { id = module.id });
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
        if (!model.Id.HasValue) return;

        model.Fields = Database.module_items.Where(item => item.module_id == model.Id && !item.is_deleted)
            .OrderBy(item => item.sort_order).ThenBy(item => item.name).Select(item => new { item.name, item.database_column })
            .ToList().Select(item => new DeveloperDefinition(item.name, item.database_column)).ToList();
        model.Pages = Database.module_pages.Where(item => item.module_id == model.Id).OrderBy(item => item.name)
            .Select(item => new { item.name, PageType = item.page_types.name }).ToList()
            .Select(item => new DeveloperDefinition(item.name, item.PageType)).ToList();
        model.CanOpenBuilder = Database.modules.Any(item => !item.is_deleted && item.database_table == "modules" &&
            item.module_pages.Any(page => page.page_type_id == 1));
    }
}
