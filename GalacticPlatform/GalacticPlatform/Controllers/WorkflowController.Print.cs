using System.Data.SqlClient;
using System.Globalization;
using BSAB_RegulatGen;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Net.Http.Headers;
using ThePlatformCore.Services;
using ThePlatformCore.ViewModel;

namespace ThePlatformCore.Controllers;

public partial class WorkflowController
{
    [HttpGet]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public async Task<IActionResult> PrintWorkboard(long id, CancellationToken cancellationToken)
    {
        Response.Headers.CacheControl = "private, no-store";
        if (id <= 0) return NotFound();
        var session = HttpContext.Session;
        if (!EntityProfileSession.HasWorkspace(session)) return Forbid();
        using var database = new BSABEntities(Helper.GetSessionConnectionString(EntityProfileSession.Read(session)));
        var user = EntityProfileSession.FindUser(database, User.Identity?.Name);
        var profile = user == null ? null : EntityProfileSession.FindCurrent(database, user, session);
        if (profile?.UserProfile.profile_completed != true) return Forbid();

        var values = EntityProfileSession.Read(session, profile);
        var page = WorkflowQueueData.ProcessPage(database, values);
        if (page == null) return Forbid();

        try
        {
            var process = await ModuleSearchRows.Find(new ModuleViewModel { Module = page.module, Page = page, Session = values },
                id.ToString(CultureInfo.InvariantCulture), null, cancellationToken);
            if (process == null) return NotFound();

            var workflow = await new WorkflowPrintReader(database, values, cancellationToken).Read(id, process);
            var workspaceName = session.GetString("WorkspaceDisplayName") ?? session.GetString("SYSTEM_SETTING_APPLICATION_NAME");
            var entity = profile.Entity.entity_name ?? profile.Entity.registered_name;
            var name = (profile.User.first_name + " " + profile.User.last_name).Trim();
            var issuedBy = name.Length > 0 ? name : profile.User.username ?? "System user";
            var pdf = ModuleRecordPdf.Write(workflow, workspaceName ?? "GalacticPlatform", entity, issuedBy,
                DateTimeOffset.UtcNow, cancellationToken);
            var reference = string.Concat(workflow.Reference.Take(85).Select(character =>
                char.IsLetterOrDigit(character) || character is '-' or '_' ? character : '-')).Trim('-');
            var disposition = new ContentDispositionHeaderValue("inline");
            disposition.SetHttpFileName($"Workflow-{(reference.Length > 0 ? reference : workflow.Id)}.pdf");
            Response.Headers.ContentDisposition = disposition.ToString();
            Response.Headers.XContentTypeOptions = "nosniff";
            return File(pdf, "application/pdf");
        }
        catch (SqlException exception)
        {
            _logger.LogWarning("Workflow printout for {ProcessId} could not load. SQL error {Number}.", id, exception.Number);
            return StatusCode(StatusCodes.Status503ServiceUnavailable, "The workflow printout could not be loaded. Try again.");
        }
    }
}
