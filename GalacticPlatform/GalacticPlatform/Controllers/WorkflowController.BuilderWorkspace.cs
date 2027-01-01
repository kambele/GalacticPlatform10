using System.Data;
using System.Data.SqlClient;
using BSAB_RegulatGen;
using Microsoft.AspNetCore.Mvc;
using ThePlatformCore.Services;
using ThePlatformCore.ViewModel;

namespace ThePlatformCore.Controllers;

public partial class WorkflowController
{
    private async Task<IActionResult> OpenBuilderWorkspace(string id, string? tab, CancellationToken cancellationToken)
    {
        if (!Guid.TryParse(id, out var workflowId) || workflowId == Guid.Empty) return NotFound();
        var session = HttpContext.Session;
        if (!EntityProfileSession.HasWorkspace(session))
            return RedirectToPage("/Account/Login", new { area = "Identity", returnUrl = Request.PathBase + Request.Path + Request.QueryString });

        var database = new BSABEntities(Helper.GetSessionConnectionString(EntityProfileSession.Read(session)));
        Response.RegisterForDispose(database);
        var user = EntityProfileSession.FindUser(database, User.Identity?.Name);
        var profile = user == null ? null : EntityProfileSession.FindCurrent(database, user, session);
        if (profile?.UserProfile.profile_completed != true) return Forbid();
        var values = EntityProfileSession.Read(session, profile);
        var source = Helper.GetDataSessionConnectionString(values);
        var definition = database.modules.FirstOrDefault(item => item.slug == "process_definitions" && !item.is_deleted);
        if (definition == null) return NotFound();
        var editWorkflow = AllowedPage(definition, 2, values);
        var showWorkflow = AllowedPage(definition, 3, values);
        if (editWorkflow == null && showWorkflow == null && AllowedPage(definition, 4, values) == null) return Forbid();

        var task = database.modules.FirstOrDefault(item => item.slug == "task_definitions" && !item.is_deleted);
        definition.data_source = source;
        if (task != null) task.data_source = source;
        var editTask = AllowedPage(task, 2, values);
        var showTask = AllowedPage(task, 3, values);
        var addTask = AllowedPage(task, 1, values);

        using var connection = new SqlConnection(source);
        await connection.OpenAsync(cancellationToken);
        var workflows = await BuilderRows(connection,
            "SELECT * FROM dbo.process_definitions WHERE id = @workflow AND is_deleted = 0", workflowId, cancellationToken);
        if (workflows.Rows.Count == 0) return NotFound();
        var workflow = workflows.Rows[0];
        var taskRows = task == null ? new DataTable() : await BuilderRows(connection, """
            SELECT task.*, r.name AS builder_role_name
            FROM dbo.task_definitions AS task
            LEFT JOIN dbo.roles AS r ON r.id = task.role AND r.is_deleted = 0
            WHERE task.process_definition = @workflow AND task.is_deleted = 0
            ORDER BY task.sort_order, task.id
            """, workflowId, cancellationToken);
        var steps = taskRows.AsEnumerable().Select(row => new WorkflowBuilderStep(
            row.Field<Guid>("id"),
            Label(row, "name") ?? "Untitled task",
            Label(row, "builder_role_name") ?? (row.IsNull("role") ? "Unassigned" : "Role unavailable"),
            row.Field<bool?>("is_active") == true,
            row.Field<int?>("sort_order"))).ToList();

        WorkflowBuilderStep? step = null;
        if (Guid.TryParse(tab, out var stepId))
        {
            step = steps.Find(item => item.Id == stepId);
            if (step == null) return NotFound();
        }
        else if (!string.Equals(tab, "settings", StringComparison.OrdinalIgnoreCase))
        {
            step = steps.FirstOrDefault();
        }
        var editorRow = step == null ? workflow : taskRows.Rows[steps.IndexOf(step)];
        var editPage = step == null ? editWorkflow : editTask;
        var editorPage = editPage ?? (step == null ? showWorkflow : showTask);
        var linkedId = workflow.Field<Guid?>("module");
        var linkedModule = linkedId.HasValue ? database.modules.Where(item => item.id == linkedId && !item.is_deleted)
            .Select(item => item.name).FirstOrDefault() : null;

        return View("BuilderWorkspace", new WorkflowBuilderWorkspace(workflowId, definition.id,
            Label(workflow, "name") ?? "Untitled workflow", Label(workflow, "description"),
            linkedModule, Label(workflow, "trigger"), workflow.Field<bool?>("is_active") == true,
            steps, step, editorPage, editorRow, editPage != null, addTask, values));
    }

    private static module_pages? AllowedPage(module? module, int type, Dictionary<string, object> session) =>
        module?.module_pages.FirstOrDefault(page => page.page_type_id == type && Helper.IsInRole(session, page));

    private static string? Label(DataRow row, string column)
    {
        var value = row.Field<string>(column)?.Trim();
        return string.IsNullOrEmpty(value) ? null : value;
    }

    private static async Task<DataTable> BuilderRows(SqlConnection connection, string sql, Guid workflowId,
        CancellationToken cancellationToken)
    {
        using var command = connection.CreateCommand();
        command.CommandText = sql;
        command.Parameters.Add("@workflow", SqlDbType.UniqueIdentifier).Value = workflowId;
        using var reader = await command.ExecuteReaderAsync(cancellationToken);
        var rows = new DataTable();
        rows.Load(reader);
        return rows;
    }
}
