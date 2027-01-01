using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using BSAB_RegulatGen;
using Microsoft.AspNetCore.Mvc;
using ThePlatformCore.Services;
using ThePlatformCore.ViewModel;

namespace ThePlatformCore.Controllers;

public partial class WorkflowController
{
    [HttpGet]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public async Task<IActionResult> Workboard(long? id, string? tab, bool embedded, CancellationToken cancellationToken)
    {
        if (id is not > 0) return id == null && ModelState.IsValid ? RedirectToAction(nameof(Index)) : NotFound();

        var session = HttpContext.Session;
        if (!EntityProfileSession.HasWorkspace(session))
            return RedirectToPage("/Account/Login", new { area = "Identity", returnUrl = Request.PathBase + Request.Path + Request.QueryString });

        var database = new BSABEntities(Helper.GetSessionConnectionString(EntityProfileSession.Read(session)));
        Response.RegisterForDispose(database);
        var user = EntityProfileSession.FindUser(database, User.Identity?.Name);
        var profile = user == null ? null : EntityProfileSession.FindCurrent(database, user, session);
        if (profile?.UserProfile.profile_completed != true)
            return RedirectToAction("ContinueSignIn", "Account", new { returnUrl = Request.PathBase + Request.Path + Request.QueryString });

        var values = EntityProfileSession.Read(session, profile);
        var accessPage = WorkflowQueueData.ProcessPage(database, values);
        if (accessPage == null) return Forbid();
        var recordId = id.Value.ToString(CultureInfo.InvariantCulture);
        var record = await ModuleSearchRows.Find(new ModuleViewModel { Module = accessPage.module, Page = accessPage, Session = values },
            recordId, null, cancellationToken);
        if (record == null) return NotFound();

        var connection = Helper.GetDataSessionConnectionString(values);
        accessPage.module.data_source = connection;
        DataRow? definition = null;
        if (Guid.TryParse(record["process_definition"].ToString(), out var definitionId))
        {
            var definitionModule = database.modules.FirstOrDefault(item => item.slug == "process_definitions" && !item.is_deleted);
            if (definitionModule != null)
            {
                definitionModule.data_source = connection;
                definition = DatabaseHelp.GetModuleDataWhereHtml(definitionModule, $"id = '{definitionId:D}'", values).AsEnumerable().FirstOrDefault();
            }
        }

        module? linkedModule = null;
        if (definition != null && Guid.TryParse(definition["module"].ToString(), out var linkedId))
        {
            linkedModule = database.modules.FirstOrDefault(item => item.id == linkedId && !item.is_deleted);
            if (linkedModule != null) linkedModule.data_source = connection;
        }

        string? status = null;
        if (long.TryParse(record["status"].ToString(), out var statusId))
        {
            var statusModule = database.modules.FirstOrDefault(item => item.slug == "process_status" && !item.is_deleted);
            if (statusModule != null)
            {
                statusModule.data_source = connection;
                status = DatabaseHelp.GetModuleDataWhereHtml(statusModule, $"id = {statusId}", values)
                    .AsEnumerable().FirstOrDefault()?["name"].ToString();
            }
        }

        ViewData["EmbeddedWorkboard"] = embedded;
        ViewData["WorkflowDefinition"] = definition?["name"].ToString();
        ViewData["WorkflowStatus"] = status;
        ViewData["WorkboardTab"] = tab;
        return View(new WorkflowViewModel
        {
            Id = recordId,
            DataRow = record,
            Module = accessPage.module,
            Page = WorkItemEditPage(accessPage.module, values),
            WorkflowModule = linkedModule,
            AppUser = profile.User,
            Db = database,
            Session = values,
            Form = new Dictionary<string, string>(),
            ReturnUrl = Url.Action(nameof(Workboard), new { id, embedded = embedded ? "true" : "false" })
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteWorkItem(long id, CancellationToken cancellationToken)
    {
        if (id <= 0) return NotFound();
        var session = HttpContext.Session;
        if (!EntityProfileSession.HasWorkspace(session)) return Forbid();
        using var database = new BSABEntities(Helper.GetSessionConnectionString(EntityProfileSession.Read(session)));
        var user = EntityProfileSession.FindUser(database, User.Identity?.Name);
        var profile = user == null ? null : EntityProfileSession.FindCurrent(database, user, session);
        if (profile?.UserProfile.profile_completed != true) return Forbid();

        var values = EntityProfileSession.Read(session, profile);
        var page = WorkflowQueueData.ProcessPage(database, values);
        if (page == null || WorkItemEditPage(page.module, values) is not { } editPage) return Forbid();
        var table = ModuleTextFilter.QuoteTable(page.module.database_table);
        if (table == null) return NotFound();
        var scope = ModuleSearchRows.SqlScopeValues(values);
        var conditions = ModuleSearchRows.VisibleRows(page, scope, table);
        if (!string.IsNullOrWhiteSpace(editPage.where_query))
            conditions.Add("(" + Helper.ParseQueryHtml(editPage.where_query, scope, null) + ")");
        conditions.Add($"{table}.[id] = @id");

        using var connection = new SqlConnection(Helper.GetDataSessionConnectionString(values));
        using var command = connection.CreateCommand();
        command.CommandText = $"UPDATE {table} SET is_deleted = 1, deleted_by = @user, date_deleted = GETDATE() WHERE {string.Join(" AND ", conditions)}";
        command.Parameters.Add("@id", SqlDbType.BigInt).Value = id;
        command.Parameters.Add("@user", SqlDbType.BigInt).Value = profile.User.id;
        await connection.OpenAsync(cancellationToken);
        return await command.ExecuteNonQueryAsync(cancellationToken) > 0 ? NoContent() : NotFound();
    }

    private static module_pages? WorkItemEditPage(module process, Dictionary<string, object> session) =>
        process.module_pages.FirstOrDefault(page => page.page_type_id == 2 && page.type != "MODAL-ACTION" && Helper.IsInRole(session, page));
}
