using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using BSAB_RegulatGen;

namespace ThePlatformCore.Services;

internal static class RelatedModuleFilters
{
    private static readonly string[] DateFormats = ["yyyy-MM-dd", "yyyy-MM-dd HH:mm", "dd/MM/yyyy", "dd/MM/yyyy HH:mm", "yyyy-MM-ddTHH:mm"];

    internal static void Add(SqlCommand command, List<string> conditions, module module, string table, IFormCollection form)
    {
        foreach (var item in module.module_items.Where(item => !item.is_deleted &&
                     !string.IsNullOrWhiteSpace(item.database_column) && item.database_column.Length <= 128))
        {
            var name = item.database_column;
            var field = $"{table}.{ModuleTextFilter.Quote(name)}";
            switch (item.control_types?.name)
            {
                case "MODULE" or "DROPDOWN" or "MULTIPLE-DROPDOWN":
                    var choices = form[name + "[]"].Where(value => !string.IsNullOrEmpty(value)).Distinct().ToArray();
                    if (choices.Length == 0) break;
                    if (choices.Length > 50 || choices.Any(value => value!.Length > 4000)) throw new FormatException();
                    var parameters = choices.Select(value => Parameter(command, value!));
                    conditions.Add($"{field} IN ({string.Join(", ", parameters)})");
                    break;
                case "DATE" or "DATETIME":
                    AddDate(command, conditions, field, form[name + "1"], upper: false);
                    AddDate(command, conditions, field, form[name + "2"], upper: true);
                    break;
                case "SHORT-TEXT" when item.data_types?.name is "Integer" or "Decimal":
                    AddNumber(command, conditions, field, form[name + "1"], ">=");
                    AddNumber(command, conditions, field, form[name + "2"], "<=");
                    break;
                case "SHORT-TEXT" when item.data_types?.name is "Text" or "String":
                    var value = form[name].ToString().Trim();
                    if (value.Length == 0) break;
                    if (value.Length > 100) throw new FormatException();
                    var pattern = Parameter(command, ModuleTextFilter.ContainsPattern(value));
                    conditions.Add($"UPPER(CONVERT(nvarchar(max), {field})) LIKE UPPER({pattern}) ESCAPE N'~'");
                    break;
            }
        }
    }

    private static void AddDate(SqlCommand command, List<string> conditions, string field, string? input, bool upper)
    {
        if (string.IsNullOrWhiteSpace(input)) return;
        if (!DateTime.TryParseExact(input, DateFormats, CultureInfo.InvariantCulture, DateTimeStyles.AllowWhiteSpaces, out var value))
            throw new FormatException();
        var wholeDay = upper && !input.Contains(':') && value.Date < DateTime.MaxValue.Date;
        var comparison = wholeDay ? "<" : upper ? "<=" : ">=";
        var parameter = Parameter(command, wholeDay ? value.AddDays(1) : value, SqlDbType.DateTime2);
        conditions.Add($"{field} {comparison} {parameter}");
    }

    private static void AddNumber(SqlCommand command, List<string> conditions, string field, string? input, string comparison)
    {
        if (string.IsNullOrWhiteSpace(input)) return;
        if (!decimal.TryParse(input, NumberStyles.Number, CultureInfo.InvariantCulture, out var value)) throw new FormatException();
        conditions.Add($"{field} {comparison} {Parameter(command, value)}");
    }

    private static string Parameter(SqlCommand command, object value, SqlDbType? type = null)
    {
        if (command.Parameters.Count >= 2000) throw new FormatException();
        var name = "@filter" + command.Parameters.Count;
        var parameter = new SqlParameter(name, value);
        if (type.HasValue) parameter.SqlDbType = type.Value;
        command.Parameters.Add(parameter);
        return name;
    }
}
