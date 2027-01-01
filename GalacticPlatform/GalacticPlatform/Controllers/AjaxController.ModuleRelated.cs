using System.Data.SqlClient;
using BSAB_RegulatGen;
using Microsoft.AspNetCore.Mvc;
using ThePlatformCore.Services;

namespace ThePlatformCore.Controllers;

public partial class AjaxController
{
    private async Task<IActionResult> ModuleRelatedWorkspace(string id, string? data, string? returnUrl, Guid? relation,
        int resultPage, int pageSize, string? query, string? field, string? sort, bool descending, CancellationToken cancellationToken)
    {
        Response.Headers.CacheControl = "no-store";
        if (User.Identity?.IsAuthenticated != true) return Challenge();
        var post = HttpMethods.IsPost(Request.Method);
        if (!Guid.TryParse(id, out var moduleId) || moduleId == Guid.Empty || resultPage < 0 ||
            pageSize is not (10 or 25 or 50) || query?.Length > 100 ||
            (post && (resultPage == 0 || !Request.HasFormContentType))) return BadRequest();

        var (model, error) = ModuleSearchAccess.Open(this, null, null, refreshProfile: false, id: moduleId);
        if (error != null) return error;
        var scope = RelatedModuleScope.Find(model!.Db, moduleId, relation, data);
        if (scope == null) return NotFound();
        if (Url.IsLocalUrl(returnUrl) && !returnUrl!.Any(character => character is '\'' or '"' or '<' or '>'))
            model.ReturnUrl = returnUrl;
        model.Hiddens = [new FormValue(scope.Column, scope.RecordId)];

        if (resultPage == 0)
        {
            ViewData["RelatedScope"] = scope;
            return PartialView("ModuleRelated", model);
        }

        try
        {
            var filters = post ? await Request.ReadFormAsync(cancellationToken) : null;
            bool hasNext;
            (model.DataTable, hasNext) = await ModuleSearchRows.Load(model, resultPage, pageSize, query?.Trim(),
                field, sort, descending, cancellationToken, scope, filters);
            ViewBag.ResultPage = resultPage;
            ViewBag.ResultPageSize = pageSize;
            ViewBag.HasNextResultPage = hasNext;
            return PartialView("~/Views/Module/_SearchRows.cshtml", model);
        }
        catch (FormatException)
        {
            return BadRequest();
        }
        catch (SqlException exception)
        {
            _logger.LogWarning("Could not load related records for module {ModuleId}. SQL error {Number}.", moduleId, exception.Number);
            return StatusCode(StatusCodes.Status503ServiceUnavailable);
        }
    }
}
