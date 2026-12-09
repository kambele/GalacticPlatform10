namespace ThePlatformCore.ViewModel;

public sealed record LandingWorkspace(string Application, string UserName, string EntityName, bool IsAdministrator, LandingCatalogue Catalogue);

public sealed record LandingCatalogue(string Search, long SelectedArea, IReadOnlyList<LandingArea> Areas);

public sealed record LandingArea(long Id, string Name, string Icon, int Total, IReadOnlyList<LandingModule> Matches);

public sealed record LandingModule(string Name, string Slug, string Icon);
