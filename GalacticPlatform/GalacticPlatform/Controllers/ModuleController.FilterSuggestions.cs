using BSAB_RegulatGen;
using Microsoft.AspNetCore.Mvc;
using System.Data;
using System.Data.SqlClient;
using ThePlatformCore.Services;

namespace ThePlatformCore.Controllers;

public partial class ModuleController
{
    [HttpGet]
    [ResponseCache(Location = ResponseCacheLocation.None, NoStore = true)]
    public async Task<IActionResult> FilterSuggestions(Guid id, Guid pageId, string? column, string? q,
        CancellationToken cancellationToken, Guid? relation = null, string? data = null)
    {
        var term = q?.Trim() ?? "";
        if (term.Length > 100) return BadRequest();
        if (id == Guid.Empty || pageId == Guid.Empty || string.IsNullOrWhiteSpace(column)) return BadRequest();

        var session = HttpContext.Session;
        if (!EntityProfileSession.HasWorkspace(session) || !EntityProfileSession.HasSelection(session, User.Identity?.Name))
            return Forbid();

        using var database = new BSABEntities(session.GetString("ConnectionString"));
        var user = EntityProfileSession.FindUser(database, User.Identity?.Name);
        var profile = user == null ? null : EntityProfileSession.FindCurrent(database, user, session);
        if (profile?.UserProfile.profile_completed != true) return Forbid();

        var page = database.module_pages.FirstOrDefault(item => item.id == pageId && item.module_id == id &&
            item.page_type_id == 4 && !item.module.is_deleted);
        if (page == null) return NotFound();

        if (relation == null) EntityProfileSession.Select(session, profile);
        var values = EntityProfileSession.Read(session, profile);
        if (!Helper.IsInRole(values, page)) return Forbid();

        var field = ModuleTextFilter.Columns(page.module).FirstOrDefault(name =>
            string.Equals(name, column, StringComparison.OrdinalIgnoreCase));
        var table = ModuleTextFilter.QuoteTable(page.module.database_table);
        if (table == null || field == null) return NotFound();
        if (term.Length < 2) return Json(Array.Empty<string>());

        var quotedField = ModuleTextFilter.Quote(field);
        var scope = "";
        if (!string.IsNullOrWhiteSpace(page.where_query))
        {
            // Search pages can supply their own trusted, database-configured row predicate.
            var scopeValues = values.ToDictionary(entry => entry.Key, entry => (object)entry.Value.ToString()!.Replace("'", "''"));
            scope = $" AND ({Helper.ParseQueryHtml(page.where_query, scopeValues, null)})";
        }

        using var connection = new SqlConnection(session.GetString("ConnectionStringIdentity"));
        using var command = connection.CreateCommand();
        if (relation != null || data != null)
        {
            var related = RelatedModuleScope.Find(database, id, relation, data);
            if (related == null) return NotFound();
            scope += " AND " + related.Predicate(command, table);
        }
        command.CommandTimeout = 5;
        command.CommandText = $"""
            SELECT DISTINCT TOP (15) CONVERT(nvarchar(4000), {quotedField}) AS suggestion
            FROM {table}
            WHERE [is_deleted] = 0 AND LEN(CONVERT(nvarchar(max), {quotedField})) BETWEEN 1 AND 4000
              AND UPPER(CONVERT(nvarchar(max), {quotedField})) LIKE UPPER(@pattern) ESCAPE N'~'{scope}
            ORDER BY suggestion
            """;
        command.Parameters.Add("@pattern", SqlDbType.NVarChar, 202).Value = ModuleTextFilter.ContainsPattern(term);

        var matches = new List<string>();
        try
        {
            await connection.OpenAsync(cancellationToken);
            using var reader = await command.ExecuteReaderAsync(cancellationToken);
            while (await reader.ReadAsync(cancellationToken))
                matches.Add(reader.GetString(0));
        }
        catch (SqlException exception)
        {
            _logger.LogWarning("Filter suggestions could not be loaded for module {ModuleId}. SQL error {Number}.", id, exception.Number);
            return StatusCode(StatusCodes.Status503ServiceUnavailable);
        }
        return Json(matches);
    }
}
