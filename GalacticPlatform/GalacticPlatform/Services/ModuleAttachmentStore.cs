using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using ThePlatformCore.ViewModel;

namespace ThePlatformCore.Services;

internal sealed record AttachmentRecord(Guid PageId, Guid ModuleId, string RecordId, long UserId, long EntityId,
    Guid? FileModuleId, string ConnectionString, string Table, string? Visibility, bool CanUpload);
internal sealed record AttachmentLink(long Id, Guid? ModuleId, string? RecordId, bool Deleted);
internal sealed record AttachmentContent(string Filename, AttachmentFormat Format, long Length, byte[] Header);

internal static class ModuleAttachmentStore
{
    private const string LinkedFiles = """
        FROM dbo.module_files AS mf
        JOIN dbo.files AS f ON f.id = mf.[file]
        WHERE mf.[module] = @module AND mf.[data] = @record
          AND mf.is_deleted = 0 AND f.is_deleted = 0 AND f.content IS NOT NULL
        """;

    internal static async Task<IReadOnlyList<ModuleAttachment>> List(AttachmentRecord record, CancellationToken cancellationToken)
    {
        using var connection = new SqlConnection(record.ConnectionString);
        using var command = Scoped(connection, record, """
            SELECT mf.id, mf.title, f.filename, f.content_type, mf.file_type,
                   TRY_CONVERT(bigint, f.content_length), COALESCE(f.date_uploaded, mf.date_created)
            """ + "\n" + LinkedFiles + "\nORDER BY COALESCE(f.date_uploaded, mf.date_created) DESC, mf.id DESC");
        await connection.OpenAsync(cancellationToken);
        using var reader = await command.ExecuteReaderAsync(cancellationToken);
        var files = new List<ModuleAttachment>();
        while (await reader.ReadAsync(cancellationToken))
        {
            var id = reader.GetInt64(0);
            var filename = Filename(String(reader, 2), id);
            var storedTitle = String(reader, 1);
            var title = string.IsNullOrWhiteSpace(storedTitle) ? filename : storedTitle;
            files.Add(new(id, title, filename, reader.IsDBNull(5) ? null : reader.GetInt64(5),
                reader.IsDBNull(6) ? null : reader.GetDateTime(6),
                ModuleAttachmentTypes.ForStoredFile(filename, String(reader, 3), String(reader, 4))));
        }
        return files;
    }

    internal static async Task<AttachmentContent?> Content(AttachmentRecord record, long id, CancellationToken cancellationToken)
    {
        using var connection = new SqlConnection(record.ConnectionString);
        using var command = Scoped(connection, record, """
            SELECT f.filename, f.content_type, mf.file_type, DATALENGTH(f.content), SUBSTRING(f.content, 1, 64)
            """ + "\n" + LinkedFiles + " AND mf.id = @id");
        command.Parameters.Add("@id", SqlDbType.BigInt).Value = id;
        await connection.OpenAsync(cancellationToken);
        using var reader = await command.ExecuteReaderAsync(CommandBehavior.SingleRow, cancellationToken);
        if (!await reader.ReadAsync(cancellationToken)) return null;
        var filename = Filename(String(reader, 0), id);
        return new(filename, ModuleAttachmentTypes.ForStoredFile(filename, String(reader, 1), String(reader, 2)),
            Convert.ToInt64(reader.GetValue(3), CultureInfo.InvariantCulture), (byte[])reader.GetValue(4));
    }

    internal static async Task CopyContent(AttachmentRecord record, long id, long offset, long length, Stream destination,
        CancellationToken cancellationToken)
    {
        using var connection = new SqlConnection(record.ConnectionString);
        using var command = Scoped(connection, record,
            "SELECT SUBSTRING(f.content, @offset, @length)\n" + LinkedFiles + " AND mf.id = @id");
        command.Parameters.Add("@id", SqlDbType.BigInt).Value = id;
        command.Parameters.Add("@offset", SqlDbType.BigInt).Value = offset + 1;
        command.Parameters.Add("@length", SqlDbType.BigInt).Value = length;
        await connection.OpenAsync(cancellationToken);
        using var reader = await command.ExecuteReaderAsync(CommandBehavior.SequentialAccess | CommandBehavior.SingleRow, cancellationToken);
        if (!await reader.ReadAsync(cancellationToken)) return;
        using var content = reader.GetStream(0);
        await content.CopyToAsync(destination, cancellationToken);
    }

    internal static async Task<long?> Add(AttachmentRecord record, string title, string filename, AttachmentFormat format,
        IFormFile upload, CancellationToken cancellationToken)
    {
        using var connection = new SqlConnection(record.ConnectionString);
        await connection.OpenAsync(cancellationToken);
        using var transaction = connection.BeginTransaction();
        using var content = upload.OpenReadStream();
        using var command = Scoped(connection, record, $"""
            SET NOCOUNT ON;
            IF NOT EXISTS (SELECT 1 FROM {record.Table} WITH (UPDLOCK, HOLDLOCK)
                           WHERE [id] = @record AND is_deleted = 0 {record.Visibility})
                RETURN;

            DECLARE @files TABLE (id bigint);
            INSERT dbo.files ([module], filename, content_type, content_length, content, date_uploaded, entity_id, is_deleted, is_sync, date_created, created_by)
            OUTPUT inserted.id INTO @files
            VALUES (@fileModule, @filename, @mime, @length, @content, GETDATE(), @entity, 0, 1, GETDATE(), @user);

            DECLARE @links TABLE (id bigint);
            INSERT dbo.module_files ([module], [data], [file], file_type, title, entity_id, is_deleted, is_sync, date_created, created_by)
            OUTPUT inserted.id INTO @links
            SELECT @module, @record, id, @category, @title, @entity, 0, 1, GETDATE(), @user FROM @files;

            UPDATE f SET [data] = (SELECT id FROM @links) FROM dbo.files AS f INNER JOIN @files AS ids ON ids.id = f.id;
            SELECT id FROM @links;
            """);
        command.Transaction = transaction;
        command.Parameters.Add("@fileModule", SqlDbType.UniqueIdentifier).Value = (object?)record.FileModuleId ?? DBNull.Value;
        command.Parameters.Add("@filename", SqlDbType.NVarChar, 240).Value = filename;
        command.Parameters.Add("@mime", SqlDbType.VarChar, 50).Value = format.StoredType ?? format.ContentType;
        command.Parameters.Add("@length", SqlDbType.VarChar, 50).Value = upload.Length.ToString(CultureInfo.InvariantCulture);
        command.Parameters.Add("@content", SqlDbType.VarBinary, -1).Value = content;
        command.Parameters.Add("@category", SqlDbType.VarChar, 16).Value = format.Category;
        command.Parameters.Add("@title", SqlDbType.NVarChar, 240).Value = title;
        command.Parameters.Add("@entity", SqlDbType.BigInt).Value = record.EntityId;
        command.Parameters.Add("@user", SqlDbType.BigInt).Value = record.UserId;
        if (await command.ExecuteScalarAsync(cancellationToken) is not long id) return null;
        await transaction.CommitAsync(cancellationToken);
        return id;
    }

    internal static async Task<bool> Remove(AttachmentRecord record, long id, CancellationToken cancellationToken)
    {
        using var connection = new SqlConnection(record.ConnectionString);
        using var command = Scoped(connection, record, """
            UPDATE dbo.module_files SET is_deleted = 1, date_deleted = GETDATE(), deleted_by = @user
            WHERE id = @id AND [module] = @module AND [data] = @record AND is_deleted = 0
            """);
        command.Parameters.Add("@id", SqlDbType.BigInt).Value = id;
        command.Parameters.Add("@user", SqlDbType.BigInt).Value = record.UserId;
        await connection.OpenAsync(cancellationToken);
        return await command.ExecuteNonQueryAsync(cancellationToken) > 0;
    }

    internal static async Task<IReadOnlyList<AttachmentLink>> LinksForFile(string connectionString, long fileId, CancellationToken cancellationToken)
    {
        using var connection = new SqlConnection(connectionString);
        using var command = new SqlCommand("""
            IF OBJECT_ID('dbo.module_files', 'U') IS NOT NULL
                SELECT id, [module], [data], is_deleted FROM dbo.module_files WHERE [file] = @fileId
            """, connection);
        command.Parameters.Add("@fileId", SqlDbType.BigInt).Value = fileId;
        await connection.OpenAsync(cancellationToken);
        using var reader = await command.ExecuteReaderAsync(cancellationToken);
        var links = new List<AttachmentLink>();
        while (await reader.ReadAsync(cancellationToken))
            links.Add(new(reader.GetInt64(0), reader.IsDBNull(1) ? null : reader.GetGuid(1), String(reader, 2), reader.GetBoolean(3)));
        return links;
    }

    private static SqlCommand Scoped(SqlConnection connection, AttachmentRecord record, string sql)
    {
        var command = new SqlCommand(sql, connection);
        command.Parameters.Add("@module", SqlDbType.UniqueIdentifier).Value = record.ModuleId;
        command.Parameters.Add("@record", SqlDbType.VarChar, 64).Value = record.RecordId;
        return command;
    }

    private static string? String(SqlDataReader reader, int index) => reader.IsDBNull(index) ? null : reader.GetString(index);
    private static string Filename(string? stored, long id)
    {
        var filename = ModuleAttachmentTypes.CleanFilename(stored);
        return string.IsNullOrWhiteSpace(filename) ? $"attachment-{id}" : filename;
    }
}
