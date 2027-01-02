using System.Data;
using System.Globalization;
using System.Net;
using System.Text.RegularExpressions;
using BSAB_RegulatGen;
using Newtonsoft.Json;
using ThePlatformCore.ViewModel;

namespace ThePlatformCore.Services;

internal sealed record RecordPrintField(string Name, string Value);
internal sealed record RecordPrintSection(string Module, string Id, string Reference, string? Classification, string? Clearance,
    IReadOnlyList<RecordPrintField> Fields);
internal sealed record RecordPrintReference(IReadOnlyList<string> Labels, RecordPrintSection Record);
internal sealed record RecordPrintDocument(RecordPrintSection Main, IReadOnlyList<RecordPrintReference> References);

internal sealed class ModuleRecordPrintReader(BSABEntities workspace, Dictionary<string, object> session,
    CancellationToken cancellationToken) : IDisposable
{
    private readonly Dictionary<(Guid Module, string Id), RecordData?> references = new();
    private readonly Dictionary<Guid, module?> modules = new();
    private readonly Dictionary<string, Guid?> lookupModules = new(StringComparer.OrdinalIgnoreCase);
    private readonly Dictionary<string, string> form = new();
    private BSABEntities? system;

    internal async Task<RecordPrintDocument?> Read(Guid moduleId, string recordId, Guid? displayPage)
    {
        recordId = CanonicalId(recordId);
        var main = await Open(moduleId, recordId, displayPage, reference: false);
        if (main == null) return null;
        references[(moduleId, recordId)] = main;
        var mainFields = VisibleFields(main);
        var links = new Dictionary<RecordData, List<string>>();
        var placed = main.Page.module_page_items.Select(field => field.module_item_id).ToHashSet();
        var tabOnly = main.Page.module.module_items.Where(item => !item.is_deleted && !placed.Contains(item.id) &&
            item.foreign_module_id.HasValue && IsPrintable(item.control_types?.name)).OrderBy(item => item.sort_order)
            .Where(item => string.IsNullOrEmpty(item.condition) ||
                BuilderHelper.EvaluateSQL(Helper.ParseQueryHtml(item.module, main.Row, item.condition, session, form), item.module, session));
        var linkFields = mainFields.Select(field => (Item: field.module_items, Kind: field.control_types.name))
            .Concat(tabOnly.Select(item => (Item: item, Kind: item.control_types?.name)));
        foreach (var (item, kind) in linkFields)
        {
            if (item.foreign_module_id is not Guid target || target == Guid.Empty) continue;
            foreach (var id in ReferenceIds(kind, Value(main.Row, item.database_column)))
            {
                var linked = await Reference(target, id);
                if (linked == null || linked == main) continue;
                if (!links.TryGetValue(linked, out var labels)) links[linked] = labels = new();
                var label = item.name ?? item.database_column;
                if (!labels.Contains(label, StringComparer.OrdinalIgnoreCase)) labels.Add(label);
            }
        }

        var primarySection = await Section(main, mainFields);
        var sections = new List<RecordPrintReference>(links.Count);
        foreach (var (linked, labels) in links)
            sections.Add(new(labels, await Section(linked, VisibleFields(linked))));
        return new(primarySection, sections);
    }

    internal async Task<RecordPrintSection?> ReadSection(Guid moduleId, string id, Guid pageId, bool taskReview = false)
    {
        var record = await Open(moduleId, CanonicalId(id), pageId, reference: false, taskReview);
        return record == null ? null : await Section(record, VisibleFields(record));
    }

    internal async Task<DataRow?> ReadAccessibleRecord(Guid moduleId, string id)
    {
        var key = CanonicalId(id);
        return (await Open(moduleId, key, null, reference: false) ?? await Reference(moduleId, key))?.Row;
    }

    internal async Task<IReadOnlyList<RecordPrintSection>> ReadRelatedSections(Guid moduleId, Guid pageId, RelatedModuleScope scope)
    {
        var pages = ResolvePages(moduleId, pageId, reference: false);
        if (pages == null || pages.Value.Filter.page_type_id != 4) return [];
        var (filter, display) = pages.Value;
        var model = new ModuleViewModel { Module = display.module, Page = filter, Session = session };
        var records = new List<RecordPrintSection>();
        const int batchSize = 100;
        for (var batch = 1; ; batch++)
        {
            var (rows, hasNext) = await ModuleSearchRows.Load(model, batch, batchSize,
                null, null, null, false, cancellationToken, scope, viewPredicate: display.where_query ?? "");
            foreach (DataRow row in rows.Rows)
            {
                var id = Convert.ToString(row["id"], CultureInfo.InvariantCulture)!;
                var record = Describe(display, row, id);
                records.Add(await Section(record, VisibleFields(record)));
            }
            if (!hasNext) return records;
        }
    }

    private async Task<RecordPrintSection> Section(RecordData data, IReadOnlyList<module_page_items> fields)
    {
        var printable = new List<RecordPrintField>(fields.Count);
        foreach (var field in fields)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var item = field.module_items;
            var raw = Value(data.Row, item.database_column);
            var value = await DisplayValue(field, raw);
            printable.Add(new(item.name ?? item.database_column, string.IsNullOrWhiteSpace(value) ? "—" : value));
        }

        var note = Classification(data.Row);
        var clearance = note?.Clearance is { Rank: > 0 } rank
            ? string.IsNullOrWhiteSpace(rank.Name) ? $"Level {rank.Rank}" : $"{rank.Name} (Level {rank.Rank})"
            : note?.Clearance?.Name;
        return new(data.Page.module.name ?? "Record", data.Id, data.Label, note?.Classification?.Name, clearance, printable);
    }

    private async Task<RecordData?> Reference(Guid moduleId, string id)
    {
        if (references.TryGetValue((moduleId, id), out var existing)) return existing;
        var row = await Open(moduleId, id, null, reference: true);
        references[(moduleId, id)] = row;
        return row;
    }

    private async Task<RecordData?> Open(Guid moduleId, string id, Guid? pageId, bool reference, bool taskReview = false)
    {
        var pages = ResolvePages(moduleId, pageId, reference, taskReview);
        if (pages == null) return null;
        var (filter, display) = pages.Value;
        var model = new ModuleViewModel { Module = display.module, Page = filter, Session = session };
        var row = await ModuleSearchRows.Find(model, id, display.id == filter.id ? null : display.where_query, cancellationToken);
        return row == null ? null : Describe(display, row, id);
    }

    private (module_pages Filter, module_pages Display)? ResolvePages(Guid moduleId, Guid? pageId, bool reference,
        bool taskReview = false)
    {
        cancellationToken.ThrowIfCancellationRequested();
        if (!modules.TryGetValue(moduleId, out var module))
        {
            module = workspace.modules.FirstOrDefault(item => item.id == moduleId && !item.is_deleted);
            if (module?.module_type_id == 1)
            {
                system ??= new BSABEntities();
                module = system.modules.FirstOrDefault(item => item.id == moduleId && !item.is_deleted);
            }
            modules[moduleId] = module;
        }
        if (module == null || ModuleTextFilter.QuoteTable(module.database_table) == null) return null;

        var pages = module.module_pages;
        var search = pages.FirstOrDefault(page => page.page_type_id == 4);
        if (search != null && !Helper.IsInRole(session, search)) return null;
        var display = pageId.HasValue
            ? pages.FirstOrDefault(page => page.id == pageId && (IsRecordPage(page) || taskReview && page.name == "Task Review") &&
                Helper.IsInRole(session, page))
            : pages.Where(page => IsRecordPage(page) && (reference || page.page_type_id == 3) && Helper.IsInRole(session, page))
                .OrderByDescending(page => page.page_type_id == (reference ? 2 : 3))
                .ThenBy(page => page.id).FirstOrDefault() ?? (reference ? null : search);
        if (display == null) return null;

        module.data_source = Helper.GetDataSessionConnectionString(session);
        return (search ?? display, display);
    }

    private static RecordData Describe(module_pages page, DataRow row, string id)
    {
        var label = Convert.ToString(Value(row, page.module.alias), CultureInfo.InvariantCulture);
        return new(page, row, id, string.IsNullOrWhiteSpace(label) ? $"Record #{id}" : label.Trim());
    }

    private IReadOnlyList<module_page_items> VisibleFields(RecordData data) =>
        Helper.GetFormItems(data.Page, false, 1, session, form, data.Row, "", 1, null)
            .Where(field => !field.is_deleted && field.control_types?.name is { } kind &&
                field.module_items is { is_deleted: false, database_column: { Length: > 0 } column } item &&
                data.Row.Table.Columns.Contains(column) && IsPrintable(kind) && IsPrintable(item.control_types?.name))
            .OrderBy(field => field.row).ThenBy(field => field.col)
            .DistinctBy(field => field.module_items.database_column, StringComparer.OrdinalIgnoreCase).ToList();

    private async Task<string?> DisplayValue(module_page_items field, object? value)
    {
        if (value == null || value is byte[]) return null;
        var item = field.module_items;
        var kind = field.control_types.name.ToUpperInvariant();
        var text = Convert.ToString(value, CultureInfo.InvariantCulture);
        if (string.IsNullOrWhiteSpace(text)) return null;
        if (item.foreign_module_id is Guid target && target != Guid.Empty)
        {
            var labels = new List<string>();
            foreach (var id in ReferenceIds(kind, value))
                labels.Add((await Reference(target, id))?.Label ?? "Unavailable");
            return labels.Count > 0 ? string.Join(", ", labels) : "Unavailable";
        }

        if (value is bool || item.data_types?.name == "Boolean")
            return value is bool boolean ? boolean ? "Yes" : "No" : text switch
            {
                "1" => "Yes",
                "0" => "No",
                _ => text
            };
        if (value is DateTime date)
            return date.ToString(kind == "DATE" ? "dd MMM yyyy" : "dd MMM yyyy HH:mm:ss", CultureInfo.InvariantCulture);
        if (value is DateTimeOffset timestamp)
            return timestamp.ToString("dd MMM yyyy HH:mm:ss zzz", CultureInfo.InvariantCulture);
        if (value is decimal number)
            return number.ToString("#,0.00##########################", CultureInfo.InvariantCulture);
        if (kind == "WYSIWYG") return RichText(text);
        if ((kind is "DROPDOWN" or "MULTIPLE-DROPDOWN" or "MODULE") && item.datatable?.Split(';', 2) is [var table, var label] &&
            ModuleTextFilter.QuoteTable(table) != null)
        {
            if (!lookupModules.TryGetValue(table, out var lookup))
            {
                lookup = workspace.modules.Where(module => !module.is_deleted && module.database_table == table)
                    .Select(module => (Guid?)module.id).FirstOrDefault();
                lookupModules[table] = lookup;
            }
            if (lookup.HasValue)
            {
                var labels = new List<string>();
                foreach (var id in ReferenceIds(kind, value))
                {
                    var option = await Reference(lookup.Value, id);
                    var display = option != null && (label.Equals(option.Page.module.alias, StringComparison.OrdinalIgnoreCase) ||
                        VisibleFields(option).Any(optionField => label.Equals(optionField.module_items.database_column, StringComparison.OrdinalIgnoreCase)))
                        ? Convert.ToString(Value(option.Row, label), CultureInfo.InvariantCulture) : null;
                    labels.Add(display ?? option?.Label ?? "Unavailable");
                }
                if (labels.Count > 0) return string.Join(", ", labels);
            }
        }
        if (string.IsNullOrWhiteSpace(item.dataenum)) return text;
        var choices = item.dataenum.Split(';', StringSplitOptions.RemoveEmptyEntries)
            .Select(option => option.Split('|', 2)).DistinctBy(option => option[0])
            .ToDictionary(option => option[0], option => option.Length == 2 ? option[1] : option[0]);
        return kind == "MULTIPLE-DROPDOWN"
            ? string.Join(", ", text.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .Select(key => choices.GetValueOrDefault(key, key)))
            : choices.GetValueOrDefault(text, text);
    }

    internal static IEnumerable<string> ReferenceIds(string? kind, object? value)
    {
        var text = Convert.ToString(value, CultureInfo.InvariantCulture);
        if (string.IsNullOrWhiteSpace(text)) return [];
        var ids = string.Equals(kind, "MULTIPLE-DROPDOWN", StringComparison.OrdinalIgnoreCase)
            ? text.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            : [text.Trim()];
        return ids.Where(LandingRecordSearch.IsRecordId).Select(CanonicalId).Distinct(StringComparer.Ordinal);
    }

    private static bool IsRecordPage(module_pages page) => page.page_type_id is 2 or 3 && page.type != "MODAL-ACTION";

    private static bool IsPrintable(string? kind) => kind?.ToUpperInvariant() is not
        ("PASSWORD" or "HIDDEN" or "FILE" or "FILE-UPLOAD" or "IMAGE" or "AUDIO" or "VIDEO" or "DOCUMENT" or "PAYMENT" or "HTML-CODE" or "SUB-MODULE");

    private static string CanonicalId(string id) => Guid.TryParse(id, out var key)
        ? key.ToString("D") : long.Parse(id, CultureInfo.InvariantCulture).ToString(CultureInfo.InvariantCulture);

    private static object? Value(DataRow row, string? column) =>
        !string.IsNullOrWhiteSpace(column) && row.Table.Columns.Contains(column) && !row.IsNull(column) ? row[column] : null;

    internal static RecordNote? Classification(DataRow row)
    {
        if (Value(row, "note") is not string note || note.Length == 0) return null;
        try { return JsonConvert.DeserializeObject<RecordNote>(note); }
        catch (JsonException) { return null; }
    }

    internal static string RichText(string html)
    {
        var paragraphs = Regex.Replace(html, @"<\s*(?:br\b[^>]*|/\s*(?:p|div|li|tr|h[1-6])\s*)>",
            "\n", RegexOptions.IgnoreCase | RegexOptions.NonBacktracking);
        return WebUtility.HtmlDecode(Regex.Replace(paragraphs, @"<[^>]*>", "", RegexOptions.NonBacktracking)).Trim();
    }

    public void Dispose() => system?.Dispose();

    private sealed record RecordData(module_pages Page, DataRow Row, string Id, string Label);
}
