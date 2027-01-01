using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using BSAB_RegulatGen;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Net.Http.Headers;
using ThePlatformCore.Services;
using ThePlatformCore.ViewModel;

namespace ThePlatformCore.Controllers;

public partial class ActionController
{
    private const long AttachmentLimit = 25 * 1024 * 1024;
    private const long AttachmentRequestLimit = AttachmentLimit + 64 * 1024;

    private async Task<IActionResult> ModuleFiles(string page, string data, string? category, CancellationToken cancellationToken)
    {
        Response.Headers.CacheControl = "private, no-store";
        if (!Guid.TryParse(page, out var pageId)) return BadRequest();
        try
        {
            var record = await OpenAttachmentRecord(pageId, null, data, cancellationToken);
            if (record == null) return NotFound();
            var files = await ModuleAttachmentStore.List(record, cancellationToken);
            var selected = category?.ToUpperInvariant() switch
            {
                "IMAGE" or "IMAGES" => "IMAGE",
                "DOCUMENT" => "DOCUMENT",
                "AUDIO" => "AUDIO",
                "VIDEO" => "VIDEO",
                _ => "ALL"
            };
            return PartialView("_ModuleAttachments", new ModuleAttachmentPanel(pageId, record.RecordId, record.CanUpload, selected, files));
        }
        catch (SqlException exception)
        {
            return AttachmentUnavailable(exception);
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [RequestSizeLimit(AttachmentRequestLimit)]
    [RequestFormLimits(MultipartBodyLengthLimit = AttachmentRequestLimit)]
    public async Task<IActionResult> UploadModuleFile(Guid page, string data, IFormFile? upload, string? title, CancellationToken cancellationToken)
    {
        if (upload == null || upload.Length == 0) return BadRequest(new { message = "Choose a file to upload." });
        if (upload.Length > AttachmentLimit)
            return StatusCode(StatusCodes.Status413PayloadTooLarge, new { message = "Choose a file that is 25 MB or smaller." });
        var filename = ModuleAttachmentTypes.CleanFilename(upload.FileName);
        var displayTitle = string.IsNullOrWhiteSpace(title) ? filename : title.Trim();
        var format = ModuleAttachmentTypes.ForUpload(filename);
        if (filename.Length is 0 or > 240 || displayTitle.Length > 240 || displayTitle.Any(char.IsControl) || format == null)
            return BadRequest(new { message = "Use a supported file format and a title and filename of up to 240 characters." });

        try
        {
            var record = await OpenAttachmentRecord(page, null, data, cancellationToken);
            if (record == null) return NotFound();
            if (!record.CanUpload) return Forbid();
            using (var stream = upload.OpenReadStream())
            {
                var header = new byte[(int)Math.Min(upload.Length, 64)];
                await stream.ReadExactlyAsync(header, cancellationToken);
                if (!ModuleAttachmentTypes.Matches(format, header))
                    return BadRequest(new { message = "The file contents do not match its extension." });
            }
            var id = await ModuleAttachmentStore.Add(record, displayTitle, filename, format, upload, cancellationToken);
            return id == null ? NotFound() : Ok(new { id, category = format.Category });
        }
        catch (SqlException exception)
        {
            return AttachmentUnavailable(exception);
        }
    }

    [HttpGet]
    public async Task<IActionResult> ViewModuleFile(Guid page, string data, long id, bool download, CancellationToken cancellationToken)
    {
        try
        {
            var record = await OpenAttachmentRecord(page, null, data, cancellationToken);
            return record == null ? NotFound() : await ServeAttachment(record, id, download, cancellationToken);
        }
        catch (SqlException exception) when (!Response.HasStarted)
        {
            return AttachmentUnavailable(exception);
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RemoveModuleFile(Guid page, string data, long id, CancellationToken cancellationToken)
    {
        try
        {
            var record = await OpenAttachmentRecord(page, null, data, cancellationToken);
            if (record == null) return NotFound();
            if (!record.CanUpload) return Forbid();
            return await ModuleAttachmentStore.Remove(record, id, cancellationToken) ? NoContent() : NotFound();
        }
        catch (SqlException exception)
        {
            return AttachmentUnavailable(exception);
        }
    }

    private async Task<IActionResult> LegacyAttachment(long fileId, bool download, CancellationToken cancellationToken)
    {
        using var database = new BSABEntities(Helper.GetSessionConnectionString(EntityProfileSession.Read(HttpContext.Session)));
        var connection = database.Database.Connection.ConnectionString;
        try
        {
            var links = await ModuleAttachmentStore.LinksForFile(connection, fileId, cancellationToken);
            if (links.Count == 0)
            {
                var file = database.files.FirstOrDefault(item => item.id == fileId);
                if (file?.content == null) return NotFound();
                return File(file.content, file.content_type ?? "application/octet-stream", download ? file.filename : null);
            }
            if (User.Identity?.IsAuthenticated != true) return Challenge();
            foreach (var link in links.Where(item => !item.Deleted && item.ModuleId.HasValue))
            {
                var record = await OpenAttachmentRecord(null, link.ModuleId, link.RecordId, cancellationToken);
                if (record != null)
                    return await ServeAttachment(record with { ConnectionString = connection }, link.Id, download, cancellationToken);
            }
            return NotFound();
        }
        catch (SqlException exception) when (!Response.HasStarted)
        {
            return AttachmentUnavailable(exception);
        }
    }

    private async Task<AttachmentRecord?> OpenAttachmentRecord(Guid? pageId, Guid? moduleId, string? recordId, CancellationToken cancellationToken)
    {
        var session = HttpContext.Session;
        if (User.Identity?.IsAuthenticated != true || !EntityProfileSession.HasWorkspace(session) ||
            string.IsNullOrWhiteSpace(recordId) || recordId.Length > 64 ||
            !(long.TryParse(recordId, NumberStyles.None, CultureInfo.InvariantCulture, out var number) && number > 0) &&
            !(Guid.TryParse(recordId, out var key) && key != Guid.Empty)) return null;

        using var workspace = new BSABEntities(session.GetString("ConnectionString"));
        var user = EntityProfileSession.FindUser(workspace, User.Identity.Name);
        var profile = user == null ? null : EntityProfileSession.FindCurrent(workspace, user, session);
        if (profile?.UserProfile.profile_completed != true) return null;
        var values = EntityProfileSession.Read(session, profile);

        var page = AttachmentPage(workspace, pageId, moduleId, values);
        using var system = page == null || page.module.module_type_id == 1 ? new BSABEntities() : null;
        if (system != null)
        {
            page = AttachmentPage(system, pageId, moduleId, values);
            if (page == null || !workspace.modules.Any(item => item.id == page.module_id && !item.is_deleted && item.module_type_id == 1))
                return null;
        }
        if (page == null) return null;
        var table = ModuleTextFilter.QuoteTable(page.module.database_table);
        if (table == null) return null;

        var predicate = page.where_query;
        if (string.IsNullOrWhiteSpace(predicate))
            predicate = page.module.module_pages.FirstOrDefault(item => item.page_type_id == 4)?.where_query;
        var visibility = "";
        if (!string.IsNullOrWhiteSpace(predicate))
        {
            var scopeValues = values.ToDictionary(item => item.Key, item => (object)(item.Value.ToString() ?? "").Replace("'", "''"));
            visibility = " AND (" + Helper.ParseQueryHtml(predicate, scopeValues, null) + ")";
        }

        var connectionString = Helper.GetDataSessionConnectionString(values);
        page.module.data_source = connectionString;
        var fileModule = workspace.modules.FirstOrDefault(item => item.database_table == "module_files" && !item.is_deleted);
        var addPage = fileModule?.module_pages.FirstOrDefault(item => item.page_type_id == 1);
        var canUpload = page.page_type_id == 2 && (addPage == null || Helper.IsInRole(values, addPage));
        var needsCondition = canUpload && !string.IsNullOrWhiteSpace(page.condition);
        DataRow? row = null;
        using (var connection = new SqlConnection(connectionString))
        {
            var columns = needsCondition ? "*" : "[id]";
            using var command = new SqlCommand($"SELECT TOP (1) {columns} FROM {table} WHERE [id] = @record AND is_deleted = 0 {visibility}", connection);
            command.Parameters.Add("@record", SqlDbType.VarChar, 64).Value = recordId;
            await connection.OpenAsync(cancellationToken);
            if (needsCondition)
            {
                using var reader = await command.ExecuteReaderAsync(CommandBehavior.SingleRow, cancellationToken);
                var rows = new DataTable();
                rows.Load(reader);
                if (rows.Rows.Count == 0) return null;
                row = rows.Rows[0];
            }
            else if (await command.ExecuteScalarAsync(cancellationToken) == null) return null;
        }
        if (needsCondition) canUpload = Helper.ExecutePageCondition(page, row!, values);
        return new(page.id, page.module.id, recordId, profile.User.id, profile.Entity.id, fileModule?.id, connectionString, table, visibility, canUpload);
    }

    private static module_pages? AttachmentPage(BSABEntities database, Guid? pageId, Guid? moduleId, Dictionary<string, object> session)
    {
        var pages = database.module_pages.Where(item => !item.module.is_deleted);
        if (pageId.HasValue)
        {
            var page = pages.FirstOrDefault(item => item.id == pageId && item.page_type_id != 1);
            return page != null && Helper.IsInRole(session, page) ? page : null;
        }
        return pages.Where(item => item.module_id == moduleId && (item.page_type_id == 2 || item.page_type_id == 3))
            .OrderByDescending(item => item.page_type_id).ThenBy(item => item.id).ToList()
            .FirstOrDefault(item => Helper.IsInRole(session, item));
    }

    private async Task<IActionResult> ServeAttachment(AttachmentRecord record, long id, bool download, CancellationToken cancellationToken)
    {
        var file = await ModuleAttachmentStore.Content(record, id, cancellationToken);
        if (file == null) return NotFound();
        var canPreview = file.Format.Preview != AttachmentPreview.Download && ModuleAttachmentTypes.Matches(file.Format, file.Header);
        if (!download && !canPreview) return StatusCode(StatusCodes.Status415UnsupportedMediaType);

        Response.Headers.CacheControl = "private, no-store";
        Response.Headers.XContentTypeOptions = "nosniff";
        Response.Headers.AcceptRanges = "bytes";
        var offset = 0L;
        var length = file.Length;
        if (Request.Headers.TryGetValue(HeaderNames.Range, out var rangeHeader))
        {
            if (!TryGetAttachmentRange(rangeHeader.ToString(), file.Length, out offset, out length))
            {
                Response.Headers.ContentRange = $"bytes */{file.Length}";
                return StatusCode(StatusCodes.Status416RangeNotSatisfiable);
            }
            Response.StatusCode = StatusCodes.Status206PartialContent;
            Response.Headers.ContentRange = $"bytes {offset}-{offset + length - 1}/{file.Length}";
        }
        var disposition = new ContentDispositionHeaderValue(download ? "attachment" : "inline");
        disposition.SetHttpFileName(file.Filename);
        Response.Headers.ContentDisposition = disposition.ToString();
        Response.ContentType = download ? "application/octet-stream" : file.Format.ContentType;
        Response.ContentLength = length;
        if (length > 0 && !HttpMethods.IsHead(Request.Method))
            await ModuleAttachmentStore.CopyContent(record, id, offset, length, Response.Body, cancellationToken);
        return new EmptyResult();
    }

    private static bool TryGetAttachmentRange(string header, long size, out long offset, out long length)
    {
        offset = length = 0;
        if (size <= 0 || !RangeHeaderValue.TryParse(header, out var range) ||
            !string.Equals(range.Unit.ToString(), "bytes", StringComparison.OrdinalIgnoreCase) || range.Ranges.Count != 1)
            return false;
        var item = range.Ranges.Single();
        if (item.From.HasValue)
        {
            offset = item.From.Value;
            var end = Math.Min(item.To ?? (size - 1), size - 1);
            if (offset > end) return false;
            length = end - offset + 1;
        }
        else
        {
            length = Math.Min(item.To ?? 0, size);
            if (length == 0) return false;
            offset = size - length;
        }
        return true;
    }

    private ObjectResult AttachmentUnavailable(SqlException exception)
    {
        _logger.LogWarning("Record attachment storage failed with SQL error {Number}.", exception.Number);
        Response.Clear();
        Response.Headers.CacheControl = "private, no-store";
        return StatusCode(StatusCodes.Status503ServiceUnavailable, new { message = "Attachments are unavailable. Try again shortly." });
    }
}
