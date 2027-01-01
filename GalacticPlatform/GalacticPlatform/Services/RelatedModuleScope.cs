using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using BSAB_RegulatGen;

namespace ThePlatformCore.Services;

internal sealed record RelatedModuleScope(Guid Id, string Column, string RecordId)
{
    internal static RelatedModuleScope? Find(BSABEntities database, Guid moduleId, Guid? relation, string? data)
    {
        if (relation == null || string.IsNullOrEmpty(data) || data.Length > 64 ||
            !(long.TryParse(data, NumberStyles.None, CultureInfo.InvariantCulture, out var number) && number > 0) &&
            !(Guid.TryParse(data, out var key) && key != Guid.Empty)) return null;

        var column = database.module_items.Where(item => item.id == relation && item.module_id == moduleId &&
                !item.is_deleted && item.foreign_module_id != null && item.foreign_module_id != Guid.Empty)
            .Select(item => item.database_column).FirstOrDefault();
        return string.IsNullOrWhiteSpace(column) || column.Length > 128 ? null : new(relation.Value, column, data);
    }

    internal string Predicate(SqlCommand command, string table)
    {
        command.Parameters.Add("@relatedId", SqlDbType.VarChar, 64).Value = RecordId;
        return $"{table}.{ModuleTextFilter.Quote(Column)} = @relatedId";
    }
}
