using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ThePlatformCore.ViewModel;

public sealed record AdministrationSection(string Title, string Description, string Icon, string Controller, string Action, int Count);
public sealed record AdministrationOverview(string Workspace, IReadOnlyList<AdministrationSection> Sections);

public sealed record AdministrationRow(long Id, string Name, string? Detail, string? Category, string? Status);
public sealed record AdministrationDirectory(
    string Title, string Description, string Action, string EditAction, string NameLabel, string DetailLabel,
    string CategoryLabel, string StatusLabel, string? CreateLabel, string Query, int Page, int Total, IReadOnlyList<AdministrationRow> Rows)
{
    public const int PageSize = 25;
    public int LastPage => Math.Max(1, (Total - 1) / PageSize + 1);
}

public sealed class AdministrationUserInput
{
    public long Id { get; set; }
    [BindNever] public string Username { get; set; } = "";
    [BindNever] public string? Email { get; set; }
    [BindNever] public string? Status { get; set; }
    [BindNever] public bool IsAdministrator { get; set; }
    [BindNever] public bool HasIdentity { get; set; }
    [BindNever] public bool IsLocked { get; set; }
    [BindNever] public bool IsCurrentUser { get; set; }
    [BindNever] public IReadOnlyList<SelectListItem> AvailableRoles { get; set; } = [];
    [BindNever] public IReadOnlyList<AdministrationRow> Entities { get; set; } = [];
    [StringLength(120)] public string? FirstName { get; set; }
    [StringLength(120)] public string? LastName { get; set; }
    [StringLength(160)] public string? Position { get; set; }
    [StringLength(40)] public string? MobileNumber { get; set; }
    public long[] RoleIds { get; set; } = [];
}

public sealed class AdministrationEntityInput
{
    public long Id { get; set; }
    [Required, StringLength(180)] public string Name { get; set; } = "";
    [Required, RegularExpression("Individual|Company")] public string Type { get; set; } = "Individual";
    [StringLength(180)] public string? RegisteredName { get; set; }
    [EmailAddress, StringLength(254)] public string? Email { get; set; }
    [StringLength(40)] public string? Telephone { get; set; }
    [StringLength(240)] public string? Website { get; set; }
    [StringLength(400)] public string? Address { get; set; }
    [BindNever] public string? Status { get; set; }
    [BindNever] public IReadOnlyList<AdministrationRow> Members { get; set; } = [];
}

public sealed class AdministrationRoleInput
{
    public long Id { get; set; }
    [Required, StringLength(100), RegularExpression("[^,]+", ErrorMessage = "Role names cannot contain commas.")]
    public string Name { get; set; } = "";
    [StringLength(600)] public string? Description { get; set; }
}

public sealed record DeveloperModuleRow(Guid Id, string Name, string? Slug, string? Type, string? Table, bool Active,
    int Fields, int Pages);
public sealed record DeveloperDirectory(string Query, long? TypeId, string Status, int Page, int Total,
    IReadOnlyList<SelectListItem> Types, IReadOnlyList<DeveloperModuleRow> Rows)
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
    [BindNever] public IReadOnlyList<DeveloperDefinition> Fields { get; set; } = [];
    [BindNever] public IReadOnlyList<DeveloperDefinition> Pages { get; set; } = [];
    [BindNever] public bool CanOpenBuilder { get; set; }
}
public sealed record DeveloperDefinition(string Name, string? Detail);
