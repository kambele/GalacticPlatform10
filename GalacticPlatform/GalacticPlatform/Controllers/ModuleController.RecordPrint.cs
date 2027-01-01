using System.Data.SqlClient;
using BSAB_RegulatGen;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Net.Http.Headers;
using ThePlatformCore.Services;

namespace ThePlatformCore.Controllers;

public partial class ModuleController
{
    [HttpGet]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public async Task<IActionResult> PrintRecord(Guid moduleId, string? data, Guid? page, CancellationToken cancellationToken)
    {
        Response.Headers.CacheControl = "private, no-store";
        if (moduleId == Guid.Empty || page == Guid.Empty || !LandingRecordSearch.IsRecordId(data)) return BadRequest();
        var session = HttpContext.Session;
        if (!EntityProfileSession.HasWorkspace(session)) return Forbid();
        using var workspace = new BSABEntities(Helper.GetSessionConnectionString(EntityProfileSession.Read(session)));
        var user = EntityProfileSession.FindUser(workspace, User.Identity?.Name);
        var profile = user == null ? null : EntityProfileSession.FindCurrent(workspace, user, session);
        if (profile?.UserProfile.profile_completed != true) return Forbid();

        try
        {
            using var reader = new ModuleRecordPrintReader(workspace, EntityProfileSession.Read(session, profile), cancellationToken);
            var printing = await reader.Read(moduleId, data!, page);
            if (printing == null) return NotFound();

            var workspaceName = session.GetString("WorkspaceDisplayName") ?? session.GetString("SYSTEM_SETTING_APPLICATION_NAME");
            var name = (profile.User.first_name + " " + profile.User.last_name).Trim();
            var issuedBy = name.Length > 0 ? name : profile.User.username ?? "System user";
            var issuingProfile = profile.Entity.entity_name ?? profile.Entity.registered_name;
            var pdf = ModuleRecordPdf.Write(printing, workspaceName ?? "GalacticPlatform", issuingProfile,
                issuedBy, DateTimeOffset.UtcNow, cancellationToken);
            var reference = string.Concat(printing.Main.Reference.Take(85).Select(character =>
                char.IsLetterOrDigit(character) || character is '-' or '_' ? character : '-')).Trim('-');
            var filename = $"Record-{(reference.Length > 0 ? reference : printing.Main.Id)}.pdf";
            var disposition = new ContentDispositionHeaderValue("inline");
            disposition.SetHttpFileName(filename);
            Response.Headers.ContentDisposition = disposition.ToString();
            Response.Headers.XContentTypeOptions = "nosniff";
            return File(pdf, "application/pdf");
        }
        catch (SqlException exception)
        {
            _logger.LogWarning("Record printout for module {ModuleId} could not load. SQL error {Number}.", moduleId, exception.Number);
            return StatusCode(StatusCodes.Status503ServiceUnavailable, "The record printout could not be loaded. Try again.");
        }
    }
}
