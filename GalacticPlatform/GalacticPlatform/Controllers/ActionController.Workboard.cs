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

        var taskModule = database.modules.FirstOrDefault(item => item.slug == "tasks" && !item.is_deleted);
        if (taskModule == null) return NotFound();
        var tasks = WorkboardTaskData.Load(database, taskModule, values, processId, detailOnly ? requestedTask : null);
        if (tasks.Count == 0)
            return detailOnly ? NotFound() : PartialView("~/Views/Workflow/_WorkboardTasks.cshtml", new WorkboardTaskSequence([], null, null));

        var steps = tasks.Select(task => task.Step).ToList();
        var currentTaskId = WorkboardTaskData.Number(process, "current_task");
        var recorded = steps.FirstOrDefault(step => step.Id == currentTaskId);
        var current = recorded is { IsOpen: true } ? recorded :
            steps.FirstOrDefault(step => step.IsOpen && step.AssignedTo == profile.User.id) ??
            steps.FirstOrDefault(step => step.IsOpen) ?? recorded ?? steps[0];
        var selected = steps.FirstOrDefault(step => step.Id == requestedTask) ?? current;
        var selectedRow = tasks.First(task => task.Step.Id == selected.Id).Row;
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
}
