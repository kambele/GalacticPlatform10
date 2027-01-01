using System.Data;

namespace ThePlatformCore.ViewModel;

public sealed record WorkboardTaskStep(long Id, string Name, long? AssignedTo, string? Assignee, string? Role,
    long? StatusId, string Status, string StatusTheme)
{
    public bool IsOpen => StatusId == 2;
}

public sealed record WorkboardTaskPanel(ModuleViewModel Context, DataRow Process, DataRow Task, WorkboardTaskStep Step);

public sealed record WorkboardTaskSequence(IReadOnlyList<WorkboardTaskStep> Steps, WorkboardTaskPanel? Selected, long? CurrentTaskId);
