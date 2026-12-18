using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Text.RegularExpressions;
using BSAB_RegulatGen;

namespace ThePlatformCore.Services;

internal sealed record ModuleHealthCheck(string Label, string Detail, string Status);
internal sealed record ModuleHealthReport(Guid Id, string Name, string Table, bool TableExists,
    IReadOnlyList<ModuleHealthCheck> Checks, IReadOnlyList<string> Additions, bool CanDeploy, string? Message = null);
internal sealed record ModuleSchemaColumn(string Name, string Type, string Definition);

internal static class ModuleSchemaDeployment
{
    private static readonly StringComparer Names = StringComparer.OrdinalIgnoreCase;
    private static readonly Regex Identifier = new(@"\A[A-Za-z_][A-Za-z0-9_]{0,99}\z", RegexOptions.CultureInvariant);
    private static readonly Regex TypeSyntax = new(@"\A([a-z0-9]+)(?:\((max|[0-9]+)(?:,([0-9]+))?\))?\z", RegexOptions.CultureInvariant);
    private static readonly HashSet<string> SimpleTypes = new(StringComparer.Ordinal)
    {
        "bigint", "int", "smallint", "tinyint", "bit", "date", "datetime", "smalldatetime", "money", "smallmoney",
        "real", "uniqueidentifier", "text", "ntext", "image", "xml"
    };
    private static readonly Dictionary<string, string> DefaultTypes = new(Names)
    {
        ["Text"] = "nvarchar(max)", ["String"] = "nvarchar(255)", ["Integer"] = "bigint", ["Decimal"] = "decimal(18,2)",
        ["Boolean"] = "bit", ["Date"] = "date", ["DateTime"] = "datetime", ["Guid"] = "uniqueidentifier"
    };

    internal static async Task<ModuleHealthReport> Run(module module, bool sharedTable, string connectionString,
        bool deploy, CancellationToken cancellationToken)
    {
        var checks = new List<ModuleHealthCheck>();
        var guid = module.unique_type == 2;
        var name = module.name ?? module.slug ?? "Module";
        var table = module.database_table ?? "";
        var safeTable = Identifier.IsMatch(table);
        var columns = BaseColumns(guid, module.module_type_id == 4);
        var reserved = columns.Keys.ToHashSet(Names);
        var configured = new HashSet<string>(Names);
        if (!safeTable) checks.Add(new("Table name", "Deployment requires a simple dbo table name.", "error"));
        if (sharedTable) checks.Add(new("Table ownership", "Another module already uses this table.", "error"));
        if (module.module_type_id is not (2 or 3 or 4))
            checks.Add(new("Module type", "This module uses a managed table. Its schema is maintained through system tools.", "warning"));
        if (module.unique_type is not (null or 1 or 2))
            checks.Add(new("Record key", "The configured record key type is unsupported.", "error"));

        var fields = module.module_items.Where(item => !item.is_deleted).OrderBy(item => item.sort_order).ToList();
        foreach (var field in fields)
        {
            var column = field.database_column ?? "";
            if (!Identifier.IsMatch(column) || !configured.Add(column))
            {
                checks.Add(new("Field definition", $"Check the missing, invalid or repeated column for {field.name ?? "a field"}.", "error"));
                continue;
            }
            if (reserved.Contains(column)) continue;
            var type = ResolveType(field.data_types?.code, field.data_types?.name, field.length);
            if (type == null)
            {
                checks.Add(new(column, "Select a supported SQL data type and length.", "error"));
                continue;
            }
            columns.Add(column, new ModuleSchemaColumn(column, type, type + " NULL"));
        }
        if (fields.Count == 0) checks.Add(new("Fields", "No module fields have been configured.", "warning"));
        var pages = module.module_pages.ToList();
        if (!pages.Any(page => page.page_type_id == 4))
            checks.Add(new("Search page", "Add a search page to browse the module's records.", "warning"));
        foreach (var page in pages)
        {
            if (page.module_page_items.Where(item => !item.is_deleted && item.is_show)
                .GroupBy(item => (item.row ?? 1, item.col ?? 1)).Any(slot => slot.Count() > 1))
                checks.Add(new("Page layout", $"{page.name} has controls that start at the same grid position.", "warning"));
        }
        if (!string.IsNullOrWhiteSpace(module.alias) && !columns.ContainsKey(module.alias))
            checks.Add(new("Record label", $"'{module.alias}' does not match a configured column.", "warning"));

        using var connection = new SqlConnection(connectionString);
        await connection.OpenAsync(cancellationToken);
        checks.Add(new("SQL connection", "The selected workspace database is reachable.", "pass"));

        using var transaction = deploy ? connection.BeginTransaction(IsolationLevel.Serializable) : null;
        if (deploy && safeTable)
        {
            using var locked = Command(connection, transaction, """
                DECLARE @status int;
                EXEC @status = sp_getapplock @Resource = @resource, @LockMode = 'Exclusive',
                    @LockOwner = 'Transaction', @LockTimeout = 5000;
                SELECT @status;
                """);
            locked.Parameters.Add("@resource", SqlDbType.NVarChar, 255).Value = "GalacticPlatform schema dbo." + table.ToUpperInvariant();
            if ((int)(await locked.ExecuteScalarAsync(cancellationToken))! < 0)
                checks.Add(new("Deployment lock", "Another schema operation is running. Try again.", "error"));
        }

        var existing = safeTable ? await Inspect(connection, transaction, table, cancellationToken) : null;
        var exists = existing != null;
        if (exists && existing!.Count == 0)
            checks.Add(new("SQL table", "A database object with this name exists but is not a table.", "error"));
        else if (exists)
            checks.Add(new("SQL table", "The module table exists.", "pass"));
        else if (safeTable)
            checks.Add(new("SQL table", "The module table has not been created.", "warning"));

        var additions = new List<ModuleSchemaColumn>();
        foreach (var expected in columns.Values)
        {
            if (existing == null || !existing.TryGetValue(expected.Name, out var actual))
            {
                if (exists && Names.Equals(expected.Name, "id"))
                    checks.Add(new("Record key", "The existing table has no id column.", "error"));
                else additions.Add(expected);
                continue;
            }

            if (!Compatible(expected.Type, actual.Type) &&
                !(Names.Equals(expected.Name, "id") && !guid && !module.unique_type.HasValue && actual.Type == "int"))
                checks.Add(new(expected.Name, $"Database type is {actual.Type}; configuration expects {expected.Type}.", "error"));
            if (Names.Equals(expected.Name, "id") && (actual.Nullable || !actual.IsPrimaryKey))
                checks.Add(new("Record key", "The id column must be a non-null primary key.", "error"));
        }
        if (additions.Count > 0 && exists)
            checks.Add(new("Missing columns", additions.Count == 1 ? "1 column is ready to add." : $"{additions.Count} columns are ready to add.", "warning"));
        if (exists && additions.Count == 0 && !checks.Any(check => check.Status == "error"))
            checks.Add(new("Schema", "The configured columns match the deployed table.", "pass"));

        var allowed = module.module_type_id is 2 or 3 or 4 && checks.All(check => check.Status != "error");
        string? message = null;
        if (deploy && allowed)
        {
            var target = "[dbo]." + ModuleTextFilter.Quote(table);
            if (!exists)
            {
                var definitions = additions.Select(column => $"{ModuleTextFilter.Quote(column.Name)} {column.Definition}");
                using var create = Command(connection, transaction, $"CREATE TABLE {target} ({string.Join(", ", definitions)})");
                await create.ExecuteNonQueryAsync(cancellationToken);
            }
            else if (additions.Count > 0)
            {
                var definitions = additions.Select(column => $"{ModuleTextFilter.Quote(column.Name)} {column.Definition}");
                using var alter = Command(connection, transaction, $"ALTER TABLE {target} ADD {string.Join(", ", definitions)}");
                await alter.ExecuteNonQueryAsync(cancellationToken);
            }
            transaction!.Commit();
            message = additions.Count == 0 ? "The module schema is already current." : !exists
                ? "Deployment created the module table." : additions.Count == 1 ? "Deployment added 1 column."
                : $"Deployment added {additions.Count} columns.";
            if (additions.Count > 0)
            {
                checks.RemoveAll(check => check.Label is "SQL table" or "Missing columns");
                checks.Add(new("SQL table", "The module table exists.", "pass"));
                checks.Add(new("Schema", "The configured columns match the deployed table.", "pass"));
                additions.Clear();
                exists = true;
            }
        }

        return new ModuleHealthReport(module.id, name, table, exists, checks, additions.Select(item => item.Name).ToList(), allowed && additions.Count > 0, message);
    }

    private static async Task<Dictionary<string, (string Type, bool Nullable, bool IsPrimaryKey)>?> Inspect(
        SqlConnection connection, SqlTransaction? transaction, string table, CancellationToken cancellationToken)
    {
        using var command = Command(connection, transaction, """
            SELECT object_id, type FROM sys.objects WHERE schema_id = SCHEMA_ID(N'dbo') AND name = @table;
            SELECT c.name, TYPE_NAME(c.system_type_id), c.max_length, c.precision, c.scale, c.is_nullable,
                CONVERT(bit, CASE WHEN EXISTS (
                    SELECT 1 FROM sys.indexes i JOIN sys.index_columns ic
                        ON ic.object_id = i.object_id AND ic.index_id = i.index_id
                    WHERE i.object_id = c.object_id AND i.is_primary_key = 1 AND ic.column_id = c.column_id
                    AND (SELECT COUNT(*) FROM sys.index_columns key_columns WHERE key_columns.object_id = i.object_id
                        AND key_columns.index_id = i.index_id AND key_columns.key_ordinal > 0) = 1
                ) THEN 1 ELSE 0 END)
            FROM sys.columns c WHERE c.object_id = OBJECT_ID(N'dbo.' + QUOTENAME(@table), N'U');
            """);
        command.Parameters.Add("@table", SqlDbType.NVarChar, 128).Value = table;
        using var reader = await command.ExecuteReaderAsync(cancellationToken);
        if (!await reader.ReadAsync(cancellationToken)) return null;
        var result = new Dictionary<string, (string, bool, bool)>(Names);
        if (reader.GetString(1).Trim() != "U") return result;
        await reader.NextResultAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            var type = reader.GetString(1);
            var length = reader.GetInt16(2);
            var precision = reader.GetByte(3);
            var scale = reader.GetByte(4);
            var described = type switch
            {
                "varchar" or "varbinary" or "binary" or "char" => $"{type}({(length == -1 ? "max" : length.ToString(CultureInfo.InvariantCulture))})",
                "nvarchar" or "nchar" => $"{type}({(length == -1 ? "max" : (length / 2).ToString(CultureInfo.InvariantCulture))})",
                "decimal" or "numeric" => $"decimal({precision},{scale})",
                "datetime2" or "datetimeoffset" or "time" => $"{type}({scale})",
                "float" => $"float({precision})",
                _ => type
            };
            result.Add(reader.GetString(0), (described, reader.GetBoolean(5), reader.GetBoolean(6)));
        }
        return result;
    }

    private static Dictionary<string, ModuleSchemaColumn> BaseColumns(bool guid, bool childData)
    {
        var columns = new Dictionary<string, ModuleSchemaColumn>(Names)
        {
            ["id"] = guid ? new("id", "uniqueidentifier", "uniqueidentifier NOT NULL PRIMARY KEY DEFAULT NEWID()")
                : new("id", "bigint", "bigint IDENTITY(1,1) NOT NULL PRIMARY KEY")
        };
        foreach (var (name, type, declaration) in new (string, string, string?)[]
        {
            ("note", "varchar(max)", null),
            (childData ? "module" : "child_module", "uniqueidentifier", null),
            (childData ? "data" : "child_data", "bigint", null),
            ("entity_id", "bigint", null), ("is_deleted", "bit", "bit NOT NULL DEFAULT (0)"), ("is_sync", "bit", "bit NOT NULL DEFAULT (1)"),
            ("date_created", "datetime", "datetime NOT NULL DEFAULT (GETDATE())"), ("created_by", "bigint", null),
            ("date_updated", "datetime", null), ("updated_by", "bigint", null),
            ("date_deleted", "datetime", null), ("deleted_by", "bigint", null)
        })
            columns.Add(name, new ModuleSchemaColumn(name, type, declaration ?? type + " NULL"));
        return columns;
    }

    private static string? ResolveType(string? code, string? label, string? length)
    {
        if (string.IsNullOrWhiteSpace(code))
            code = label is "Text" or "String" && !string.IsNullOrWhiteSpace(length) ? "nvarchar([length])"
                : label != null ? DefaultTypes.GetValueOrDefault(label) : null;
        if (code == null) return null;
        var filled = code.ToLowerInvariant().Replace("[length]", length?.ToLowerInvariant() ?? "");
        if (filled.Contains("[]", StringComparison.Ordinal)) return null;
        var match = TypeSyntax.Match(string.Concat(filled.Where(character => character is not ('[' or ']') && !char.IsWhiteSpace(character))));
        if (!match.Success) return null;
        var type = match.Groups[1].Value;
        var argument = match.Groups[2].Value;
        var second = match.Groups[3].Value;
        if (SimpleTypes.Contains(type)) return argument.Length == 0 ? type : null;
        if (type is "nvarchar" or "varchar" or "nchar" or "char" or "varbinary" or "binary")
        {
            if (argument == "max") return type is "nvarchar" or "varchar" or "varbinary" ? $"{type}(max)" : null;
            var limit = type is "nvarchar" or "nchar" ? 4000 : 8000;
            return second.Length == 0 && int.TryParse(argument, out var size) && size >= 1 && size <= limit ? $"{type}({size})" : null;
        }
        if (type is "decimal" or "numeric")
        {
            if (argument.Length == 0) return "decimal(18,0)";
            if (int.TryParse(argument, out var precision) && precision is >= 1 and <= 38 &&
                (second.Length == 0 || int.TryParse(second, out _)))
            {
                var scale = second.Length == 0 ? 0 : int.Parse(second, CultureInfo.InvariantCulture);
                if (scale >= 0 && scale <= precision) return $"decimal({precision},{scale})";
            }
            return null;
        }
        if (type is "datetime2" or "datetimeoffset" or "time")
            return argument.Length == 0 ? $"{type}(7)"
                : second.Length == 0 && int.TryParse(argument, out var scale) && scale is >= 0 and <= 7 ? $"{type}({scale})" : null;
        if (type == "float")
            return argument.Length == 0 ? "float(53)"
                : second.Length == 0 && int.TryParse(argument, out var precision) && precision is >= 1 and <= 53 ? (precision <= 24 ? "real" : "float(53)") : null;
        return null;
    }

    private static bool Compatible(string expected, string actual)
    {
        if (Names.Equals(expected, actual)) return true;
        var type = TypeSyntax.Match(expected);
        var stored = TypeSyntax.Match(actual);
        return type.Groups[1].Value is "varchar" or "nvarchar" or "varbinary" &&
            type.Groups[1].Value == stored.Groups[1].Value &&
            (stored.Groups[2].Value == "max" || int.TryParse(stored.Groups[2].Value, out var storedSize) &&
                int.TryParse(type.Groups[2].Value, out var size) && storedSize >= size);
    }

    private static SqlCommand Command(SqlConnection connection, SqlTransaction? transaction, string query) =>
        new(query, connection, transaction) { CommandTimeout = 30 };
}
