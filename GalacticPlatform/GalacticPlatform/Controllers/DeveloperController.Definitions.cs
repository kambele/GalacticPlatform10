using System.Data;
using System.Data.Entity;
using BSAB_RegulatGen;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using ThePlatformCore.ViewModel;

namespace ThePlatformCore.Controllers;

public sealed partial class DeveloperController
{
    [HttpGet("{moduleId:guid}/Fields/{id:guid}", Order = -1), HttpGet("{moduleId:guid}/Fields/New")]
    public IActionResult Field(Guid moduleId, Guid? id)
    {
        if (!Licensed) return Forbid();
        var module = Find(moduleId);
        if (module == null) return NotFound();
        var field = FindField(moduleId, id);
        if (id.HasValue && field == null) return NotFound();
        var model = new DeveloperFieldInput
        {
            Name = field?.name ?? "", DatabaseColumn = field?.database_column ?? "", ControlTypeId = field?.control_type_id,
            DataTypeId = field?.data_type_id, Order = field?.sort_order ?? 0, Placeholder = field?.placeholder, Help = field?.help,
            Required = field?.is_required ?? false, ReadOnly = field?.@readonly ?? false
        };
        LoadField(model, module, id);
        return View(model);
    }

    [HttpPost("{moduleId:guid}/Fields/{id:guid}", Order = -1), HttpPost("{moduleId:guid}/Fields/New")]
    public async Task<IActionResult> Field([FromRoute] Guid moduleId, [FromRoute] Guid? id, DeveloperFieldInput model)
    {
        if (!Licensed) return Forbid();
        var module = Find(moduleId);
        if (module == null) return NotFound();
        using var transaction = Database.Database.BeginTransaction(IsolationLevel.Serializable);
        var field = FindField(moduleId, id);
        if (id.HasValue && field == null) return NotFound();
        if (field != null)
        {
            model.DatabaseColumn = field.database_column;
            ModelState.Remove(nameof(model.DatabaseColumn));
        }
        else if (ModelState.IsValid && Database.module_items.Any(item =>
                     item.module_id == moduleId && !item.is_deleted && item.database_column == model.DatabaseColumn))
        {
            ModelState.AddModelError(nameof(model.DatabaseColumn), "This module already has a field for that column.");
        }
        if (model.ControlTypeId.HasValue && !Database.control_types.Any(item => item.id == model.ControlTypeId))
            ModelState.AddModelError(nameof(model.ControlTypeId), "Choose an available control type.");
        if (model.DataTypeId.HasValue && !Database.data_types.Any(item => item.id == model.DataTypeId))
            ModelState.AddModelError(nameof(model.DataTypeId), "Choose an available data type.");
        if (!ModelState.IsValid)
        {
            LoadField(model, module, id);
            return View(model);
        }

        if (field == null)
        {
            field = new module_items
            {
                id = Guid.NewGuid(), module_id = moduleId, database_column = model.DatabaseColumn.Trim(), slug = model.DatabaseColumn.Trim()
            };
            Database.module_items.Add(field);
        }
        field.name = model.Name.Trim();
        field.control_type_id = model.ControlTypeId;
        field.data_type_id = model.DataTypeId;
        field.sort_order = model.Order;
        field.placeholder = Clean(model.Placeholder);
        field.help = Clean(model.Help);
        field.is_required = model.Required;
        field.@readonly = model.ReadOnly;
        return await SaveDefinition(moduleId, "fields", "Field saved.", transaction);
    }

    [HttpGet("{moduleId:guid}/Pages/{id:guid}", Order = -1), HttpGet("{moduleId:guid}/Pages/New")]
    public IActionResult PageDefinition(Guid moduleId, Guid? id)
    {
        if (!Licensed) return Forbid();
        var module = Find(moduleId);
        if (module == null) return NotFound();
        var definition = id.HasValue ? FindPage(moduleId, id.Value) : null;
        if (id.HasValue && definition == null) return NotFound();
        var model = new DeveloperPageInput
        {
            Name = definition?.name ?? "", Label = definition?.label, PageTypeId = definition?.page_type_id,
            Description = definition?.description, HideUntilSearch = definition?.hide_until_search ?? false
        };
        LoadPage(model, module, id);
        return View(model);
    }

    [HttpPost("{moduleId:guid}/Pages/{id:guid}", Order = -1), HttpPost("{moduleId:guid}/Pages/New")]
    public async Task<IActionResult> PageDefinition([FromRoute] Guid moduleId, [FromRoute] Guid? id, DeveloperPageInput model)
    {
        if (!Licensed) return Forbid();
        var module = Find(moduleId);
        if (module == null) return NotFound();
        using var transaction = Database.Database.BeginTransaction(IsolationLevel.Serializable);
        var definition = id.HasValue ? FindPage(moduleId, id.Value) : null;
        if (id.HasValue && definition == null) return NotFound();
        var type = Database.page_types.FirstOrDefault(item => item.id == model.PageTypeId);
        if (type == null) ModelState.AddModelError(nameof(model.PageTypeId), "Choose an available page type.");
        var name = model.Name?.Trim();
        if (ModelState.IsValid && Database.module_pages.Any(item => item.module_id == moduleId && item.id != id && item.name == name))
            ModelState.AddModelError(nameof(model.Name), "A page in this module already uses that name.");
        if (!ModelState.IsValid)
        {
            LoadPage(model, module, id);
            return View(model);
        }

        if (definition == null)
        {
            definition = new module_pages
            {
                id = Guid.NewGuid(), module_id = moduleId, layout = type!.layout, type = type.type, icon = "ph-layout"
            };
            Database.module_pages.Add(definition);
        }
        definition.name = name;
        definition.label = Clean(model.Label);
        definition.description = Clean(model.Description);
        definition.page_type_id = model.PageTypeId;
        definition.hide_until_search = model.HideUntilSearch;
        return await SaveDefinition(moduleId, "pages", "Page saved.", transaction);
    }

    [HttpGet("{moduleId:guid}/Pages/{pageId:guid}/Layout/{id:guid}", Order = -1)]
    [HttpGet("{moduleId:guid}/Pages/{pageId:guid}/Layout/New")]
    public IActionResult Placement(Guid moduleId, Guid pageId, Guid? id)
    {
        if (!Licensed) return Forbid();
        var definition = FindPage(moduleId, pageId);
        if (definition == null) return NotFound();
        var item = FindPlacement(pageId, id);
        if (id.HasValue && item == null) return NotFound();
        var model = new DeveloperPlacementInput
        {
            FieldId = item?.module_item_id, Row = item?.row ?? NextRow(pageId),
            Column = item?.col ?? 1, Span = item?.colspan ?? 1, Visible = item?.is_show ?? true,
            Required = item?.is_required ?? false, ReadOnly = item?.@readonly ?? false
        };
        LoadPlacement(model, moduleId, definition, item);
        return View(model);
    }

    [HttpPost("{moduleId:guid}/Pages/{pageId:guid}/Layout/{id:guid}", Order = -1)]
    [HttpPost("{moduleId:guid}/Pages/{pageId:guid}/Layout/New")]
    public async Task<IActionResult> Placement([FromRoute] Guid moduleId, [FromRoute] Guid pageId, [FromRoute] Guid? id,
        DeveloperPlacementInput model)
    {
        if (!Licensed) return Forbid();
        var definition = FindPage(moduleId, pageId);
        if (definition == null) return NotFound();
        using var transaction = Database.Database.BeginTransaction(IsolationLevel.Serializable);
        var item = FindPlacement(pageId, id);
        if (id.HasValue && item == null) return NotFound();
        var field = item == null ? FindField(moduleId, model.FieldId) : null;
        if (item == null && field?.control_type_id == null)
            ModelState.AddModelError(nameof(model.FieldId), "Choose a field with a control type from this module.");
        else if (field != null && Database.module_page_items.Any(position =>
                     position.module_page_id == pageId && position.module_item_id == field.id && !position.is_deleted))
            ModelState.AddModelError(nameof(model.FieldId), "This field is already placed on the page.");
        if (model.Column + model.Span > 13)
            ModelState.AddModelError(nameof(model.Span), "The control must fit within 12 columns.");
        if (model.Visible && ModelState.IsValid)
        {
            var positions = Database.module_page_items
                .Where(position => position.module_page_id == pageId && position.id != id && !position.is_deleted && position.is_show)
                .Select(position => new { position.col, position.row, position.colspan }).ToList();
            var columns = Math.Max(model.Column, positions.Max(position => position.col) ?? 1);
            var occupied = positions.Where(position => position.row == model.Row).Sum(position => Math.Max(1, position.colspan ?? 1));
            if (occupied + model.Span > columns)
                ModelState.AddModelError(nameof(model.Span), "This row needs more columns. Choose a smaller span, another row or a higher column number.");
        }
        if (!ModelState.IsValid)
        {
            LoadPlacement(model, moduleId, definition, item);
            return View(model);
        }

        if (item == null)
        {
            item = new module_page_items
            {
                id = Guid.NewGuid(), module_page_id = pageId, module_item_id = field!.id, type = "FIELD",
                control_type_id = field.control_type_id, slug = field.slug, is_required = field.is_required, @readonly = field.@readonly
            };
            Database.module_page_items.Add(item);
        }
        else
        {
            item.is_required = model.Required;
            item.@readonly = model.ReadOnly;
        }
        item.row = model.Row;
        item.col = model.Column;
        item.colspan = model.Span;
        item.rowspan ??= 1;
        item.is_show = model.Visible;
        return await SaveDefinition(moduleId, "layout", "Layout position saved.", transaction, pageId);
    }

    [HttpPost("{moduleId:guid}/Pages/{pageId:guid}/Layout/{id:guid}/Remove")]
    public async Task<IActionResult> RemovePlacement(Guid moduleId, Guid pageId, Guid id)
    {
        if (!Licensed) return Forbid();
        if (FindPage(moduleId, pageId) == null) return NotFound();
        var item = FindPlacement(pageId, id);
        if (item == null) return NotFound();
        item.is_deleted = true;
        item.is_show = false;
        return await SaveDefinition(moduleId, "layout", "Field removed from the page.", pageId: pageId);
    }

    [HttpPost("{moduleId:guid}/Pages/{pageId:guid}/Layout/Arrange")]
    public async Task<IActionResult> ArrangeLayout(Guid moduleId, Guid pageId)
    {
        if (!Licensed) return Forbid();
        if (FindPage(moduleId, pageId) == null) return NotFound();
        using var transaction = Database.Database.BeginTransaction(IsolationLevel.Serializable);
        var items = Database.module_page_items.Where(item => item.module_page_id == pageId && !item.is_deleted && item.is_show)
            .OrderBy(item => item.row).ThenBy(item => item.col).ThenBy(item => item.id).ToList();
        for (var index = 0; index < items.Count; index++)
        {
            items[index].row = index / 2 + 1;
            items[index].col = index % 2 + 1;
            items[index].rowspan = 1;
            items[index].colspan = 1;
        }
        return await SaveDefinition(moduleId, "layout", "Visible controls arranged in two columns.", transaction, pageId);
    }

    [HttpGet("{moduleId:guid}/Pages/{pageId:guid}/Permissions")]
    public IActionResult Permissions(Guid moduleId, Guid pageId)
    {
        if (!Licensed) return Forbid();
        var definition = FindPage(moduleId, pageId);
        if (definition == null) return NotFound();
        var model = new DeveloperPermissionsInput();
        LoadPermissions(model, moduleId, definition, true);
        return View(model);
    }

    [HttpPost("{moduleId:guid}/Pages/{pageId:guid}/Permissions")]
    public async Task<IActionResult> Permissions([FromRoute] Guid moduleId, [FromRoute] Guid pageId, DeveloperPermissionsInput model)
    {
        if (!Licensed) return Forbid();
        using var transaction = Database.Database.BeginTransaction(IsolationLevel.Serializable);
        var definition = FindPage(moduleId, pageId);
        if (definition == null) return NotFound();
        LoadPermissions(model, moduleId, definition, false);
        if (!model.HasRoleCatalog || model.UsesSystemAccess) return Forbid();

        var selectedRoles = model.Roles.Where(role => model.RoleIds.Contains(long.Parse(role.Value))).ToList();
        if (model.RoleIds.Distinct().Count() != selectedRoles.Count)
            ModelState.AddModelError(nameof(model.RoleIds), "One or more roles are no longer available.");
        var value = string.Join(",", selectedRoles.Select(role => role.Text).Concat(model.ExistingOtherRoles));
        if (value.Length > 50)
            ModelState.AddModelError(nameof(model.RoleIds), "The combined role names exceed the page permission limit of 50 characters.");
        if (!ModelState.IsValid) return View(model);
        definition.permissions = Clean(value);
        return await SaveDefinition(moduleId, "permissions", "Page access roles saved.", transaction);
    }

    private List<DeveloperLayoutRow> GetLayout(Guid pageId) =>
        Database.module_page_items.Where(item => item.module_page_id == pageId && !item.is_deleted)
            .OrderBy(item => item.row).ThenBy(item => item.col).ThenBy(item => item.id)
            .Select(item => new { item.id, Name = item.module_items.name ?? item.slug, Control = item.control_types.name,
                item.row, item.col, item.colspan, item.is_show, item.rowspan }).ToList()
            .Select(item => new DeveloperLayoutRow(item.id, item.Name ?? "Custom control", item.Control,
                item.row ?? 1, item.col ?? 1, item.colspan ?? 1, item.is_show, item.rowspan ?? 1)).ToList();

    private module_items? FindField(Guid moduleId, Guid? id) => id.HasValue
        ? Database.module_items.FirstOrDefault(item => item.id == id && item.module_id == moduleId && !item.is_deleted)
        : null;

    private module_pages? FindPage(Guid moduleId, Guid pageId) => Database.module_pages.FirstOrDefault(item =>
        item.id == pageId && item.module_id == moduleId && !item.module.is_deleted);

    private module_page_items? FindPlacement(Guid pageId, Guid? id) => id.HasValue
        ? Database.module_page_items.FirstOrDefault(item => item.id == id && item.module_page_id == pageId && !item.is_deleted)
        : null;

    private int NextRow(Guid pageId) => Math.Clamp((Database.module_page_items
        .Where(item => item.module_page_id == pageId && !item.is_deleted).Max(item => item.row) ?? 0) + 1, 1, 1000);

    private void LoadField(DeveloperFieldInput model, module module, Guid? id)
    {
        model.ModuleId = module.id;
        model.ModuleName = module.name;
        model.Id = id;
        model.Controls = Database.control_types.OrderBy(item => item.name).Select(item => new { item.id, item.name }).ToList()
            .Select(item => new SelectListItem(item.name, item.id.ToString())).ToList();
        model.DataTypes = Database.data_types.OrderBy(item => item.name).Select(item => new { item.id, item.name }).ToList()
            .Select(item => new SelectListItem(item.name, item.id.ToString())).ToList();
    }

    private void LoadPage(DeveloperPageInput model, module module, Guid? id)
    {
        model.ModuleId = module.id;
        model.ModuleName = module.name;
        model.Id = id;
        model.Types = Database.page_types.OrderBy(item => item.name).Select(item => new { item.id, item.name }).ToList()
            .Select(item => new SelectListItem(item.name, item.id.ToString())).ToList();
    }

    private void LoadPlacement(DeveloperPlacementInput model, Guid moduleId, module_pages definition, module_page_items? item)
    {
        model.ModuleId = moduleId;
        model.PageId = definition.id;
        model.PageName = definition.name;
        model.Id = item?.id;
        if (item != null)
        {
            model.ExistingControlName = item.module_items?.name ?? item.slug ?? "Custom control";
            return;
        }
        var placed = Database.module_page_items.Where(position => position.module_page_id == definition.id && !position.is_deleted);
        model.Fields = Database.module_items.Where(field => !field.is_deleted && field.module_id == moduleId && field.control_type_id != null &&
                !placed.Any(position => position.module_item_id == field.id))
            .OrderBy(field => field.sort_order).ThenBy(field => field.name).Select(field => new { field.id, field.name }).ToList()
            .Select(field => new SelectListItem(field.name, field.id.ToString())).ToList();
    }

    private void LoadPermissions(DeveloperPermissionsInput model, Guid moduleId, module_pages definition, bool loadSelection)
    {
        model.ModuleId = moduleId;
        model.PageId = definition.id;
        model.PageName = definition.name;
        model.UsesSystemAccess = definition.module.module_type_id == 1;
        model.HasRoleCatalog = Database.Database.SqlQuery<int>("SELECT CASE WHEN OBJECT_ID('dbo.roles', 'U') IS NULL THEN 0 ELSE 1 END").Single() == 1;
        var current = (definition.permissions ?? "").Split(',', StringSplitOptions.RemoveEmptyEntries);
        if (model.HasRoleCatalog)
        {
            var roles = Database.Database.SqlQuery<DeveloperRole>(
                "SELECT CAST(id AS bigint) AS Id, name AS Name FROM dbo.roles WHERE ISNULL(is_deleted, 0) = 0 ORDER BY name, id")
                .ToList().Where(role => !string.IsNullOrWhiteSpace(role.Name) && !role.Name.Contains(',')).ToList();
            model.Roles = roles.Select(role => new SelectListItem(role.Name, role.Id.ToString())).ToList();
            if (loadSelection) model.RoleIds = roles.Where(role => current.Contains(role.Name, StringComparer.Ordinal)).Select(role => role.Id).ToArray();
        }
        model.ExistingOtherRoles = current.Where(name => !model.Roles.Any(role => string.Equals(role.Text, name, StringComparison.Ordinal))).ToList();
    }

    private async Task<IActionResult> SaveDefinition(Guid moduleId, string tab, string message,
        DbContextTransaction? transaction = null, Guid? pageId = null)
    {
        await Database.SaveChangesAsync();
        transaction?.Commit();
        return DefinitionSaved(moduleId, tab, message, pageId);
    }

    private IActionResult DefinitionSaved(Guid id, string tab, string message, Guid? pageId = null)
    {
        if (DrawerRequest)
            return Json(new
            {
                message,
                panelUrl = Url.Action(nameof(WorkspacePanel), new { id, tab, pageId }),
                workspaceUrl = Url.Action("Developer", "Module", new { id, tab, pageId })
            });
        TempData["AdministrationMessage"] = message;
        return OpenTab(id, tab, pageId);
    }

    private RedirectToActionResult OpenTab(Guid id, string tab, Guid? pageId = null) =>
        RedirectToAction(nameof(Edit), new { id, tab, pageId });

    private static string? Clean(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    private sealed class DeveloperRole
    {
        public long Id { get; set; }
        public string Name { get; set; } = "";
    }
}
