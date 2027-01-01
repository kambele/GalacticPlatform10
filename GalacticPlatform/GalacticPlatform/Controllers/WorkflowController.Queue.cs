using BSAB_RegulatGen;
using Microsoft.AspNetCore.Mvc;
using ThePlatformCore.Services;
using ThePlatformCore.ViewModel;

namespace ThePlatformCore.Controllers;

public partial class WorkflowController
{
    [HttpGet]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public Task<IActionResult> Index([FromQuery] WorkflowQueueQuery work, CancellationToken cancellationToken) =>
        OpenQueue(work, mine: false, cancellationToken);

    [HttpGet]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public Task<IActionResult> My([FromQuery] WorkflowQueueQuery work, CancellationToken cancellationToken) =>
        OpenQueue(work, mine: true, cancellationToken);

    private async Task<IActionResult> OpenQueue(WorkflowQueueQuery query, bool mine, CancellationToken cancellationToken)
    {
        var session = HttpContext.Session;
        var destination = Request.PathBase + Request.Path + Request.QueryString;
        if (!EntityProfileSession.HasWorkspace(session))
            return RedirectToPage("/Account/Login", new { area = "Identity", returnUrl = destination });
        using var database = new BSABEntities(session.GetString("ConnectionString"));
        var user = EntityProfileSession.FindUser(database, User.Identity?.Name);
        var profile = user == null ? null : EntityProfileSession.FindCurrent(database, user, session);
        if (profile?.UserProfile.profile_completed != true)
            return RedirectToAction("ContinueSignIn", "Account", new { returnUrl = destination });

        var values = EntityProfileSession.Read(session, profile);
        var queue = await WorkflowQueueData.Open(database, values, profile.User.id,
            WorkflowQueueData.Filter(query, mine), embedded: false, _logger, cancellationToken);
        return queue == null ? Forbid() : View("Queue", new WorkflowQueueWorkspace(values, queue));
    }
}
