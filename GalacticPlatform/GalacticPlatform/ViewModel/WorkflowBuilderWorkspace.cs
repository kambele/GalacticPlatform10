using System.Data;
using BSAB_RegulatGen;

namespace ThePlatformCore.ViewModel;

public sealed record WorkflowBuilderStep(Guid Id, string Name, string Role, bool IsActive, int? SortOrder);

public sealed record WorkflowBuilderWorkspace(
    Guid Id,
    Guid DefinitionModuleId,
    string Name,
    string? Description,
    string? LinkedModule,
    string? Trigger,
    bool IsActive,
    IReadOnlyList<WorkflowBuilderStep> Steps,
    WorkflowBuilderStep? SelectedStep,
    module_pages? EditorPage,
    DataRow EditorRow,
    bool CanEdit,
    module_pages? AddTaskPage,
    Dictionary<string, object> Session);
