using System.Data;
using System.Globalization;
using BSAB_RegulatGen;
using Microsoft.AspNetCore.Mvc;
using ThePlatformCore.Services;
using ThePlatformCore.ViewModel;

namespace ThePlatformCore.Controllers;

public partial class ActionController
{
    private async Task<IActionResult> GetWorkboardTasks(string? data, string? returnUrl, CancellationToken cancellationToken)
    {
        Response.Headers.CacheControl = "no-store";
        if (!long.TryParse(data, out var processId) || processId <= 0) return BadRequest();
        var detailOnly = Request.Query["detail"] == "true";
        var requestedTask = long.TryParse(Request.Query["task"], out var taskId) && taskId > 0 ? taskId : (long?)null;
        if (detailOnly && requestedTask == null) return BadRequest();

        var session = HttpContext.Session;
        if (!EntityProfileSession.HasWorkspace(session)) return Forbid();
        var database = new BSABEntities(Helper.GetSessionConnectionString(EntityProfileSession.Read(session)));
        Response.RegisterForDispose(database);
        var user = EntityProfileSession.FindUser(database, User.Identity?.Name);
        var profile = user == null ? null : EntityProfileSession.FindCurrent(database, user, session);
        if (profile?.UserProfile.profile_completed != true) return Forbid();

        var values = EntityProfileSession.Read(session, profile);
        var accessPage = WorkflowQueueData.ProcessPage(database, values);
        if (accessPage == null) return Forbid();
        var process = await ModuleSearchRows.Find(new ModuleViewModel { Module = accessPage.module, Page = accessPage, Session = values },
            processId.ToString(CultureInfo.InvariantCulture), null, cancellationToken);
        if (process == null) return NotFound();

        var connection = Helper.GetDataSessionConnectionString(values);
        var taskModule = database.modules.FirstOrDefault(item => item.slug == "tasks" && !item.is_deleted);
        if (taskModule == null) return NotFound();
        taskModule.data_source = connection;
        var predicate = detailOnly ? $"process = {processId} AND id = {requestedTask}" : $"process = {processId}";
        var rows = DatabaseHelp.GetModuleDataWhereHtml(taskModule, predicate, values).AsEnumerable()
            .OrderBy(row => WorkboardNumber(row, "sort_order") ?? long.MaxValue).ThenBy(row => row.Field<long>("id")).ToList();
        if (rows.Count == 0)
            return detailOnly ? NotFound() : PartialView("~/Views/Workflow/_WorkboardTasks.cshtml", new WorkboardTaskSequence([], null, null));

        var roleIds = rows.Select(row => WorkboardNumber(row, "role")).OfType<long>().Distinct().ToList();
        var roles = roleIds.Count == 0 ? new Dictionary<long, string>() :
            Helper.GetQueryDataTable($"SELECT CAST(id AS bigint) AS id, name FROM dbo.roles WHERE is_deleted = 0 AND id IN ({string.Join(",", roleIds)})",
                connection).AsEnumerable().ToDictionary(row => row.Field<long>("id"), row => row["name"].ToString() ?? "");
        var assigneeIds = rows.Select(row => WorkboardNumber(row, "assigned_to")).OfType<long>().Distinct().ToList();
        var assignees = assigneeIds.Count == 0 ? new Dictionary<long, string>() :
            database.users.Where(account => assigneeIds.Contains(account.id)).ToList().ToDictionary(account => account.id, Helper.GetUsername);
        var statusModule = database.modules.FirstOrDefault(item => item.slug == "process_status" && !item.is_deleted);
        var statuses = new Dictionary<long, DataRow>();
        if (statusModule != null)
        {
            statusModule.data_source = connection;
            statuses = DatabaseHelp.GetModuleDataWhereHtml(statusModule, "", values).AsEnumerable().ToDictionary(row => row.Field<long>("id"));
        }

        var steps = rows.Select(row =>
        {
            var assigned = WorkboardNumber(row, "assigned_to");
            var statusId = WorkboardNumber(row, "status");
            var status = statusId is long key ? statuses.GetValueOrDefault(key) : null;
            var id = row.Field<long>("id");
            var name = row["name"].ToString();
            return new WorkboardTaskStep(id, string.IsNullOrWhiteSpace(name) ? $"Task #{id}" : name,
                assigned, assigned is long person ? assignees.GetValueOrDefault(person) : null,
                WorkboardNumber(row, "role") is long role ? roles.GetValueOrDefault(role) : null,
                statusId, status?["name"].ToString() ?? "Unclassified", status?["theme"].ToString() ?? "secondary");
        }).ToList();

        var currentTaskId = WorkboardNumber(process, "current_task");
        var recorded = steps.FirstOrDefault(step => step.Id == currentTaskId);
        var current = recorded is { IsOpen: true } ? recorded :
            steps.FirstOrDefault(step => step.IsOpen && step.AssignedTo == profile.User.id) ??
            steps.FirstOrDefault(step => step.IsOpen) ?? recorded ?? steps[0];
        var selected = steps.FirstOrDefault(step => step.Id == requestedTask) ?? current;
        var selectedRow = rows.First(row => row.Field<long>("id") == selected.Id);
        var context = new ModuleViewModel
        {
            Module = taskModule,
            Db = database,
            Session = values,
            AppUser = profile.User,
            Form = new Dictionary<string, string>(),
            ReturnUrl = Url.IsLocalUrl(returnUrl) ? returnUrl : Url.Action("Workboard", "Workflow", new { id = processId })
        };
        var panel = new WorkboardTaskPanel(context, process, selectedRow, selected);
        return detailOnly
            ? PartialView("~/Views/Workflow/_WorkboardTask.cshtml", panel)
            : PartialView("~/Views/Workflow/_WorkboardTasks.cshtml", new WorkboardTaskSequence(steps, panel, current.Id));
    }

    private static long? WorkboardNumber(DataRow row, string name) =>
        row.Table.Columns.Contains(name) && long.TryParse(row[name].ToString(), out var value) ? value : null;
}
