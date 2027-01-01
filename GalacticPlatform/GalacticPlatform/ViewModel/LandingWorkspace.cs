using System.Data;
using BSAB_RegulatGen;

namespace ThePlatformCore.ViewModel;

public sealed record LandingWorkspace(string Application, string UserName, string EntityName, bool IsAdministrator, LandingCatalogue Catalogue);

public sealed record LandingCatalogue(string Search, long SelectedArea, IReadOnlyList<LandingArea> Areas,
    LandingRecordResults? Records, WorkflowQueuePanel? WorkQueue = null);

public sealed record LandingArea(long Id, string Name, string Icon, IReadOnlyList<LandingModule> Modules);

public sealed record LandingModule(string Name, string Slug, string Icon);

public sealed record LandingFieldMatch(string Field, string Text);

public sealed record LandingRecordMatch(Guid ModuleId, string Module, string RecordId, string Label, IReadOnlyList<LandingFieldMatch> Fields);

public sealed record LandingRecordResults(IReadOnlyList<LandingRecordMatch> Matches, bool HasNext, bool Incomplete);

public sealed record LandingRecordPreview(ModuleViewModel Module, module_pages? DisplayPage, DataRow Row, string RecordId);
