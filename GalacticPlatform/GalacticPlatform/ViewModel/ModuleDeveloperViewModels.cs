namespace ThePlatformCore.ViewModel;

public sealed record ModuleDeveloperWorkspace(Guid? ModuleId, string? Tab, Guid? PageId);

public sealed record ModuleDeveloperCatalogue(IReadOnlyList<ModuleDeveloperCatalogueRow> Modules, int Page, int LastPage, int Total);

public sealed record ModuleDeveloperCatalogueRow(Guid Id, string? Name, string? Slug, bool Active);

public sealed record ModuleDeveloperPanel(Guid Id, string? Name, string? Table, string? Description, bool Active,
    string Tab, string? Type, string? Component, DeveloperModuleInput Definitions, bool HasClassicTools,
    int FieldCount, int PageCount);

public sealed record ModuleDeveloperOrder(Guid[]? Previous, Guid[]? Order);
