using System.Data.Entity.Core.EntityClient;
using System.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using ThePlatformCore.Data;
using ThePlatformCore.Services;

namespace ThePlatformCore.Middleware;

internal sealed class IdentityDatabaseSelectionMiddleware(RequestDelegate next)
{
    public async Task InvokeAsync(HttpContext context, ApplicationDbContext identityDbContext)
    {
        if (context.Request.Path.StartsWithSegments("/Identity/Account/Manage") &&
            !EntityProfileSession.HasWorkspace(context.Session))
        {
            var destination = context.Request.PathBase + context.Request.Path + context.Request.QueryString;
            var login = context.Request.PathBase.Add(new PathString("/Identity/Account/Login"));
            context.Response.Redirect(login + QueryString.Create("returnUrl", destination));
            return;
        }

        var connectionString = context.Session.GetString(WorkspaceSqlConnection.SessionKey);
        if (!string.IsNullOrWhiteSpace(connectionString))
        {
            if (connectionString.StartsWith("Data Source=", StringComparison.OrdinalIgnoreCase))
            {
                connectionString = WorkspaceSqlConnection.Format(new SqlConnectionStringBuilder(connectionString));
                context.Session.SetString(WorkspaceSqlConnection.SessionKey, connectionString);
            }

            identityDbContext.Database.SetConnectionString(connectionString);
        }

        var modelConnection = context.Session.GetString("ConnectionString");
        if (!string.IsNullOrWhiteSpace(modelConnection))
        {
            var entity = new EntityConnectionStringBuilder(modelConnection);
            var sql = new SqlConnectionStringBuilder(entity.ProviderConnectionString);
            if (!sql.MultipleActiveResultSets)
            {
                // Restore the workspace setting required by other legacy module views.
                sql.MultipleActiveResultSets = true;
                entity.ProviderConnectionString = sql.ConnectionString;
                context.Session.SetString("ConnectionString", entity.ConnectionString);
            }
        }

        await next(context);
    }
}
