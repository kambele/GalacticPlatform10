using System.Data.SqlClient;
using Microsoft.AspNetCore.Mvc;
using ThePlatformCore.Services;

namespace ThePlatformCore.Controllers;

public partial class ModuleController
{
    [HttpPost]
    [ValidateAntiForgeryToken]
    [RequestSizeLimit(8 * 1024 * 1024)]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public IActionResult ExportSearchExcel([FromBody] SearchExcelTable? table)
    {
        if (table?.Columns is not { Length: > 0 and <= 1024 } columns ||
            table.Rows is not { Length: > 0 and <= 50 } rows ||
            columns.Any(text => text == null || text.Length > 32767) ||
            rows.Any(row => row == null || row.Length != columns.Length || row.Any(text => text?.Length > 32767)))
            return BadRequest();

        return File(ModuleWorkbook.WriteResults(columns, rows), ModuleWorkbook.MediaType, "results.xlsx");
    }

    private async Task<IActionResult> DetailsPreview(Guid moduleId, string recordId, CancellationToken cancellationToken)
    {
        if (!LandingRecordSearch.IsRecordId(recordId)) return BadRequest();
        var (model, error) = ModuleSearchAccess.Open(this, null, null, id: moduleId);
        if (error != null) return error;

        try
        {
            var preview = await ModuleSearchAccess.Preview(model!, recordId, cancellationToken);
            if (preview == null) return NotFound();
            ViewData["Title"] = model!.Module.name;
            ViewData["StandaloneRecordPreview"] = true;
            return View("~/Views/LandingPage/Record.cshtml", preview);
        }
        catch (SqlException exception)
        {
            _logger.LogWarning("Record details for module {ModuleId} could not load. SQL error {Number}.", moduleId, exception.Number);
            return StatusCode(StatusCodes.Status503ServiceUnavailable);
        }
    }

    [HttpGet]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public IActionResult Search(string name, string? menu, bool launch = false, bool embedded = false)
    {
        var (model, error) = ModuleSearchAccess.Open(this, name, menu);
        ViewData["LaunchSearch"] = launch || embedded;
        ViewData["EmbeddedSearch"] = embedded;
        return error ?? View(model);
    }

    [HttpGet]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public async Task<IActionResult> SearchCount(string? name, CancellationToken cancellationToken,
        Guid? moduleId = null, Guid? relation = null, string? data = null)
    {
        var related = moduleId.HasValue || relation.HasValue || data != null;
        if (related && (moduleId == null || moduleId == Guid.Empty || relation == null || data == null))
            return BadRequest();

        var (model, error) = ModuleSearchAccess.Open(this, name, null, refreshProfile: false, id: moduleId);
        if (error != null) return error;
        var scope = related ? RelatedModuleScope.Find(model!.Db, model.Module.id, relation, data) : null;
        if (related && scope == null) return NotFound();

        try
        {
            return Json(new { count = await ModuleSearchRows.Count(model!, cancellationToken, scope) });
        }
        catch (SqlException exception)
        {
            _logger.LogWarning("Could not count search rows for module {ModuleId}. SQL error {Number}.", model!.Module.id, exception.Number);
            return StatusCode(StatusCodes.Status503ServiceUnavailable);
        }
    }

    [HttpGet]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public IActionResult SearchFilters(string name, string? menu, Guid? relation, string? data)
    {
        var (model, error) = ModuleSearchAccess.Open(this, name, menu, refreshProfile: relation == null);
        if (error != null) return error;
        if (relation != null || data != null)
        {
            var scope = RelatedModuleScope.Find(model!.Db, model.Module.id, relation, data);
            if (scope == null) return NotFound();
            model.Session.Remove(model.Module.id + "SearchWhere");
            ViewData["RelatedScope"] = scope;
        }
        return PartialView("_SearchFilters", model);
    }

    [HttpGet]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public IActionResult SearchCreate(string name, string? menu)
    {
        var (model, error) = ModuleSearchAccess.Open(this, name, menu);
        if (error != null) return error;
        return model!.Module.module_pages.Any(item => item.page_type_id == 1)
            ? PartialView("_SearchCreate", model)
            : NotFound();
    }

    [HttpGet]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public async Task<IActionResult> SearchRows(string name, string? menu, int resultPage = 1, int pageSize = 10,
        string? q = null, string? field = null, string? sort = null, bool descending = false, CancellationToken cancellationToken = default)
    {
        var (model, error) = ModuleSearchAccess.Open(this, name, menu);
        if (error != null) return error;
        if (resultPage < 1 || pageSize is not (10 or 25 or 50) || q?.Length > 100) return BadRequest();

        try
        {
            bool hasNext;
            (model!.DataTable, hasNext) = await ModuleSearchRows.Load(model, resultPage, pageSize,
                q?.Trim(), field, sort, descending, cancellationToken);
            ViewBag.ResultPage = resultPage;
            ViewBag.ResultPageSize = pageSize;
            ViewBag.HasNextResultPage = hasNext;
            return PartialView("_SearchRows", model);
        }
        catch (SqlException exception)
        {
            _logger.LogWarning("Could not load search rows for module {ModuleId}. SQL error {Number}.", model!.Module.id, exception.Number);
            return StatusCode(StatusCodes.Status503ServiceUnavailable);
        }
    }
}

public sealed record SearchExcelTable(string[]? Columns, string?[][]? Rows);
