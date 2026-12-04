using BSAB_RegulatGen;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace ThePlatformCore.Services;

public sealed class AdministrationAccess : IAsyncAuthorizationFilter, IDisposable
{
    internal BSABEntities Database { get; private set; } = null!;
    internal user Administrator { get; private set; } = null!;

    public async Task OnAuthorizationAsync(AuthorizationFilterContext context)
    {
        var request = context.HttpContext;
        if (request.User.Identity?.IsAuthenticated != true)
        {
            context.Result = new ChallengeResult();
            return;
        }

        var session = request.Session;
        var username = request.User.Identity.Name;
        if (!EntityProfileSession.HasWorkspace(session) || !EntityProfileSession.HasSelection(session, username))
        {
            context.Result = new ForbidResult();
            return;
        }

        Database = new BSABEntities(session.GetString("ConnectionString"));
        var administrator = await System.Data.Entity.QueryableExtensions.FirstOrDefaultAsync(
            Database.users.Where(item => !item.is_deleted && item.username == username), request.RequestAborted);
        if (administrator?.is_admin != true ||
            EntityProfileSession.FindCurrent(Database, administrator, session)?.UserProfile.profile_completed != true)
        {
            context.Result = new ForbidResult();
            return;
        }

        Administrator = administrator;
    }

    public void Dispose() => Database?.Dispose();
}
