namespace ThePlatformCore.ViewModel;

public sealed class WorkflowQueueQuery
{
    public string? WorkItems { get; set; }
    public long? WorkStatus { get; set; }
    public string? WorkSearch { get; set; }
    public string? WorkField { get; set; }
    public string? WorkSort { get; set; }
    public string? WorkOrder { get; set; }
    public int WorkPage { get; set; } = 1;
    public int WorkSize { get; set; } = 10;
}

public sealed record WorkflowQueueFilter(
    bool Mine, long? Status, string Search, string Field, string Sort, bool Descending, int Page, int Size);

public sealed record WorkflowQueueStatus(long Id, string Name, long Count);

public sealed record WorkflowQueueItem(
    long Id, string? Reference, string? Name, string? Type, DateTime? Created, string? AssignedTo, string? Status);

public sealed record WorkflowQueueWorkspace(Dictionary<string, object> Session, WorkflowQueuePanel Queue);

public sealed record WorkflowQueuePanel(
    WorkflowQueueFilter Filter, IReadOnlyList<WorkflowQueueStatus> Statuses,
    IReadOnlyList<WorkflowQueueItem> Items, long Total, bool Embedded, bool Unavailable = false)
{
    public string Title => Filter.Mine ? "My work items" : "All work items";
    public long First => (Filter.Page - 1L) * Filter.Size + 1;
    public long Last => First + Items.Count - 1;
}
