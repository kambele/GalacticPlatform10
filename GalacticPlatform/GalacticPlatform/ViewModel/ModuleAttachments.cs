using ThePlatformCore.Services;

namespace ThePlatformCore.ViewModel;

internal sealed record ModuleAttachment(long Id, string Title, string Filename, long? Bytes, DateTime? Uploaded, AttachmentFormat Format);

internal sealed record ModuleAttachmentPanel(Guid PageId, string RecordId, bool CanUpload, string Category, IReadOnlyList<ModuleAttachment> Files);
