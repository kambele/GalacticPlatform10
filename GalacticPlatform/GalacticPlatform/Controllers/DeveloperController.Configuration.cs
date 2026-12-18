using System.Data;
using System.Data.Entity.Infrastructure;
using System.Data.SqlClient;
using BSAB_RegulatGen;
using Microsoft.AspNetCore.Mvc;
using ThePlatformCore.Services;

namespace ThePlatformCore.Controllers;

public sealed partial class DeveloperController
{
    [HttpGet("Workspace/Configuration.xlsx")]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public IActionResult ExportWorkspaceExcel(bool template = false)
    {
        if (!Licensed) return Forbid();
        return File(new ModuleConfigurationWorkbook(Database).Export(null, template), ModuleWorkbook.MediaType,
            template ? "galactic-module-template.xlsx" : "galactic-modules.xlsx");
    }

    [HttpGet("{id:guid}/Workspace/Configuration.xlsx")]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public IActionResult ExportModuleExcel(Guid id)
    {
        if (!Licensed) return Forbid();
        var module = Find(id);
        if (module == null) return NotFound();
        return File(new ModuleConfigurationWorkbook(Database).Export(id), ModuleWorkbook.MediaType, $"{module.slug}-configuration.xlsx");
    }

    [HttpGet("Workspace/ImportExcel")]
    public IActionResult ImportExcel()
    {
        if (!Licensed) return Forbid();
        return View("~/Views/Module/_DeveloperExcelImport.cshtml");
    }

    [HttpPost("Workspace/ImportExcel")]
    [RequestSizeLimit(ModuleWorkbook.MaxUpload + 64 * 1024)]
    public async Task<IActionResult> ImportExcel(IFormFile? workbook, string? operation,
        [FromServices] ILogger<DeveloperController> logger, CancellationToken cancellationToken)
    {
        if (!Licensed) return Forbid();
        try
        {
            if (operation is not ("validate" or "import"))
                throw new ModuleWorkbookException("Choose Validate or Import configuration.");
            if (workbook == null || workbook.Length == 0 || workbook.Length > ModuleWorkbook.MaxUpload ||
                !string.Equals(Path.GetExtension(workbook.FileName), ".xlsx", StringComparison.OrdinalIgnoreCase))
                throw new ModuleWorkbookException("Select an .xlsx configuration workbook of 10 MB or less.");

            using var input = new MemoryStream();
            await workbook.CopyToAsync(input, cancellationToken);
            input.Position = 0;
            var rows = ModuleWorkbook.Read(input);

            using var transaction = Database.Database.BeginTransaction(IsolationLevel.Serializable);
            var summary = new ModuleConfigurationWorkbook(Database).Apply(rows);
            var issues = Database.GetValidationErrors().SelectMany(issue => issue.ValidationErrors)
                .Select(issue => issue.ErrorMessage).Distinct().Take(5).ToArray();
            if (issues.Length > 0) throw new ModuleWorkbookException(string.Join(" ", issues));

            if (operation == "import")
            {
                await Database.SaveChangesAsync(cancellationToken);
                transaction.Commit();
            }
            ViewData["ImportApplied"] = operation == "import";
            return ExcelResult(summary);
        }
        catch (ModuleWorkbookException error)
        {
            ViewData["ImportError"] = error.Message;
            return ExcelResult();
        }
        catch (Exception error) when (error is DbUpdateException or SqlException)
        {
            logger.LogWarning(error, "Module configuration workbook could not be applied.");
            ViewData["ImportError"] = "The workbook could not be saved. Check the configuration and try again.";
            return ExcelResult();
        }
    }

    [HttpGet("{id:guid}/Workspace/Health")]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public Task<IActionResult> ModuleHealth(Guid id, bool deployment, [FromServices] ILogger<DeveloperController> logger,
        CancellationToken cancellationToken) => InspectModule(id, deployment, apply: false, logger, cancellationToken);

    [HttpPost("{id:guid}/Workspace/Deploy")]
    public Task<IActionResult> DeploySchema(Guid id, [FromServices] ILogger<DeveloperController> logger,
        CancellationToken cancellationToken) => InspectModule(id, deployment: true, apply: true, logger, cancellationToken);

    private async Task<IActionResult> InspectModule(Guid id, bool deployment, bool apply, ILogger<DeveloperController> logger,
        CancellationToken cancellationToken)
    {
        if (!Licensed) return Forbid();
        var module = Find(id);
        if (module == null) return NotFound();

        ModuleHealthReport report;
        try
        {
            var table = module.database_table;
            var shared = Database.modules.Any(item => !item.is_deleted && item.id != id && item.database_table == table);
            report = await ModuleSchemaDeployment.Run(module, shared,
                Helper.GetDataSessionConnectionString(EntityProfileSession.Read(HttpContext.Session)), apply, cancellationToken);
        }
        catch (Exception error) when (error is SqlException or InvalidOperationException or ArgumentException)
        {
            logger.LogWarning(error, "Module schema operation failed for {ModuleId}.", id);
            report = new ModuleHealthReport(id, module.name ?? "Module", module.database_table ?? "", false,
                [new("Workspace database", apply ? "Deployment did not complete. Check SQL permissions or run the health check again."
                    : "The database schema could not be inspected. Check the workspace connection and permissions.", "error")], [], false);
        }

        ViewData["Deployment"] = deployment;
        return View("~/Views/Module/_DeveloperHealth.cshtml", report);
    }

    private IActionResult ExcelResult(ModuleImportSummary? summary = null) => DrawerRequest
        ? PartialView("~/Views/Module/_DeveloperExcelResult.cshtml", summary)
        : View("~/Views/Module/_DeveloperExcelImport.cshtml", summary);
}
