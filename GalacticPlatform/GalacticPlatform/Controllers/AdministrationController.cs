using System.Data;
using System.Globalization;
using BSAB_RegulatGen;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using ThePlatformCore.Services;
using ThePlatformCore.Services.Licensing;
using ThePlatformCore.ViewModel;

namespace ThePlatformCore.Controllers;

[Authorize, ServiceFilter(typeof(AdministrationAccess)), AutoValidateAntiforgeryToken]
[Route("Administration")]
public sealed class AdministrationController(AdministrationAccess access, UserManager<IdentityUser> identity) : Controller
{
    private BSABEntities Database => access.Database;

    [HttpGet("")]
    public IActionResult Index()
    {
        var sections = new List<AdministrationSection>();
        var charts = new List<WorkspaceChart>();
        var registrations = new List<WorkspaceChartSeries>();
        var today = DateTime.Today;
        var firstMonth = new DateTime(today.Year, today.Month, 1).AddMonths(-5);
        var months = Enumerable.Range(0, 6).Select(offset => firstMonth.AddMonths(offset)).ToArray();
        if (Licensed(LicenseFeatureCatalog.UserManagement))
        {
            var users = Database.users.Where(item => !item.is_deleted);
            sections.Add(new("Users", "Find users, manage sign-in access and assign roles.", "ph-users", "Administration", nameof(Users),
                users.Count()));
            sections.Add(new("Roles", "Manage the roles used by platform permissions.", "ph-shield-check", "Administration", nameof(Roles),
                HasRoleCatalog() ? Database.Database.SqlQuery<int>("SELECT COUNT(*) FROM dbo.roles WHERE ISNULL(is_deleted, 0) = 0").Single() : 0));
            registrations.Add(RegistrationSeries("Users", users.Select(item => item.date_created), months));
        }
        if (Licensed(LicenseFeatureCatalog.EntityProfiles))
        {
            var entities = Database.entities.Where(item => !item.is_deleted);
            var types = entities.GroupBy(item => item.profile_type)
                .Select(group => new { Label = group.Key, Count = group.Count() }).ToList();
            sections.Insert(sections.Count > 0 ? 1 : 0, new("Entities", "Manage companies, individuals and their profile records.", "ph-buildings",
                "Administration", nameof(Entities), types.Sum(type => type.Count)));
            registrations.Add(RegistrationSeries("Entities", entities.Select(item => item.date_created), months));
            charts.Add(WorkspaceChart.Breakdown("Entity profile types", "Current records by profile type", "Entities",
                types.Select(type => (type.Label, type.Count))));
        }
        if (Licensed(LicenseFeatureCatalog.Developer))
        {
            var states = Database.modules.Where(item => !item.is_deleted).GroupBy(item => item.is_active)
                .Select(group => new { Active = group.Key, Count = group.Count() }).ToDictionary(group => group.Active, group => group.Count);
            var active = states.GetValueOrDefault(true);
            var inactive = states.GetValueOrDefault(false);
            sections.Add(new("Developer", "Find modules and edit their configuration.", "ph-code", "Developer", "Index",
                active + inactive));
            charts.Add(WorkspaceChart.ModuleStatus(active, inactive));
        }
        if (registrations.Count > 0)
            charts.Insert(0, new("echarts", "New registrations", "Last six calendar months, including the current month",
                months.Select(month => month.ToString("MMM yyyy", CultureInfo.CurrentCulture)).ToList(), registrations));

        var title = HttpContext.Session.GetString("WorkspaceDisplayName") ??
            HttpContext.Session.GetString("SYSTEM_SETTING_APPLICATION_NAME") ?? "Selected application";
        return View(new AdministrationOverview(title, sections, charts));
    }

    private static WorkspaceChartSeries RegistrationSeries(string name, IQueryable<DateTime> dates, IReadOnlyList<DateTime> months)
    {
        var first = months[0];
        var end = months[^1].AddMonths(1);
        var counts = dates.Where(date => date >= first && date < end)
            .GroupBy(date => new { date.Year, date.Month })
            .Select(group => new { group.Key.Year, group.Key.Month, Count = group.Count() }).ToList()
            .ToDictionary(group => (group.Year, group.Month), group => group.Count);
        return new(name, months.Select(month => counts.GetValueOrDefault((month.Year, month.Month))).ToList());
    }

    [HttpGet("Users")]
    public IActionResult Users(string? q, int p = 1)
    {
        if (!Licensed(LicenseFeatureCatalog.UserManagement)) return Forbid();
        var search = Search(q);
        var users = Database.users.Where(item => !item.is_deleted);
        if (search.Length > 0)
            users = users.Where(item => item.username.Contains(search) || item.email_address.Contains(search) ||
                item.first_name.Contains(search) || item.last_name.Contains(search));
        var total = users.Count();
        var page = PageWithin(p, total);
        var rows = users.OrderBy(item => item.username).ThenBy(item => item.id)
            .Skip((page - 1) * AdministrationDirectory.PageSize).Take(AdministrationDirectory.PageSize)
            .Select(item => new { item.id, item.username, item.email_address, item.is_admin, item.status }).ToList()
            .Select(item => new AdministrationRow(item.id, item.username, item.email_address,
                item.is_admin == true ? "Administrator" : "User", item.status)).ToList();
        return View("Directory", new AdministrationDirectory("User management", "Review accounts in the selected application.", nameof(Users),
            nameof(EditUser), "Username", "Email", "Account type", "Profile status", null, search, page, total, rows));
    }

    [HttpGet("Users/{id:long}")]
    public async Task<IActionResult> EditUser(long id)
    {
        if (!Licensed(LicenseFeatureCatalog.UserManagement)) return Forbid();
        var record = FindUser(id);
        if (record == null) return NotFound();
        var model = new AdministrationUserInput
        {
            Id = id, FirstName = record.first_name, LastName = record.last_name, Position = record.position, MobileNumber = record.mobile_number
        };
        await LoadUserEditor(model, record, true);
        return View(model);
    }

    [HttpPost("Users/{id:long}")]
    public async Task<IActionResult> EditUser([FromRoute] long id, AdministrationUserInput model)
    {
        if (!Licensed(LicenseFeatureCatalog.UserManagement)) return Forbid();
        var record = FindUser(id);
        if (record == null) return NotFound();
        model.Id = id;
        var roles = LoadRoles();
        if (model.RoleIds.Any(role => !roles.Any(item => item.Id == role)))
            ModelState.AddModelError(nameof(model.RoleIds), "One or more selected roles are no longer available.");
        if (!ModelState.IsValid)
        {
            await LoadUserEditor(model, record, false);
            return View(model);
        }

        record.first_name = Clean(model.FirstName);
        record.last_name = Clean(model.LastName);
        record.position = Clean(model.Position);
        record.mobile_number = Clean(model.MobileNumber);
        var unlisted = RoleNames(record.roles).Where(name => !roles.Any(item => string.Equals(item.Name, name, StringComparison.OrdinalIgnoreCase)));
        record.roles = string.Join(",", roles.Where(item => model.RoleIds.Contains(item.Id)).Select(item => item.Name).Concat(unlisted));
        record.date_updated = DateTime.Now;
        record.updated_by = access.Administrator.id;
        record.is_sync = true;
        await Database.SaveChangesAsync();
        if (record.id == access.Administrator.id) HttpContext.Session.SetString("CURRENT_USER_ROLES", record.roles);
        TempData["AdministrationMessage"] = "User details saved.";
        return RedirectToAction(nameof(EditUser), new { id });
    }

    [HttpPost("Users/{id:long}/Access")]
    public async Task<IActionResult> UserAccess([FromRoute] long id, bool? locked)
    {
        if (!Licensed(LicenseFeatureCatalog.UserManagement)) return Forbid();
        var record = FindUser(id);
        if (record == null) return NotFound();
        if (record.id == access.Administrator.id) return Forbid();
        if (!locked.HasValue || !ModelState.IsValid) return BadRequest();
        var account = string.IsNullOrWhiteSpace(record.username) ? null : await identity.FindByNameAsync(record.username);
        if (account == null) return NotFound();

        account.LockoutEnabled = true;
        account.LockoutEnd = locked.Value ? DateTimeOffset.MaxValue : null;
        if (!locked.Value) account.AccessFailedCount = 0;
        var result = await identity.UpdateSecurityStampAsync(account);
        if (!result.Succeeded)
        {
            TempData["AdministrationError"] = string.Join(" ", result.Errors.Select(error => error.Description));
            return RedirectToAction(nameof(EditUser), new { id });
        }

        TempData["AdministrationMessage"] = locked.Value ? "Sign-in access blocked." : "Sign-in access restored.";
        return RedirectToAction(nameof(EditUser), new { id });
    }

    [HttpGet("Entities")]
    public IActionResult Entities(string? q, int p = 1)
    {
        if (!Licensed(LicenseFeatureCatalog.EntityProfiles)) return Forbid();
        var search = Search(q);
        var entities = Database.entities.Where(item => !item.is_deleted);
        if (search.Length > 0)
            entities = entities.Where(item => item.entity_name.Contains(search) || item.email_address.Contains(search) ||
                item.registered_name.Contains(search));
        var total = entities.Count();
        var page = PageWithin(p, total);
        var rows = entities.OrderBy(item => item.entity_name).ThenBy(item => item.id)
            .Skip((page - 1) * AdministrationDirectory.PageSize).Take(AdministrationDirectory.PageSize)
            .Select(item => new { item.id, item.entity_name, item.email_address, item.profile_type, item.account_status }).ToList()
            .Select(item => new AdministrationRow(item.id, item.entity_name, item.email_address, item.profile_type, item.account_status)).ToList();
        return View("Directory", new AdministrationDirectory("Entity management", "Review individuals and companies in this application.",
            nameof(Entities), nameof(EditEntity), "Entity", "Email", "Profile type", "Account status", "New entity", search, page, total, rows));
    }

    [HttpGet("Entities/{id:long}", Order = -1), HttpGet("Entities/New")]
    public IActionResult EditEntity([FromRoute] long id = 0)
    {
        if (!Licensed(LicenseFeatureCatalog.EntityProfiles)) return Forbid();
        if (id == 0) return View(new AdministrationEntityInput());
        var record = FindEntity(id);
        if (record == null) return NotFound();
        return View(new AdministrationEntityInput
        {
            Id = id, Name = record.entity_name, Type = record.profile_type, RegisteredName = record.registered_name,
            Email = record.email_address, Telephone = record.telephone, Website = record.website, Address = record.physical_address,
            Status = record.account_status, Members = LoadMembers(id)
        });
    }

    [HttpPost("Entities/{id:long}", Order = -1), HttpPost("Entities/New")]
    public async Task<IActionResult> EditEntity([FromRoute] long id, AdministrationEntityInput model)
    {
        if (!Licensed(LicenseFeatureCatalog.EntityProfiles)) return Forbid();
        var record = id == 0 ? null : FindEntity(id);
        if (id != 0 && record == null) return NotFound();
        model.Id = id;
        if (record != null)
        {
            model.Type = record.profile_type;
            ModelState.Remove(nameof(model.Type));
        }
        if (!ModelState.IsValid)
        {
            model.Status = record?.account_status;
            model.Members = record == null ? [] : LoadMembers(id);
            return View(model);
        }

        if (record == null)
        {
            record = new entity
            {
                profile_type = model.Type, account_status = "Active", balance = 0, commission = 0, points = 0,
                account_type = model.Type == "Company" ? "Entity Portal Account" : "Portal User Account",
                activation_date = DateTime.Now, date_created = DateTime.Now, created_by = access.Administrator.id
            };
            Database.entities.Add(record);
        }
        record.entity_name = model.Name.Trim();
        record.registered_name = Clean(model.RegisteredName);
        record.email_address = Clean(model.Email);
        record.telephone = Clean(model.Telephone);
        record.website = Clean(model.Website);
        record.physical_address = Clean(model.Address);
        record.date_updated = DateTime.Now;
        record.updated_by = access.Administrator.id;
        record.is_sync = true;
        await Database.SaveChangesAsync();
        TempData["AdministrationMessage"] = "Entity details saved.";
        return RedirectToAction(nameof(EditEntity), new { id = record.id });
    }

    [HttpGet("Roles")]
    public IActionResult Roles(string? q, int p = 1)
    {
        if (!Licensed(LicenseFeatureCatalog.UserManagement)) return Forbid();
        var search = Search(q);
        var available = HasRoleCatalog();
        const string filter = " FROM dbo.roles WHERE ISNULL(is_deleted, 0) = 0 AND (@p0 = '' OR CHARINDEX(@p0, name) > 0 OR CHARINDEX(@p0, description) > 0)";
        var total = available ? Database.Database.SqlQuery<int>("SELECT COUNT(*)" + filter, search).Single() : 0;
        var page = PageWithin(p, total);
        var roles = available ? Database.Database.SqlQuery<RoleRecord>("SELECT CAST(id AS bigint) AS Id, name AS Name, description AS Description" + filter +
            " ORDER BY name, id OFFSET @p1 ROWS FETCH NEXT @p2 ROWS ONLY", search,
            (page - 1) * AdministrationDirectory.PageSize, AdministrationDirectory.PageSize).ToList() : [];
        if (!available) ViewData["DirectoryMessage"] = "This application has no roles table configured.";
        return View("Directory", new AdministrationDirectory("Roles", "Maintain the names used by platform permissions and user assignment.",
            nameof(Roles), nameof(EditRole), "Role", "Description", "", "", available ? "New role" : null, search, page, total,
            roles.Select(item => new AdministrationRow(item.Id, item.Name, item.Description, null, null)).ToList()));
    }

    [HttpGet("Roles/{id:long}", Order = -1), HttpGet("Roles/New")]
    public IActionResult EditRole([FromRoute] long id = 0)
    {
        if (!Licensed(LicenseFeatureCatalog.UserManagement)) return Forbid();
        if (!HasRoleCatalog()) return NotFound();
        if (id == 0) return View(new AdministrationRoleInput());
        var role = FindRole(id);
        return role == null ? NotFound() : View(new AdministrationRoleInput { Id = role.Id, Name = role.Name, Description = role.Description });
    }

    [HttpPost("Roles/{id:long}", Order = -1), HttpPost("Roles/New")]
    public IActionResult EditRole([FromRoute] long id, AdministrationRoleInput model)
    {
        if (!Licensed(LicenseFeatureCatalog.UserManagement)) return Forbid();
        if (!HasRoleCatalog()) return NotFound();
        using var transaction = Database.Database.BeginTransaction(IsolationLevel.Serializable);
        model.Id = id;
        if (id != 0)
        {
            var record = FindRole(id);
            if (record == null) return NotFound();
            model.Name = record.Name;
            ModelState.Remove(nameof(model.Name));
        }
        if (!ModelState.IsValid) return View(model);
        model.Name = model.Name.Trim();
        if (id == 0)
        {
            if (Database.Database.SqlQuery<int>("SELECT COUNT(*) FROM dbo.roles WITH (UPDLOCK, HOLDLOCK) WHERE ISNULL(is_deleted, 0) = 0 AND name = @p0", model.Name).Single() > 0)
            {
                ModelState.AddModelError(nameof(model.Name), "A role with this name already exists.");
                return View(model);
            }
            id = Database.Database.SqlQuery<long>("""
                SET NOCOUNT ON;
                DECLARE @Created TABLE (Id bigint);
                INSERT dbo.roles (name, description, is_deleted, is_sync, date_created, created_by)
                OUTPUT inserted.id INTO @Created VALUES (@p0, @p1, 0, 1, GETDATE(), @p2);
                SELECT Id FROM @Created;
                """, model.Name, SqlValue(model.Description), access.Administrator.id).Single();
        }
        else
        {
            Database.Database.ExecuteSqlCommand("""
                UPDATE dbo.roles SET description = @p0, date_updated = GETDATE(), updated_by = @p1, is_sync = 1
                WHERE id = @p2 AND ISNULL(is_deleted, 0) = 0
                """, SqlValue(model.Description), access.Administrator.id, id);
        }
        transaction.Commit();
        TempData["AdministrationMessage"] = "Role saved.";
        return RedirectToAction(nameof(EditRole), new { id });
    }

    private async Task LoadUserEditor(AdministrationUserInput model, user record, bool loadSelected)
    {
        model.Username = record.username;
        model.Email = record.email_address;
        model.Status = record.status;
        model.IsAdministrator = record.is_admin == true;
        model.IsCurrentUser = record.id == access.Administrator.id;
        var account = string.IsNullOrWhiteSpace(record.username) ? null : await identity.FindByNameAsync(record.username);
        model.HasIdentity = account != null;
        model.IsLocked = account != null && await identity.IsLockedOutAsync(account);
        var roles = LoadRoles();
        if (loadSelected)
            model.RoleIds = roles.Where(item => RoleNames(record.roles).Contains(item.Name, StringComparer.OrdinalIgnoreCase)).Select(item => item.Id).ToArray();
        model.AvailableRoles = roles.Select(item => new SelectListItem(item.Name, item.Id.ToString())).ToList();
        model.Entities = (from profile in Database.user_profiles
            join company in Database.entities on profile.entity equals (long?)company.id
            where profile.user == record.id && !profile.is_deleted && !company.is_deleted
            orderby company.entity_name
            select new { company.id, company.entity_name, company.profile_type, profile.profile_completed })
            .Take(100).ToList().Select(item => new AdministrationRow(item.id, item.entity_name, null, item.profile_type,
                item.profile_completed == true ? "Complete" : "Setup required")).ToList();
    }

    private List<AdministrationRow> LoadMembers(long entityId) =>
        (from profile in Database.user_profiles
         join member in Database.users on profile.user equals (long?)member.id
         where profile.entity == entityId && !profile.is_deleted && !member.is_deleted
         orderby member.username
         select new { member.id, member.username, member.email_address, profile.profile_completed })
        .Take(100).ToList().Select(item => new AdministrationRow(item.id, item.username, item.email_address, null,
            item.profile_completed == true ? "Complete" : "Setup required")).ToList();

    private user? FindUser(long id) => Database.users.FirstOrDefault(item => item.id == id && !item.is_deleted);
    private entity? FindEntity(long id) => Database.entities.FirstOrDefault(item => item.id == id && !item.is_deleted);
    private bool HasRoleCatalog() => Database.Database.SqlQuery<int>("SELECT CASE WHEN OBJECT_ID('dbo.roles', 'U') IS NULL THEN 0 ELSE 1 END").Single() == 1;
    private List<RoleRecord> LoadRoles() => HasRoleCatalog()
        ? Database.Database.SqlQuery<RoleRecord>("SELECT CAST(id AS bigint) AS Id, name AS Name, description AS Description FROM dbo.roles WHERE ISNULL(is_deleted, 0) = 0 ORDER BY name, id")
            .ToList().Where(item => !string.IsNullOrWhiteSpace(item.Name) && !item.Name.Contains(',')).ToList() : [];
    private RoleRecord? FindRole(long id) => Database.Database.SqlQuery<RoleRecord>(
        "SELECT CAST(id AS bigint) AS Id, name AS Name, description AS Description FROM dbo.roles WHERE id = @p0 AND ISNULL(is_deleted, 0) = 0", id).SingleOrDefault();

    private bool Licensed(string feature) => HttpContext.Session.HasLicensedFeature(feature);
    private static string[] RoleNames(string? value) => (value ?? "").Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
    internal static string Search(string? value)
    {
        var search = value?.Trim() ?? "";
        return search.Length > 120 ? search[..120] : search;
    }
    internal static int PageWithin(int page, int total) => Math.Clamp(page, 1, Math.Max(1, (total - 1) / AdministrationDirectory.PageSize + 1));
    private static string? Clean(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    private static object SqlValue(string? value) => (object?)Clean(value) ?? DBNull.Value;

    private sealed class RoleRecord
    {
        public long Id { get; set; }
        public string Name { get; set; } = "";
        public string? Description { get; set; }
    }
}
