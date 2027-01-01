using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Text.Json;
using BSAB_RegulatGen;
using ThePlatformCore.ViewModel;

namespace ThePlatformCore.Services;

internal static class LandingRecordSearch
{
    private const int PageSize = 20;

    internal static IQueryable<module> Modules(BSABEntities database) =>
        database.modules.Where(item => !item.is_deleted && item.system_component.HasValue &&
            item.module_types.module_type_name == "Functional Module" && item.slug != null && item.slug != "" &&
            database.system_components.Any(area => area.id == item.system_component && !area.is_deleted));

    internal static async Task<LandingRecordResults> Find(BSABEntities database, Dictionary<string, object> session,
        string query, Guid? afterModule, string? afterRecord, ILogger logger, CancellationToken cancellationToken,
        int pageSize = PageSize)
    {
        var modules = Modules(database).OrderBy(item => item.name).ThenBy(item => item.id).ToList();
        var start = afterModule.HasValue ? modules.FindIndex(item => item.id == afterModule.Value) : 0;
        if (start < 0) return new([], false, false);

        var matches = new List<LandingRecordMatch>(pageSize + 1);
        var incomplete = false;
        var scope = ModuleSearchRows.SqlScopeValues(session);
        using var connection = new SqlConnection(Helper.GetDataSessionConnectionString(session));
        await connection.OpenAsync(cancellationToken);
        for (var index = start; index < modules.Count && matches.Count <= pageSize; index++)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var module = modules[index];
            var table = ModuleTextFilter.QuoteTable(module.database_table);
            var page = module.module_pages.FirstOrDefault(item => item.page_type_id == 4);
            if (table == null || page == null || !Helper.IsInRole(session, page)) continue;
            var fields = Fields(page);
            if (fields.Count == 0) continue;

            try
            {
                var cursor = module.id == afterModule ? afterRecord : null;
                matches.AddRange(await FindInModule(connection, module, page, table, fields, scope, query, cursor,
                    pageSize + 1 - matches.Count, cancellationToken));
            }
            catch (SqlException exception)
            {
                logger.LogWarning("Could not search landing records for module {ModuleId}. SQL error {Number}.", module.id, exception.Number);
                incomplete = true;
                if (connection.State != ConnectionState.Open) break;
            }
        }

        var hasNext = matches.Count > pageSize;
        if (hasNext) matches.RemoveAt(pageSize);
        return new(matches, hasNext, incomplete);
    }

    internal static IReadOnlyList<module_items> Fields(module_pages page) =>
        ModuleSearchRows.Columns(page, includeLongText: true)
            .Where(item => item.control_types?.name?.ToUpperInvariant() is not
                ("PASSWORD" or "HIDDEN" or "FILE" or "FILE-UPLOAD" or "IMAGE" or "AUDIO" or "VIDEO"))
            .ToList();

    internal static bool IsRecordId(string? value) =>
        value is { Length: > 0 and <= 64 } &&
        (long.TryParse(value, NumberStyles.None, CultureInfo.InvariantCulture, out var number) && number > 0 ||
         Guid.TryParse(value, out var id) && id != Guid.Empty);

    private static async Task<List<LandingRecordMatch>> FindInModule(SqlConnection connection, module module, module_pages page,
        string table, IReadOnlyList<module_items> fields, Dictionary<string, object> session,
        string query, string? cursor, int take, CancellationToken cancellationToken)
    {
        var conditions = ModuleSearchRows.VisibleRows(page, session, table);
        using var command = connection.CreateCommand();
        command.CommandTimeout = 8;
        command.Parameters.Add("@take", SqlDbType.Int).Value = take;
        command.Parameters.Add("@query", SqlDbType.NVarChar, 100).Value = query;
        if (cursor != null)
        {
            conditions.Add($"{table}.[id] > @cursor");
            command.Parameters.Add("@cursor", SqlDbType.VarChar, 64).Value = cursor;
        }

        var columns = string.Join(",\n", fields.Select((field, index) =>
            $"({index}, {ModuleSearchRows.DisplayExpression(table, field, fullText: true)} COLLATE Latin1_General_100_CI_AS_SC)"));
        var label = fields.FirstOrDefault(item =>
            string.Equals(item.database_column, module.alias, StringComparison.OrdinalIgnoreCase));
        var labelExpression = label == null ? "NULL" : $"LEFT({ModuleSearchRows.DisplayExpression(table, label)}, 160)";

        command.CommandText = $"""
            SELECT TOP (@take) CONVERT(varchar(64), {table}.[id]), {labelExpression}, hits.[json]
            FROM {table}
            CROSS APPLY (
                SELECT item.[ordinal],
                       CONCAT(CASE WHEN hitpos.[position] > 49 THEN N'…' END,
                              SUBSTRING(item.[text], excerpt.[start], LEN(@query) + 96),
                              CASE WHEN LEN(item.[text]) >= excerpt.[start] + LEN(@query) + 96 THEN N'…' END) AS [text]
                FROM (VALUES {columns}) AS item([ordinal], [text])
                CROSS APPLY (VALUES (CHARINDEX(@query, item.[text]))) AS hitpos([position])
                CROSS APPLY (VALUES (CASE WHEN hitpos.[position] > 49 THEN hitpos.[position] - 48 ELSE 1 END)) AS excerpt([start])
                WHERE hitpos.[position] > 0
                ORDER BY item.[ordinal]
                FOR JSON PATH
            ) AS hits([json])
            WHERE {string.Join(" AND ", conditions)} AND NULLIF(hits.[json], N'[]') IS NOT NULL
            ORDER BY {table}.[id]
            """;

        var matches = new List<LandingRecordMatch>(take);
        using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            var id = reader.GetString(0);
            if (!IsRecordId(id)) continue;
            using var hit = JsonDocument.Parse(reader.GetString(2));
            var items = hit.RootElement.EnumerateArray()
                .Select(value => new LandingFieldMatch(fields[value.GetProperty("ordinal").GetInt32()].name ?? "Field",
                    value.GetProperty("text").GetString() ?? "")).ToArray();
            var title = reader.IsDBNull(1) ? null : reader.GetString(1);
            matches.Add(new(module.id, module.name ?? module.slug, id,
                string.IsNullOrWhiteSpace(title) ? "Record #" + id : title, items));
        }
        return matches;
    }
}
