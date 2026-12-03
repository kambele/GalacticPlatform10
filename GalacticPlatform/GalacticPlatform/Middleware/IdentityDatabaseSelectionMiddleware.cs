using Microsoft.EntityFrameworkCore;
using ThePlatformCore.Data;

namespace ThePlatformCore.Middleware;

internal sealed class IdentityDatabaseSelectionMiddleware(RequestDelegate next)
{
    public async Task InvokeAsync(HttpContext context, ApplicationDbContext identityDbContext)
    {
        var connectionString = context.Session.GetString("ConnectionStringIdentity");
        if (!string.IsNullOrWhiteSpace(connectionString))
        {
            identityDbContext.Database.SetConnectionString(connectionString);
        }

        await next(context);
    }
}
