using System.Globalization;
using System.Text.RegularExpressions;
using BSAB_RegulatGen;

namespace ThePlatformCore.Services;

internal sealed record ModuleImportSummary(int Modules, int Fields, int Pages, int Placements, IReadOnlyList<(Guid Id, string Name)> Targets);

internal sealed class ModuleConfigurationWorkbook(BSABEntities database)
{
    private static readonly StringComparer Keys = StringComparer.OrdinalIgnoreCase;
    private static readonly Regex SqlName = new(@"\A[A-Za-z_][A-Za-z0-9_]{0,99}\z", RegexOptions.CultureInvariant);
    private static readonly Regex Slug = new(@"\A[A-Za-z0-9][A-Za-z0-9_-]{0,99}\z", RegexOptions.CultureInvariant);

    internal byte[] Export(Guid? id, bool template = false)
    {
        var tables = ModuleWorkbook.Tables.Keys.ToDictionary(sheet => sheet, _ => new List<object?[]>());
        var lookups = LoadLookups();
        var reference = lookups.SelectMany(group => group.Value.OrderBy(item => item.Name)
            .Select(item => new object?[] { group.Key, item.Name })).ToList();
        reference.AddRange(LoadRoles().OrderBy(role => role).Select(role => new object?[] { "Role", role }));
        if (template) return ModuleWorkbook.Write(tables, reference);

        var selected = database.modules.Where(item => !item.is_deleted);
        if (id is Guid selectedId) selected = selected.Where(item => item.id == selectedId);
        var modules = selected.OrderBy(item => item.slug).ToList();
        var fieldsByModule = database.module_items.Where(item => !item.is_deleted && selected.Any(module => module.id == item.module_id))
            .OrderBy(item => item.sort_order).ThenBy(item => item.id).ToList().ToLookup(item => item.module_id);
        var pageQuery = database.module_pages.Where(item => selected.Any(module => module.id == item.module_id));
        var pagesByModule = pageQuery.OrderBy(item => item.name).ThenBy(item => item.id).ToList().ToLookup(item => item.module_id);
        var positions = database.module_page_items.Where(item => !item.is_deleted && !item.is_custom_control &&
            pageQuery.Any(page => page.id == item.module_page_id)).OrderBy(item => item.row).ThenBy(item => item.col).ThenBy(item => item.id)
            .ToList().ToLookup(item => item.module_page_id);
        var names = database.modules.Where(item => !item.is_deleted).Select(item => new { item.id, item.slug })
            .ToDictionary(item => item.id, item => item.slug);

        foreach (var module in modules)
        {
            var fields = fieldsByModule[module.id];
            var pages = pagesByModule[module.id];
            var columns = fields.ToDictionary(item => item.id, item => item.database_column);
            var pageNames = pages.ToDictionary(item => item.id, item => item.name);
            tables["Modules"].Add([module.slug, module.database_table, module.name, Label("Module Type", module.module_type_id),
                Label("Component", module.system_component), module.description, module.page_title, module.page_subtitle, module.icon,
                module.alias, module.unique_type == 2 ? "Guid" : module.unique_type == 1 ? "Bigint" : null,
                module.is_active, module.is_show, module.sort_order]);
            foreach (var field in fields)
            {
                tables["Fields"].Add([module.slug, field.database_column, field.name, Label("Control Type", field.control_type_id),
                    Label("Data Type", field.data_type_id), field.length, field.sort_order, field.placeholder, field.help, field.default_value,
                    field.dataenum, Named(names, field.foreign_module_id), field.is_required, field.@readonly, field.disabled]);
            }
            foreach (var page in pages)
            {
                tables["Pages"].Add([module.slug, page.name, Label("Page Type", page.page_type_id), page.label, page.description,
                    page.icon, page.hide_until_search, page.permissions, Named(pageNames, page.parent_page_id), Named(pageNames, page.add_page),
                    Named(pageNames, page.edit_page), Named(pageNames, page.show_page)]);
                foreach (var position in positions[page.id])
                {
                    if (position.module_item_id is not Guid fieldId || !columns.TryGetValue(fieldId, out var column)) continue;
                    tables["Layout"].Add([module.slug, page.name, column, position.id, position.row, position.col,
                        position.rowspan, position.colspan, position.is_show, position.is_required, position.@readonly]);
                }
            }
        }
        return ModuleWorkbook.Write(tables, reference);

        string? Label(string category, long? key) => lookups[category].FirstOrDefault(item => item.Id == key).Name;
    }

    internal ModuleImportSummary Apply(Dictionary<string, List<ModuleWorkbookRow>> tables)
    {
        if (tables["Modules"].Count == 0) throw new ModuleWorkbookException("Add at least one definition on the Modules sheet.");
        var lookups = LoadLookups();
        var allModules = database.modules.ToList();
        var modules = new Dictionary<string, module>(Keys);

        foreach (var row in tables["Modules"])
        {
            var slug = Identifier(row, "Slug", Slug);
            if (modules.ContainsKey(slug)) throw row.Error($"Module '{slug}' appears more than once.");
            var match = allModules.Where(item => Keys.Equals(item.slug, slug)).ToList();
            if (match.Count > 1 || match.Any(item => item.is_deleted)) throw row.Error($"'{slug}' conflicts with an existing or retired module.");
            var module = match.SingleOrDefault();
            var table = Text(row, "Table", 100, required: true);
            var type = Lookup(row, "Type", lookups["Module Type"], required: true);
            if (module == null)
            {
                if (!SqlName.IsMatch(table)) throw row.Error("Table must be a SQL identifier of up to 100 characters.");
                if (type == 1) throw row.Error("Create system modules through the system configuration tools.");
                if (allModules.Any(item => Keys.Equals(item.database_table, table)))
                    throw row.Error($"Table '{table}' is already assigned to another module.");
                module = new module { id = Guid.NewGuid(), slug = slug, database_table = table, alias = "id", icon = "ph-cube", unique_type = 1 };
                database.modules.Add(module);
                allModules.Add(module);
            }
            else if (!Keys.Equals(module.database_table, table) || module.module_type_id != type)
                throw row.Error("Keep the table and type of an existing module.");

            var key = row["Key Type"];
            if (key.Length > 0)
            {
                var keyType = key.ToLowerInvariant() switch { "bigint" => 1, "guid" => 2, _ => throw row.Error("Key Type must be Bigint or Guid.") };
                if (match.Count > 0 && module.unique_type.HasValue && module.unique_type != keyType)
                    throw row.Error("Keep the key type of an existing module.");
                module.unique_type = keyType;
            }
            module.name = Text(row, "Name", 150, module.name, required: true);
            module.module_type_id = type;
            module.system_component = Lookup(row, "Component", lookups["Component"]);
            module.description = Text(row, "Description", 1000, module.description);
            module.page_title = Text(row, "Page Title", 100, module.page_title);
            module.page_subtitle = Text(row, "Page Subtitle", 100, module.page_subtitle);
            module.icon = OptionalIdentifier(row, "Icon", Slug, module.icon);
            module.alias = OptionalIdentifier(row, "Alias", SqlName, module.alias) ?? "id";
            module.sort_order = Number(row, "Sort Order", 0, 100000, module.sort_order);
            module.is_active = Flag(row, "Active", module.is_active);
            module.is_show = Flag(row, "Show", module.is_show);
            modules.Add(slug, module);
        }

        var targets = modules.Values.Select(item => item.id).ToList();
        var existingFields = database.module_items.Where(item => item.module_id.HasValue && targets.Contains(item.module_id.Value)).ToList();
        var existingPages = database.module_pages.Where(item => item.module_id.HasValue && targets.Contains(item.module_id.Value)).ToList();
        var fields = new Dictionary<Guid, Dictionary<string, module_items>>();
        var pages = new Dictionary<Guid, Dictionary<string, module_pages>>();
        foreach (var module in modules.Values)
        {
            fields.Add(module.id, Index(existingFields.Where(item => item.module_id == module.id && !item.is_deleted), item => item.database_column, "field columns", module.slug));
            pages.Add(module.id, Index(existingPages.Where(item => item.module_id == module.id), item => item.name, "page names", module.slug));
        }

        var fieldKeys = new HashSet<Guid>();
        foreach (var row in tables["Fields"])
        {
            var module = Parent(row);
            var column = row["Column"];
            var byColumn = fields[module.id];
            if (!byColumn.TryGetValue(column, out var field))
            {
                column = Identifier(row, "Column", SqlName);
                if (existingFields.Any(item => item.module_id == module.id && item.is_deleted && Keys.Equals(item.database_column, column)))
                    throw row.Error($"Column '{column}' belongs to a retired field.");
                field = new module_items { id = Guid.NewGuid(), module_id = module.id, database_column = column, slug = column };
                database.module_items.Add(field);
                byColumn.Add(column, field);
            }
            if (!fieldKeys.Add(field.id)) throw row.Error($"Field '{column}' appears more than once.");
            field.name = Text(row, "Name", 100, field.name, required: true);
            field.control_type_id = Lookup(row, "Control Type", lookups["Control Type"]);
            field.data_type_id = Lookup(row, "Data Type", lookups["Data Type"]);
            var length = Text(row, "Length", 50, field.length);
            if (!string.Equals(field.length, length, StringComparison.Ordinal) && length != null &&
                !Regex.IsMatch(length, @"\A(?:[0-9]{1,5}(?:\s*,\s*[0-9]{1,2})?|[mM][aA][xX])\z", RegexOptions.CultureInvariant))
                throw row.Error("Length must be a number, MAX, or precision and scale such as 18,2.");
            field.length = length;
            field.sort_order = Number(row, "Sort Order", 0, 100000, field.sort_order);
            field.placeholder = Text(row, "Placeholder", 100, field.placeholder, attribute: true);
            field.help = Text(row, "Help", 4000, field.help);
            field.default_value = Text(row, "Default", 4000, field.default_value, attribute: true);
            field.dataenum = Text(row, "Options", 4000, field.dataenum, attribute: true);
            var lookupModule = row["Lookup Module"];
            if (lookupModule.Length > 0)
            {
                var matches = allModules.Where(item => !item.is_deleted && Keys.Equals(item.slug, lookupModule)).Take(2).ToList();
                field.foreign_module_id = matches.Count == 1 ? matches[0].id : throw row.Error($"Lookup module '{lookupModule}' is missing or ambiguous.");
            }
            else if (field.foreign_module_id.HasValue && allModules.Any(item => item.id == field.foreign_module_id && !item.is_deleted))
                field.foreign_module_id = null;
            field.is_required = Flag(row, "Required", field.is_required);
            field.@readonly = Flag(row, "Read Only", field.@readonly);
            field.disabled = Flag(row, "Disabled", field.disabled);
        }

        var pageTypes = database.page_types.ToDictionary(item => item.id);
        var pageRows = new Dictionary<module_pages, ModuleWorkbookRow>();
        HashSet<string>? roles = null;
        foreach (var row in tables["Pages"])
        {
            var module = Parent(row);
            var name = Text(row, "Name", 100, required: true);
            var byName = pages[module.id];
            var type = Lookup(row, "Page Type", lookups["Page Type"], required: true);
            if (!byName.TryGetValue(name, out var page))
            {
                page = new module_pages { id = Guid.NewGuid(), module_id = module.id, name = name, icon = "ph-layout" };
                database.module_pages.Add(page);
                byName.Add(name, page);
            }
            if (!pageRows.TryAdd(page, row)) throw row.Error($"Page '{name}' appears more than once.");
            if (page.page_type_id != type)
            {
                page.layout = pageTypes[type!.Value].layout;
                page.type = pageTypes[type.Value].type;
            }
            page.page_type_id = type;
            page.label = Text(row, "Label", 50, page.label);
            page.description = Text(row, "Description", 1000, page.description);
            page.icon = OptionalIdentifier(row, "Icon", Slug, page.icon);
            page.hide_until_search = row["Hide Until Search"].Length == 0 ? page.hide_until_search : Flag(row, "Hide Until Search", false);
            var permission = Text(row, "Roles", 50, page.permissions);
            if (permission != page.permissions && permission != null)
            {
                roles ??= LoadRoles();
                var names = permission.Split(',').Select(item => item.Trim()).ToArray();
                if (names.Any(role => !roles.Contains(role))) throw row.Error("One or more roles are missing from the workspace.");
                permission = string.Join(",", names.Distinct(StringComparer.Ordinal));
            }
            page.permissions = permission;
        }

        foreach (var (page, row) in pageRows)
        {
            var byName = pages[page.module_id!.Value];
            page.parent_page_id = PageLink(row, "Parent Page", page, byName, page.parent_page_id);
            page.add_page = PageLink(row, "Add Page", page, byName, page.add_page);
            page.edit_page = PageLink(row, "Edit Page", page, byName, page.edit_page);
            page.show_page = PageLink(row, "Show Page", page, byName, page.show_page);
        }
        var pageIndex = pages.ToDictionary(item => item.Key, item => item.Value.Values.ToDictionary(page => page.id));
        foreach (var (page, row) in pageRows)
        {
            var relativePages = pageIndex[page.module_id!.Value];
            var seen = new HashSet<Guid>();
            for (var current = page; current != null; current = current.parent_page_id.HasValue
                     ? relativePages.GetValueOrDefault(current.parent_page_id.Value) : null)
            {
                if (!seen.Add(current.id)) throw row.Error("The parent-page links form a cycle.");
            }
        }

        var placements = existingPages.Select(item => item.id).Chunk(500)
            .SelectMany(ids => database.module_page_items.Where(item => item.module_page_id.HasValue && ids.Contains(item.module_page_id.Value)).ToList())
            .ToList();
        var byId = placements.ToDictionary(item => item.id);
        var requestedIds = tables["Layout"].Where(row => row["Placement ID"].Length > 0)
            .Select(row => Guid.TryParse(row["Placement ID"], out var parsed) && parsed != Guid.Empty
                ? parsed : throw row.Error("Placement ID must be a GUID."))
            .Distinct().Where(id => !byId.ContainsKey(id)).ToList();
        foreach (var chunk in requestedIds.Chunk(500))
        {
            foreach (var position in database.module_page_items.Where(item => chunk.Contains(item.id)).ToList())
                byId.Add(position.id, position);
        }
        var byField = placements.Where(item => !item.is_deleted && !item.is_custom_control)
            .ToLookup(item => (item.module_page_id, item.module_item_id));
        var used = new HashSet<Guid>();
        var blankKeys = new HashSet<(Guid Page, Guid Field)>();
        foreach (var row in tables["Layout"])
        {
            var module = Parent(row);
            if (!pages[module.id].TryGetValue(row["Page"], out var page)) throw row.Error($"Page '{row["Page"]}' does not exist.");
            if (!fields[module.id].TryGetValue(row["Field"], out var field)) throw row.Error($"Field '{row["Field"]}' does not exist.");
            var suppliedId = row["Placement ID"];
            module_page_items? position = null;
            Guid? importedId = null;
            if (suppliedId.Length > 0)
            {
                if (!Guid.TryParse(suppliedId, out var parsed) || parsed == Guid.Empty) throw row.Error("Placement ID must be a GUID.");
                importedId = parsed;
                position = byId.GetValueOrDefault(parsed);
                if (position != null && (position.module_page_id != page.id || position.module_item_id != field.id || position.is_custom_control || position.is_deleted))
                    throw row.Error("This placement ID is already used by a different, custom or retired placement.");
            }
            if (position == null)
            {
                if (!importedId.HasValue && !blankKeys.Add((page.id, field.id))) throw row.Error("This field is listed twice without a placement ID.");
                var matches = byField[(page.id, field.id)].Where(item => !used.Contains(item.id)).Take(2).ToList();
                if (matches.Count > 1) throw row.Error("Keep the exported Placement ID when a field appears on a page more than once.");
                position = matches.SingleOrDefault();
            }
            if (position == null)
            {
                if (!field.control_type_id.HasValue) throw row.Error("Set a control type on the field before placing it.");
                position = new module_page_items { id = importedId ?? Guid.NewGuid(), module_page_id = page.id,
                    module_item_id = field.id, control_type_id = field.control_type_id, type = "FIELD", slug = field.slug,
                    row = 1, col = 1, rowspan = 1, colspan = 1, is_show = true };
                database.module_page_items.Add(position);
                byId.Add(position.id, position);
            }
            if (!used.Add(position.id)) throw row.Error("This placement appears more than once.");
            position.row = NullableNumber(row, "Row", 1, 1000, position.row);
            position.col = NullableNumber(row, "Column", 1, 12, position.col);
            position.rowspan = NullableNumber(row, "Row Span", 1, 1000, position.rowspan);
            position.colspan = NullableNumber(row, "Column Span", 1, 12, position.colspan);
            if ((position.col ?? 1) + (position.colspan ?? 1) > 13) throw row.Error("The placement must fit within 12 columns.");
            position.is_show = Flag(row, "Visible", position.is_show);
            position.is_required = Flag(row, "Required", position.is_required);
            position.@readonly = Flag(row, "Read Only", position.@readonly);
        }

        return new ModuleImportSummary(modules.Count, fieldKeys.Count, pageRows.Count, used.Count,
            modules.Values.Select(item => (item.id, item.name ?? item.slug)).ToList());

        module Parent(ModuleWorkbookRow row) => modules.TryGetValue(row["Module"], out var module) ? module
            : throw row.Error($"Include module '{row["Module"]}' on the Modules sheet.");
    }

    private Dictionary<string, List<(long Id, string Name)>> LoadLookups() => new()
    {
        ["Module Type"] = database.module_types.Select(item => new { item.id, Name = item.module_type_name }).ToList().Select(item => (item.id, item.Name)).ToList(),
        ["Component"] = database.system_components.Where(item => !item.is_deleted).Select(item => new { item.id, item.name }).ToList().Select(item => (item.id, item.name)).ToList(),
        ["Control Type"] = database.control_types.Select(item => new { item.id, item.name }).ToList().Select(item => (item.id, item.name)).ToList(),
        ["Data Type"] = database.data_types.Select(item => new { item.id, item.name }).ToList().Select(item => (item.id, item.name)).ToList(),
        ["Page Type"] = database.page_types.Select(item => new { item.id, item.name }).ToList().Select(item => (item.id, item.name)).ToList()
    };

    private HashSet<string> LoadRoles() =>
        database.Database.SqlQuery<int>("SELECT CASE WHEN OBJECT_ID('dbo.roles', 'U') IS NULL THEN 0 ELSE 1 END").Single() == 1
            ? database.Database.SqlQuery<string>("SELECT name FROM dbo.roles WHERE ISNULL(is_deleted, 0) = 0").ToHashSet(StringComparer.Ordinal)
            : new HashSet<string>(StringComparer.Ordinal);

    private static long? Lookup(ModuleWorkbookRow row, string header, List<(long Id, string Name)> options, bool required = false)
    {
        if (row[header].Length == 0 && !required) return null;
        var matches = options.Where(item => Keys.Equals(item.Name, row[header])).Take(2).ToList();
        return matches.Count == 1 ? matches[0].Id : throw row.Error($"Choose an available, unique {header} from Reference.");
    }

    private static Dictionary<string, T> Index<T>(IEnumerable<T> source, Func<T, string> key, string label, string module)
    {
        var index = new Dictionary<string, T>(Keys);
        foreach (var item in source)
        {
            var value = key(item);
            if (string.IsNullOrWhiteSpace(value)) continue;
            if (!index.TryAdd(value, item)) throw new ModuleWorkbookException($"Module '{module}' has duplicate {label}. Resolve those before importing.");
        }
        return index;
    }

    private static Guid? PageLink(ModuleWorkbookRow row, string header, module_pages page, Dictionary<string, module_pages> names, Guid? existing)
    {
        var name = row[header];
        if (name.Length == 0) return existing.HasValue && !names.Values.Any(item => item.id == existing.Value) ? existing : null;
        if (!names.TryGetValue(name, out var target) || target.id == page.id)
            throw row.Error($"{header} must reference another page in the same module.");
        return target.id;
    }

    private static string? Named(Dictionary<Guid, string> names, Guid? id) => id.HasValue ? names.GetValueOrDefault(id.Value) : null;

    private static string Identifier(ModuleWorkbookRow row, string header, Regex pattern) =>
        pattern.IsMatch(row[header]) ? row[header] : throw row.Error($"{header} must be a valid identifier.");

    private static string? OptionalIdentifier(ModuleWorkbookRow row, string header, Regex pattern, string? existing) =>
        row[header].Length == 0 ? null : row[header] == existing ? existing : Identifier(row, header, pattern);

    private static string? Text(ModuleWorkbookRow row, string header, int max, string? existing = null, bool required = false, bool attribute = false)
    {
        var value = row[header];
        if (value.Length == 0)
        {
            if (required) throw row.Error($"{header} is required.");
            return null;
        }
        if (value == existing?.Trim()) return existing;
        if (value.Length > max) throw row.Error($"{header} allows up to {max} characters.");
        if (value.IndexOfAny(attribute ? ['<', '>', '"', '\''] : ['<', '>']) >= 0 ||
            value.Any(character => char.IsControl(character) && character is not ('\r' or '\n' or '\t')))
            throw row.Error($"{header} must contain plain text suitable for this setting.");
        return value;
    }

    private static int? NullableNumber(ModuleWorkbookRow row, string header, int min, int max, int? previous) =>
        row[header].Length == 0 ? previous : Number(row, header, min, max, previous ?? min);

    private static int Number(ModuleWorkbookRow row, string header, int min, int max, int previous)
    {
        if (row[header].Length == 0) return previous;
        if (!int.TryParse(row[header], NumberStyles.Integer, CultureInfo.InvariantCulture, out var value) ||
            (value != previous && (value < min || value > max))) throw row.Error($"{header} must be an integer from {min} to {max}.");
        return value;
    }

    private static bool Flag(ModuleWorkbookRow row, string header, bool previous) => row[header].ToLowerInvariant() switch
    {
        "" => previous, "true" or "1" or "yes" => true, "false" or "0" or "no" => false,
        _ => throw row.Error($"{header} must be TRUE or FALSE.")
    };
}
