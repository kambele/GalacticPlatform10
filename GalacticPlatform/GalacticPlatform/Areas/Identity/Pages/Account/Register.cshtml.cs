using System.ComponentModel.DataAnnotations;
using System.Data;
using BSAB_RegulatGen;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ThePlatformCore.Services;
using ThePlatformCore.Services.Authentication;

namespace ThePlatformCore.Areas.Identity.Pages.Account;

[AllowAnonymous]
public sealed class RegisterModel(
    UserManager<IdentityUser> users,
    SignInManager<IdentityUser> signIn,
    AccountEmailLinks email,
    ILogger<RegisterModel> logger) : PageModel
{
    [BindProperty]
    public RegistrationInput Input { get; set; } = new();
    public string ReturnUrl { get; private set; } = "/";

    public IActionResult OnGet(string? returnUrl = null)
    {
        ReturnUrl = EntityProfileSession.NormalizeReturnUrl(Url, returnUrl);
        return AccountWorkspace.Matches(HttpContext.Session) ? Page() : AccountWorkspace.Choose(this);
    }

    public async Task<IActionResult> OnPostAsync(string? returnUrl = null)
    {
        ReturnUrl = EntityProfileSession.NormalizeReturnUrl(Url, returnUrl);
        if (!AccountWorkspace.Matches(HttpContext.Session)) return AccountWorkspace.Choose(this);
        if (!ModelState.IsValid) return Page();

        var address = Input.Email.Trim();
        var identity = new IdentityUser(address) { Email = address };
        var created = await users.CreateAsync(identity, Input.Password);
        if (!created.Succeeded)
        {
            foreach (var error in created.Errors) ModelState.AddModelError(string.Empty, error.Description);
            return Page();
        }

        try
        {
            ProvisionPlatformAccount(address);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Platform registration failed for Identity user {UserId}.", identity.Id);
            var rollback = await users.DeleteAsync(identity);
            if (!rollback.Succeeded)
                logger.LogError("Could not roll back Identity registration for user {UserId}.", identity.Id);
            ModelState.AddModelError(string.Empty, "The account could not be set up. Please try again.");
            return Page();
        }

        if (users.Options.SignIn.RequireConfirmedAccount)
        {
            await email.SendConfirmationAsync(this, identity, ReturnUrl);
            return RedirectToPage("./RegisterConfirmation", new { returnUrl = ReturnUrl });
        }

        await signIn.SignOutAsync();
        EntityProfileSession.ClearIdentity(HttpContext.Session);
        await signIn.SignInAsync(identity, isPersistent: false);
        return RedirectToAction("ContinueSignIn", "Account", new { area = "", returnUrl = ReturnUrl });
    }

    private void ProvisionPlatformAccount(string address)
    {
        using var db = new BSABEntities(HttpContext.Session.GetString("ConnectionString"));
        using var transaction = db.Database.BeginTransaction(IsolationLevel.Serializable);
        if (db.users.Any(item => item.username == address))
        {
            transaction.Commit();
            return;
        }

        var now = DateTime.Now;
        var platformUser = new user
        {
            username = address, email_address = address, status = "Not Confirmed", date_created = now,
            last_login = now, login_attempts = 0, is_admin = false, is_deleted = false, is_sync = false
        };
        db.users.Add(platformUser);
        db.SaveChanges();

        // The old account-number sequence is shared across registration requests.
        db.Database.ExecuteSqlCommand("""
            INSERT INTO dbo.accounts
              ([account_number], [user], [account_description], [balance], [commission], [activation_date], [points], [account_status], [account_type])
            SELECT COALESCE(MAX(TRY_CONVERT(bigint, account_number)), 0) + 1, @p0, @p1, 0, 0, GETDATE(), 0, 'Active', 'Basic Account'
            FROM dbo.accounts WITH (UPDLOCK, HOLDLOCK);
            """, platformUser.id, "User Account for " + address);

        if (!db.entities.Any(item => item.email_address == address && !item.is_deleted))
        {
            var person = new entity
            {
                profile_type = "Individual", entity_name = address, email_address = address, entity_group = 1,
                balance = 0, commission = 0, points = 0, activation_date = now, account_status = "Pending Onboarding",
                account_type = "Basic User Account", date_created = now, is_sync = true
            };
            db.entities.Add(person);
            db.SaveChanges();
            platformUser.entity_id = person.id;
            db.user_profiles.Add(new user_profiles
            {
                user = platformUser.id, entity = person.id, profile_completed = false, date_created = now, is_sync = true
            });
            db.SaveChanges();
        }

        transaction.Commit();
    }

    public sealed class RegistrationInput
    {
        [Required, EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required, DataType(DataType.Password), StringLength(100, MinimumLength = 6)]
        public string Password { get; set; } = string.Empty;

        [Required, DataType(DataType.Password), Display(Name = "Confirm password"), Compare(nameof(Password))]
        public string ConfirmPassword { get; set; } = string.Empty;
    }
}
