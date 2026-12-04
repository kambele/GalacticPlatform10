using System.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using ThePlatformCore.Data;

namespace ThePlatformCore.Middleware;

internal sealed class IdentityDatabaseSelectionMiddleware(RequestDelegate next)
{
    public async Task InvokeAsync(HttpContext context, ApplicationDbContext identityDbContext)
    {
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

        await next(context);
    }
}
