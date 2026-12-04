using System.Data.Common;
using System.Data.SqlClient;

namespace ThePlatformCore.Data;

internal static class WorkspaceSqlConnection
{
    internal const string SessionKey = "ConnectionStringIdentity";

    internal static string Format(SqlConnectionStringBuilder sql)
    {
        // Legacy query helpers recognize a SQL connection string by its Server= prefix.
        var formatted = new DbConnectionStringBuilder
        {
            ["Server"] = sql.DataSource,
            ["Database"] = sql.InitialCatalog
        };

        foreach (string key in sql.Keys)
        {
            if (key is not ("Data Source" or "Initial Catalog") && sql.ShouldSerialize(key))
                formatted[key] = sql[key];
        }

        return formatted.ConnectionString;
    }
}
