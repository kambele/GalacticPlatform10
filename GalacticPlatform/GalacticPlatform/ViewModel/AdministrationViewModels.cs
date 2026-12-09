using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ThePlatformCore.ViewModel;

public sealed record AdministrationSection(string Title, string Description, string Icon, string Controller, string Action, int Count);
public sealed record AdministrationOverview(string Workspace, IReadOnlyList<AdministrationSection> Sections,
    IReadOnlyList<WorkspaceChart> Charts);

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
