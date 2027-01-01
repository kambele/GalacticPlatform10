namespace ThePlatformCore.Services;

internal enum AttachmentPreview { Download, Image, Pdf, Text, Audio, Video }

internal sealed record AttachmentFormat(string Category, string ContentType, AttachmentPreview Preview, string Signature, string? StoredType = null);

internal static class ModuleAttachmentTypes
{
    private static readonly Dictionary<string, AttachmentFormat> Formats = new(StringComparer.OrdinalIgnoreCase)
    {
        [".jpg"] = new("IMAGE", "image/jpeg", AttachmentPreview.Image, "jpeg"),
        [".jpeg"] = new("IMAGE", "image/jpeg", AttachmentPreview.Image, "jpeg"),
        [".png"] = new("IMAGE", "image/png", AttachmentPreview.Image, "png"),
        [".gif"] = new("IMAGE", "image/gif", AttachmentPreview.Image, "gif"),
        [".webp"] = new("IMAGE", "image/webp", AttachmentPreview.Image, "webp"),
        [".bmp"] = new("IMAGE", "image/bmp", AttachmentPreview.Image, "bmp"),
        [".pdf"] = new("DOCUMENT", "application/pdf", AttachmentPreview.Pdf, "pdf"),
        [".txt"] = new("DOCUMENT", "text/plain", AttachmentPreview.Text, "text"),
        [".csv"] = new("DOCUMENT", "text/csv", AttachmentPreview.Text, "text"),
        [".doc"] = new("DOCUMENT", "application/msword", AttachmentPreview.Download, "ole"),
        [".xls"] = new("DOCUMENT", "application/vnd.ms-excel", AttachmentPreview.Download, "ole"),
        [".ppt"] = new("DOCUMENT", "application/vnd.ms-powerpoint", AttachmentPreview.Download, "ole"),
        [".docx"] = new("DOCUMENT", "application/vnd.openxmlformats-officedocument.wordprocessingml.document", AttachmentPreview.Download, "zip", "application/word"),
        [".xlsx"] = new("DOCUMENT", "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", AttachmentPreview.Download, "zip", "application/excel"),
        [".pptx"] = new("DOCUMENT", "application/vnd.openxmlformats-officedocument.presentationml.presentation", AttachmentPreview.Download, "zip", "application/powerpoint"),
        [".mp3"] = new("AUDIO", "audio/mpeg", AttachmentPreview.Audio, "mp3"),
        [".wav"] = new("AUDIO", "audio/wav", AttachmentPreview.Audio, "wave"),
        [".ogg"] = new("AUDIO", "audio/ogg", AttachmentPreview.Audio, "ogg"),
        [".oga"] = new("AUDIO", "audio/ogg", AttachmentPreview.Audio, "ogg"),
        [".flac"] = new("AUDIO", "audio/flac", AttachmentPreview.Audio, "flac"),
        [".m4a"] = new("AUDIO", "audio/mp4", AttachmentPreview.Audio, "iso"),
        [".mp4"] = new("VIDEO", "video/mp4", AttachmentPreview.Video, "iso"),
        [".m4v"] = new("VIDEO", "video/mp4", AttachmentPreview.Video, "iso"),
        [".mov"] = new("VIDEO", "video/quicktime", AttachmentPreview.Video, "iso"),
        [".webm"] = new("VIDEO", "video/webm", AttachmentPreview.Video, "webm"),
        [".ogv"] = new("VIDEO", "video/ogg", AttachmentPreview.Video, "ogg")
    };

    internal static string AcceptedExtensions { get; } = string.Join(",", Formats.Keys);

    internal static AttachmentFormat? ForUpload(string filename) => Formats.GetValueOrDefault(Path.GetExtension(filename));

    internal static AttachmentFormat ForStoredFile(string filename, string? contentType, string? category)
    {
        var format = ForUpload(filename);
        if (format != null) return format;

        var mime = contentType?.Split(';', 2)[0].Trim();
        format = Formats.Values.FirstOrDefault(item => string.Equals(item.ContentType, mime, StringComparison.OrdinalIgnoreCase));
        if (format != null) return format;

        var group = mime?.Split('/', 2)[0].ToUpperInvariant();
        if (group is not ("IMAGE" or "AUDIO" or "VIDEO"))
            group = category?.Trim().ToUpperInvariant() switch
            {
                "IMAGE" or "IMAGES" => "IMAGE",
                "AUDIO" => "AUDIO",
                "VIDEO" => "VIDEO",
                _ => "DOCUMENT"
            };
        return new(group, "application/octet-stream", AttachmentPreview.Download, "");
    }

    internal static bool Matches(AttachmentFormat format, ReadOnlySpan<byte> content) => format.Signature switch
    {
        "jpeg" => content.StartsWith(new byte[] { 0xFF, 0xD8, 0xFF }),
        "png" => content.StartsWith(new byte[] { 137, 80, 78, 71, 13, 10, 26, 10 }),
        "gif" => content.StartsWith("GIF87a"u8) || content.StartsWith("GIF89a"u8),
        "webp" => content.Length >= 12 && content.StartsWith("RIFF"u8) && content[8..].StartsWith("WEBP"u8),
        "bmp" => content.StartsWith("BM"u8),
        "pdf" => content.StartsWith("%PDF-"u8),
        "text" => !content.IsEmpty && !content.Contains((byte)0),
        "ole" => content.StartsWith(new byte[] { 0xD0, 0xCF, 0x11, 0xE0, 0xA1, 0xB1, 0x1A, 0xE1 }),
        "zip" => content.StartsWith("PK\u0003\u0004"u8),
        "mp3" => content.StartsWith("ID3"u8) || (content.Length >= 2 && content[0] == 0xFF && (content[1] & 0xE0) == 0xE0),
        "wave" => content.Length >= 12 && content.StartsWith("RIFF"u8) && content[8..].StartsWith("WAVE"u8),
        "ogg" => content.StartsWith("OggS"u8),
        "flac" => content.StartsWith("fLaC"u8),
        "iso" => content.Length >= 12 && content[4..].StartsWith("ftyp"u8),
        "webm" => content.StartsWith(new byte[] { 0x1A, 0x45, 0xDF, 0xA3 }),
        _ => false
    };

    internal static string CleanFilename(string? name)
    {
        var filename = Path.GetFileName((name ?? "").Replace('\\', '/'));
        return new string(filename.Where(character => !char.IsControl(character)).ToArray()).Trim();
    }
}
