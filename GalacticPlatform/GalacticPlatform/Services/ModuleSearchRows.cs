using System.Data;
using System.Data.SqlClient;
using BSAB_RegulatGen;
using ThePlatformCore.ViewModel;

namespace ThePlatformCore.Services;

internal static class ModuleSearchRows
{
    internal static IReadOnlyList<module_items> Columns(module_pages page, bool includeLongText = false) =>
        page.module_page_items.Where(item => item.is_show && item.control_types?.name is not null &&
                (includeLongText ? !item.is_deleted : item.control_types.name != "LONG-TEXT"))
            .OrderBy(item => item.row).Select(item => item.module_items)
            .Where(item => item != null && !item.is_deleted && IsIdentifier(item.database_column))
            .DistinctBy(item => item.database_column, StringComparer.OrdinalIgnoreCase).ToList();

    internal static async Task<(DataTable Rows, bool HasNext)> Load(ModuleViewModel model, int page, int size,
        string? query, string? field, string? sort, bool descending, CancellationToken cancellationToken,
        RelatedModuleScope? relation = null, IFormCollection? filters = null, string? viewPredicate = null)
    {
        var table = ModuleTextFilter.QuoteTable(model.Module.database_table);
        var columns = Columns(model.Page);
        var selected = columns.FirstOrDefault(item => string.Equals(item.database_column, field, StringComparison.OrdinalIgnoreCase));
        var ordering = columns.FirstOrDefault(item => string.Equals(item.database_column, sort, StringComparison.OrdinalIgnoreCase));

        // Preserve the stored page rules and submitted module filters used by the original search.
        var scope = viewPredicate == null ? model.Session : SqlScopeValues(model.Session);
        var conditions = VisibleRows(model.Page, scope, table!);
        AddScope(conditions, viewPredicate, scope);
        if (relation == null && model.Session.TryGetValue(model.Module.id + "SearchWhere", out var savedFilter))
            AddScope(conditions, savedFilter?.ToString(), model.Session);

        using var connection = new SqlConnection(Helper.GetDataSessionConnectionString(model.Session));
        using var command = connection.CreateCommand();
        if (relation != null)
        {
            conditions.Add(relation.Predicate(command, table!));
            if (filters != null) RelatedModuleFilters.Add(command, conditions, model.Module, table!, filters);
        }
        if (!string.IsNullOrEmpty(query) && columns.Count > 0)
        {
            var fields = selected == null ? columns : new[] { selected };
            var matches = fields.Select(column => $"UPPER({DisplayExpression(table!, column)}) LIKE UPPER(@query) ESCAPE N'~'");
            conditions.Add("(" + string.Join(" OR ", matches) + ")");
            command.Parameters.Add("@query", SqlDbType.NVarChar, 202).Value = ModuleTextFilter.ContainsPattern(query);
        }

        var direction = descending ? "DESC" : "ASC";
        var order = $"{table}.[id] {direction}";
        if (ordering != null && !string.Equals(ordering.database_column, "id", StringComparison.OrdinalIgnoreCase))
        {
            var sortColumn = ordering.data_types?.name is "Integer" or "Decimal" or "Date" or "DateTime" or "Boolean" && ordering.control_types?.name != "MODULE"
                ? $"{table}.{ModuleTextFilter.Quote(ordering.database_column)}"
                : DisplayExpression(table!, ordering);
            order = $"{sortColumn} {direction}, {table}.[id] {direction}";
        }

        command.CommandText = $"""
            SELECT {table}.*
            FROM {table}
            WHERE {string.Join(" AND ", conditions)}
            ORDER BY {order}
            OFFSET @skip ROWS FETCH NEXT @take ROWS ONLY
            """;
        command.Parameters.Add("@skip", SqlDbType.BigInt).Value = (page - 1L) * size;
        command.Parameters.Add("@take", SqlDbType.Int).Value = size + 1;

        await connection.OpenAsync(cancellationToken);
        using var reader = await command.ExecuteReaderAsync(cancellationToken);
        var rows = new DataTable();
        rows.Load(reader);
        var hasNext = rows.Rows.Count > size;
        if (hasNext) rows.Rows.RemoveAt(size);
        return (rows, hasNext);
    }

    internal static async Task<long> Count(ModuleViewModel model, CancellationToken cancellationToken, RelatedModuleScope? relation = null)
    {
        var table = ModuleTextFilter.QuoteTable(model.Module.database_table)!;
        var conditions = VisibleRows(model, table);
        using var connection = new SqlConnection(Helper.GetDataSessionConnectionString(model.Session));
        using var command = connection.CreateCommand();
        command.CommandTimeout = 8;
        if (relation != null) conditions.Add(relation.Predicate(command, table));
        command.CommandText = $"SELECT COUNT_BIG(*) FROM {table} WHERE {string.Join(" AND ", conditions)}";
        await connection.OpenAsync(cancellationToken);
        return (long)(await command.ExecuteScalarAsync(cancellationToken))!;
    }

    internal static async Task<DataRow?> Find(ModuleViewModel model, string recordId, string? viewPredicate,
        CancellationToken cancellationToken)
    {
        var table = ModuleTextFilter.QuoteTable(model.Module.database_table)!;
        var scopeValues = SqlScopeValues(model.Session);
        var conditions = VisibleRows(model.Page, scopeValues, table);
        AddScope(conditions, viewPredicate, scopeValues);
        conditions.Add($"{table}.[id] = @id");

        using var connection = new SqlConnection(Helper.GetDataSessionConnectionString(model.Session));
        using var command = connection.CreateCommand();
        command.CommandText = $"SELECT TOP (1) {table}.* FROM {table} WHERE {string.Join(" AND ", conditions)}";
        command.Parameters.Add("@id", SqlDbType.VarChar, 64).Value = recordId;
        await connection.OpenAsync(cancellationToken);
        using var reader = await command.ExecuteReaderAsync(CommandBehavior.SingleRow, cancellationToken);
        var rows = new DataTable();
        rows.Load(reader);
        return rows.Rows.Count == 0 ? null : rows.Rows[0];
    }

    private static List<string> VisibleRows(ModuleViewModel model, string table) => VisibleRows(model.Page, model.Session, table);

    internal static Dictionary<string, object> SqlScopeValues(Dictionary<string, object> session) =>
        session.ToDictionary(item => item.Key, item => (object)(item.Value.ToString() ?? "").Replace("'", "''"));

    internal static List<string> VisibleRows(module_pages page, Dictionary<string, object> session, string table)
    {
        var conditions = new List<string> { $"{table}.[is_deleted] = 0" };
        AddScope(conditions, page.where_query, session);
        return conditions;
    }

    private static void AddScope(List<string> conditions, string? predicate, Dictionary<string, object> session)
    {
        if (!string.IsNullOrWhiteSpace(predicate))
            conditions.Add("(" + Helper.ParseQueryHtml(predicate, session, null) + ")");
    }

    internal static string DisplayExpression(string table, module_items column, bool fullText = false)
    {
        var source = $"{table}.{ModuleTextFilter.Quote(column.database_column)}";
        var type = fullText ? "nvarchar(max)" : "nvarchar(4000)";
        var text = $"TRY_CONVERT({type}, {source})";
        var related = column.module1;
        if (column.control_types?.name != "MODULE" || related == null || !IsIdentifier(related.alias))
            return text;
        var lookupTable = ModuleTextFilter.QuoteTable(related.database_table);
        if (lookupTable == null) return text;

        var label = ModuleTextFilter.Quote(related.alias);
        return $"COALESCE((SELECT TOP (1) TRY_CONVERT({type}, lookup.{label}) FROM {lookupTable} AS lookup WHERE lookup.[id] = {source}), {text})";
    }

    private static bool IsIdentifier(string? value) => !string.IsNullOrWhiteSpace(value) && value.Length <= 128;
}
