using System.Text;
using System.Text.Encodings.Web;
using BSAB_RegulatGen;
using ThePlatformCore.ViewModel;

namespace ThePlatformCore.Services;

internal static class ModuleTextFilter
{
    internal static string Render(ModuleViewModel model)
    {
        var session = new Dictionary<string, object>(model.Session);
        foreach (var column in Columns(model.Module))
        {
            var key = "Search_" + column;
            if (session.TryGetValue(key, out var value) && value is string text)
                session[key] = HtmlEncoder.Default.Encode(text);
        }

        var html = "";
        Controls.FilterForm2Block(model.Module, model.Page, session, model.Form,
            model.Page.id.ToString(), ref html, model.ReturnUrl, model.DataTable);
        return html;
    }

    internal static IEnumerable<string> Columns(module module) =>
        module.module_items.Where(item => !item.is_deleted && item.control_types?.name == "SHORT-TEXT" &&
                item.data_types?.name is "Text" or "String" && IsIdentifier(item.database_column))
            .Select(item => item.database_column).Distinct(StringComparer.OrdinalIgnoreCase);

    internal static Dictionary<string, string> BuildSearch(Dictionary<string, string> fields,
        Dictionary<string, object> session, BSABEntities database)
    {
        if (!fields.TryGetValue("page", out var pageValue) || !Guid.TryParse(pageValue, out var pageId))
            return Helper.FilterSearch(fields, session, database);

        var page = database.module_pages.FirstOrDefault(item => item.id == pageId && item.page_type_id == 4);
        if (page?.module == null) return Helper.FilterSearch(fields, session, database);

        var textValues = new Dictionary<string, string>();
        foreach (var column in Columns(page.module))
        {
            if (fields.Remove(column, out var value)) textValues.Add(column, value);
        }

        var result = Helper.FilterSearch(fields, session, database);
        var whereKey = page.module.id + "SearchWhere";
        if (!result.TryGetValue(whereKey, out var where)) return result;

        var conditions = new List<string>();
        if (!string.IsNullOrWhiteSpace(where)) conditions.Add(where);
        foreach (var (column, value) in textValues)
        {
            result["Search_" + column] = value;
            if (string.IsNullOrEmpty(value)) continue;

            // The legacy results page consumes a SQL predicate from session. Encode the
            // value as Unicode bytes so it stays literal through template expansion.
            var encoded = Convert.ToHexString(Encoding.Unicode.GetBytes(value));
            conditions.Add($"CHARINDEX(CONVERT(nvarchar(max), 0x{encoded}), CONVERT(nvarchar(max), {Quote(column)})) > 0");
        }
        result[whereKey] = string.Join(" AND ", conditions);
        return result;
    }

    internal static string ContainsPattern(string text) =>
        "%" + text.Replace("~", "~~").Replace("%", "~%").Replace("_", "~_").Replace("[", "~[") + "%";

    internal static string Quote(string identifier) => "[" + identifier.Replace("]", "]]") + "]";

    internal static string? QuoteTable(string? table)
    {
        if (string.IsNullOrWhiteSpace(table)) return null;
        var parts = table.Split('.').Select(part => part.Trim().Trim('[', ']')).ToArray();
        return parts.Length <= 2 && parts.All(IsIdentifier) ? string.Join(".", parts.Select(Quote)) : null;
    }

    private static bool IsIdentifier(string? value) => !string.IsNullOrWhiteSpace(value) && value.Length <= 128;
}
