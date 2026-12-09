using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ThePlatformCore.ViewModel;

public sealed record DeveloperModuleRow(Guid Id, string Name, string? Slug, string? Type, string? Table, bool Active,
    int Fields, int Pages, string? Component);

public sealed record DeveloperMetrics(int Modules, int Active, int Fields, int Pages);

public sealed record DeveloperDirectory(string Query, long? TypeId, string Status, string ViewMode, int Page, int Total,
    IReadOnlyList<SelectListItem> Types, IReadOnlyList<DeveloperModuleRow> Rows, DeveloperMetrics Metrics,
    IReadOnlyList<WorkspaceChart> Charts)
{
    public int LastPage => Math.Max(1, (Total - 1) / AdministrationDirectory.PageSize + 1);
}

public sealed class DeveloperModuleInput
{
    public Guid? Id { get; set; }
    [Required, StringLength(150)] public string Name { get; set; } = "";
    [Required, StringLength(100), RegularExpression("[A-Za-z0-9][A-Za-z0-9_-]*")] public string Slug { get; set; } = "";
    [Required, StringLength(100), RegularExpression("[A-Za-z_][A-Za-z0-9_]*", ErrorMessage = "Use letters, digits and underscores for the table name.")]
    public string Table { get; set; } = "";
    [StringLength(1000)] public string? Description { get; set; }
    [Required] public long? TypeId { get; set; }
    public long? ComponentId { get; set; }
    public bool Active { get; set; }
    public bool Show { get; set; }
    [BindNever] public IReadOnlyList<SelectListItem> Types { get; set; } = [];
    [BindNever] public IReadOnlyList<SelectListItem> Components { get; set; } = [];
    [BindNever] public IReadOnlyList<DeveloperFieldRow> Fields { get; set; } = [];
    [BindNever] public IReadOnlyList<DeveloperPageRow> Pages { get; set; } = [];
    [BindNever] public bool CanOpenBuilder { get; set; }
    [BindNever] public string Tab { get; set; } = "overview";
    [BindNever] public DeveloperPageRow? SelectedPage { get; set; }
    [BindNever] public IReadOnlyList<DeveloperLayoutRow> Layout { get; set; } = [];
}

public sealed record DeveloperFieldRow(Guid Id, string Name, string? Column, string? ControlType, string? DataType,
    int Order, bool Required, bool ReadOnly);

public sealed record DeveloperPageRow(Guid Id, string Name, string? Label, string? Type, int Controls, string? Permissions);

public sealed record DeveloperLayoutRow(Guid Id, string Name, string? Control, int Row, int Column, int Span, bool Visible);

public sealed class DeveloperFieldInput
{
    [BindNever] public Guid ModuleId { get; set; }
    [BindNever] public Guid? Id { get; set; }
    [BindNever] public string ModuleName { get; set; } = "";
    [BindNever] public IReadOnlyList<SelectListItem> Controls { get; set; } = [];
    [BindNever] public IReadOnlyList<SelectListItem> DataTypes { get; set; } = [];
    [Required, StringLength(100)] public string Name { get; set; } = "";
    [Required, StringLength(100), RegularExpression("[A-Za-z_][A-Za-z0-9_]*")] public string DatabaseColumn { get; set; } = "";
    public long? ControlTypeId { get; set; }
    public long? DataTypeId { get; set; }
    [Range(0, 100000)] public int Order { get; set; }
    [StringLength(100)] public string? Placeholder { get; set; }
    [StringLength(1000)] public string? Help { get; set; }
    public bool Required { get; set; }
    public bool ReadOnly { get; set; }
}

public sealed class DeveloperPageInput
{
    [BindNever] public Guid ModuleId { get; set; }
    [BindNever] public Guid? Id { get; set; }
    [BindNever] public string ModuleName { get; set; } = "";
    [BindNever] public IReadOnlyList<SelectListItem> Types { get; set; } = [];
    [Required, StringLength(100)] public string Name { get; set; } = "";
    [StringLength(50)] public string? Label { get; set; }
    [Required] public long? PageTypeId { get; set; }
    [StringLength(1000)] public string? Description { get; set; }
    public bool HideUntilSearch { get; set; }
}

public sealed class DeveloperPlacementInput
{
    [BindNever] public Guid ModuleId { get; set; }
    [BindNever] public Guid PageId { get; set; }
    [BindNever] public Guid? Id { get; set; }
    [BindNever] public string PageName { get; set; } = "";
    [BindNever] public string? ExistingControlName { get; set; }
    [BindNever] public IReadOnlyList<SelectListItem> Fields { get; set; } = [];
    public Guid? FieldId { get; set; }
    [Range(1, 1000)] public int Row { get; set; } = 1;
    [Range(1, 12)] public int Column { get; set; } = 1;
    [Range(1, 12)] public int Span { get; set; } = 1;
    public bool Visible { get; set; } = true;
    public bool Required { get; set; }
    public bool ReadOnly { get; set; }
}

public sealed class DeveloperPermissionsInput
{
    [BindNever] public Guid ModuleId { get; set; }
    [BindNever] public Guid PageId { get; set; }
    [BindNever] public string PageName { get; set; } = "";
    [BindNever] public bool UsesSystemAccess { get; set; }
    [BindNever] public bool HasRoleCatalog { get; set; }
    [BindNever] public IReadOnlyList<SelectListItem> Roles { get; set; } = [];
    [BindNever] public IReadOnlyList<string> ExistingOtherRoles { get; set; } = [];
    public long[] RoleIds { get; set; } = [];
}
