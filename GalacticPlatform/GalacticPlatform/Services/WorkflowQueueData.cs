using System.Data;
using System.Data.SqlClient;
using BSAB_RegulatGen;
using ThePlatformCore.ViewModel;

namespace ThePlatformCore.Services;

internal static class WorkflowQueueData
{
    internal static readonly IReadOnlyDictionary<string, string> Columns = new Dictionary<string, string>
    {
        ["reference"] = "Reference",
        ["name"] = "Name",
        ["type"] = "Type",
        ["created"] = "Created on",
        ["assignee"] = "Assigned to",
        ["status"] = "Status"
    };

    internal static string StateClass(string? name) => name?.ToLowerInvariant() switch
    {
        "open" => " work-state-open",
        "cancelled" => " work-state-cancelled",
        "completed" => " work-state-completed",
        "on hold" => " work-state-hold",
        "returned" => " work-state-returned",
        _ => ""
    };

    private static readonly IReadOnlyDictionary<string, string> Expressions = new Dictionary<string, string>
    {
        ["reference"] = "processes.reference",
        ["name"] = "processes.name",
        ["type"] = "definition.name",
        ["created"] = "processes.created_on",
        ["assignee"] = "assignee.label",
        ["status"] = "status.name"
    };

    private const string Source = """
        FROM dbo.processes
        LEFT JOIN dbo.process_definitions AS definition ON definition.id = processes.process_definition AND definition.is_deleted = 0
        LEFT JOIN dbo.users AS account ON account.id = processes.assigned_to AND account.is_deleted = 0
        LEFT JOIN dbo.process_status AS status ON status.id = processes.status AND status.is_deleted = 0
        CROSS APPLY (VALUES (COALESCE(NULLIF(LTRIM(RTRIM(CONCAT(account.first_name, ' ', account.last_name))), ''), account.username))) AS assignee(label)
        """;

    internal static async Task<WorkflowQueuePanel?> Open(BSABEntities database, Dictionary<string, object> session, long userId,
        WorkflowQueueFilter filter, bool embedded, ILogger logger, CancellationToken cancellationToken)
    {
        var page = database.module_pages.FirstOrDefault(item =>
            item.module.slug == "processes" && !item.module.is_deleted && item.page_type_id == 4);
        if (page == null) return new(filter, [], [], 0, embedded, Unavailable: true);
        if (!Helper.IsInRole(session, page)) return null;
        try
        {
            return await Load(page, session, userId, filter, embedded, cancellationToken);
        }
        catch (SqlException exception)
        {
            logger.LogWarning("Could not load workflow work items. SQL error {Number}.", exception.Number);
            return new(filter, [], [], 0, embedded, Unavailable: true);
        }
    }

    internal static module_pages? ProcessPage(BSABEntities database, Dictionary<string, object> session)
    {
        var pages = database.module_pages.Where(item => item.module.slug == "processes" && !item.module.is_deleted &&
            (item.page_type_id == 4 || item.page_type_id == 3 || item.page_type_id == 2 && item.type != "MODAL-ACTION"))
            .OrderByDescending(item => item.page_type_id).ToList();
        var search = pages.FirstOrDefault(item => item.page_type_id == 4);
        return search == null
            ? pages.FirstOrDefault(item => Helper.IsInRole(session, item))
            : Helper.IsInRole(session, search) ? search : null;
    }

    internal static WorkflowQueueFilter Filter(WorkflowQueueQuery query, bool mine)
    {
        var search = query.WorkSearch?.Trim() ?? "";
        var sort = query.WorkSort != null && Columns.ContainsKey(query.WorkSort) ? query.WorkSort : "created";
        var field = query.WorkField != null && Columns.ContainsKey(query.WorkField) ? query.WorkField : "";
        return new(mine, query.WorkStatus is >= 0 ? query.WorkStatus : null, search.Length <= 100 ? search : search[..100], field,
            sort, !string.Equals(query.WorkOrder, "asc", StringComparison.OrdinalIgnoreCase), Math.Max(query.WorkPage, 1),
            query.WorkSize is 25 or 50 ? query.WorkSize : 10);
    }

    private static async Task<WorkflowQueuePanel> Load(module_pages page, Dictionary<string, object> session, long userId,
        WorkflowQueueFilter filter, bool embedded, CancellationToken cancellationToken)
    {
        var conditions = ModuleSearchRows.VisibleRows(page, ModuleSearchRows.SqlScopeValues(session), "[processes]");
        using var connection = new SqlConnection(Helper.GetDataSessionConnectionString(session));
        using var command = connection.CreateCommand();
        if (filter.Mine)
        {
            conditions.Add("processes.assigned_to = @user");
            command.Parameters.Add("@user", SqlDbType.BigInt).Value = userId;
        }
        if (filter.Search.Length > 0)
        {
            var fields = filter.Field == "" ? Expressions.Keys : new[] { filter.Field };
            var matches = fields.Select(key => key == "created"
                ? "(CONVERT(nvarchar(19), processes.created_on, 120) LIKE @search ESCAPE N'~' OR CONVERT(nvarchar(11), processes.created_on, 106) LIKE @search ESCAPE N'~')"
                : $"UPPER({Expressions[key]}) LIKE UPPER(@search) ESCAPE N'~'");
            conditions.Add("(" + string.Join(" OR ", matches) + ")");
            command.Parameters.Add("@search", SqlDbType.NVarChar, 202).Value = ModuleTextFilter.ContainsPattern(filter.Search);
        }

        var where = string.Join(" AND ", conditions);
        command.CommandText = $"""
            WITH Matched AS (
                SELECT status.id, COUNT_BIG(*) AS total
                {Source}
                WHERE {where}
                GROUP BY status.id
            )
            SELECT COALESCE(active.id, 0), COALESCE(active.name, 'Unclassified'), COALESCE(matched.total, 0)
            FROM (SELECT id, name FROM dbo.process_status WHERE is_deleted = 0) AS active
            FULL JOIN Matched AS matched ON matched.id = active.id
            ORDER BY CASE WHEN active.id IS NULL THEN 1 ELSE 0 END, active.id;
            """;

        await connection.OpenAsync(cancellationToken);
        var statuses = new List<WorkflowQueueStatus>();
        using (var reader = await command.ExecuteReaderAsync(cancellationToken))
        {
            while (await reader.ReadAsync(cancellationToken))
                statuses.Add(new(reader.GetInt64(0), reader.GetString(1), reader.GetInt64(2)));
        }

        var activeStatus = statuses.FirstOrDefault(item => item.Id == filter.Status);
        var total = activeStatus?.Count ?? statuses.Sum(item => item.Count);
        var lastPage = total == 0 ? 1 : (total - 1) / filter.Size + 1;
        filter = filter with { Status = activeStatus?.Id, Page = (int)Math.Min(filter.Page, lastPage) };
        if (total == 0) return new(filter, statuses, [], 0, embedded);

        if (filter.Status == 0)
            conditions.Add("status.id IS NULL");
        else if (filter.Status.HasValue)
        {
            conditions.Add("status.id = @status");
            command.Parameters.Add("@status", SqlDbType.BigInt).Value = filter.Status.Value;
        }
        var direction = filter.Descending ? "DESC" : "ASC";
        command.CommandText = $"""
            SELECT processes.id, processes.reference, processes.name, definition.name, processes.created_on, assignee.label, status.name
            {Source}
            WHERE {string.Join(" AND ", conditions)}
            ORDER BY {Expressions[filter.Sort]} {direction}, processes.id {direction}
            OFFSET @skip ROWS FETCH NEXT @size ROWS ONLY;
            """;
        command.Parameters.Add("@skip", SqlDbType.BigInt).Value = (filter.Page - 1L) * filter.Size;
        command.Parameters.Add("@size", SqlDbType.Int).Value = filter.Size;

        var items = new List<WorkflowQueueItem>(filter.Size);
        using var records = await command.ExecuteReaderAsync(cancellationToken);
        while (await records.ReadAsync(cancellationToken))
            items.Add(new(records.GetInt64(0), Text(records, 1), Text(records, 2), Text(records, 3),
                records.IsDBNull(4) ? null : records.GetDateTime(4), Text(records, 5), Text(records, 6)));
        return new(filter, statuses, items, total, embedded);
    }

    private static string? Text(SqlDataReader reader, int ordinal) =>
        reader.IsDBNull(ordinal) ? null : reader.GetString(ordinal).Trim();
}
