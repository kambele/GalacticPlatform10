using System.Data;
using System.Globalization;
using BSAB_RegulatGen;
using ThePlatformCore.ViewModel;

namespace ThePlatformCore.Services;

internal static class WorkboardTaskData
{
    internal sealed record Entry(DataRow Row, WorkboardTaskStep Step);

    internal static IReadOnlyList<Entry> Load(BSABEntities database, module taskModule, Dictionary<string, object> session,
        long processId, long? taskId = null)
    {
        var connection = Helper.GetDataSessionConnectionString(session);
        taskModule.data_source = connection;
        var predicate = taskId.HasValue ? $"process = {processId} AND id = {taskId.Value}" : $"process = {processId}";
        var rows = DatabaseHelp.GetModuleDataWhereHtml(taskModule, predicate, session).AsEnumerable()
            .OrderBy(row => Number(row, "sort_order") ?? long.MaxValue).ThenBy(row => Number(row, "id")!.Value).ToList();
        if (rows.Count == 0) return [];

        var roleIds = rows.Select(row => Number(row, "role")).OfType<long>().Distinct().ToList();
        var roles = roleIds.Count == 0 ? new Dictionary<long, string>() :
            Helper.GetQueryDataTable($"SELECT CAST(id AS bigint) AS id, name FROM dbo.roles WHERE is_deleted = 0 AND id IN ({string.Join(",", roleIds)})",
                connection).AsEnumerable().ToDictionary(row => Number(row, "id")!.Value, row => row["name"].ToString() ?? "");
        var assigneeIds = rows.Select(row => Number(row, "assigned_to")).OfType<long>().Distinct().ToList();
        var assignees = assigneeIds.Count == 0 ? new Dictionary<long, string>() :
            database.users.Where(account => assigneeIds.Contains(account.id)).ToList().ToDictionary(account => account.id, Helper.GetUsername);
        var statusModule = database.modules.FirstOrDefault(item => item.slug == "process_status" && !item.is_deleted);
        var statuses = new Dictionary<long, DataRow>();
        if (statusModule != null)
        {
            statusModule.data_source = connection;
            statuses = DatabaseHelp.GetModuleDataWhereHtml(statusModule, "", session).AsEnumerable().ToDictionary(row => Number(row, "id")!.Value);
        }

        return rows.Select(row =>
        {
            var assigned = Number(row, "assigned_to");
            var statusId = Number(row, "status");
            var status = statusId is long key ? statuses.GetValueOrDefault(key) : null;
            var id = Number(row, "id")!.Value;
            var name = row["name"].ToString();
            var step = new WorkboardTaskStep(id, string.IsNullOrWhiteSpace(name) ? $"Task #{id}" : name,
                assigned, assigned is long person ? assignees.GetValueOrDefault(person) : null,
                Number(row, "role") is long role ? roles.GetValueOrDefault(role) : null,
                statusId, status?["name"].ToString() ?? "Unclassified", status?["theme"].ToString() ?? "secondary");
            return new Entry(row, step);
        }).ToList();
    }

    internal static object? Value(DataRow row, string name) =>
        row.Table.Columns.Contains(name) && !row.IsNull(name) ? row[name] : null;

    internal static string? Text(DataRow row, string name) =>
        Convert.ToString(Value(row, name), CultureInfo.InvariantCulture)?.Trim() is { Length: > 0 } value ? value : null;

    internal static long? Number(DataRow row, string name) =>
        long.TryParse(Text(row, name), NumberStyles.Integer, CultureInfo.InvariantCulture, out var value) ? value : null;
}
