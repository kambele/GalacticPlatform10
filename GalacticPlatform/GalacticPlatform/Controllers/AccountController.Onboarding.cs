using System.Data;
using BSAB_RegulatGen;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using ThePlatformCore.Services;
using ThePlatformCore.Services.Licensing;
using ThePlatformCore.ViewModel;

namespace ThePlatformCore.Controllers;

public partial class AccountController
{
    [HttpGet]
    public IActionResult Onboarding(long? profileID, string? returnUrl = null)
    {
        var destination = EntityProfileSession.NormalizeReturnUrl(Url, returnUrl ?? HttpContext.Session.GetString("ReturnUrl"));
        if (!EntityProfileSession.HasWorkspace(HttpContext.Session))
            return RedirectToAction(nameof(ContinueSignIn), new { returnUrl = destination });

        using var database = new BSABEntities(HttpContext.Session.GetString("ConnectionString"));
        var profile = FindOnboardingProfile(database, profileID);
        if (profile == null) return RedirectToAction(nameof(SelectProfile), new { returnUrl = destination });
        if (profile.UserProfile.profile_completed == true) return RedirectToAction(nameof(ContinueSignIn), new { returnUrl = destination });
        if (!CanCompleteOnboarding(profile))
            return StatusCode(StatusCodes.Status403Forbidden, "Contact your administrator to complete this entity's profile.");

        var entity = profile.Entity;
        var details = EntityProfileAttributeService.Load(database, entity.id);
        var model = new OnboardingViewModel
        {
            ProfileId = profile.UserProfile.id, ReturnUrl = destination,
            Email = profile.User.email_address ?? profile.User.username, ProfileType = entity.profile_type == "Company" ? "Company" : "Individual",
            FirstName = entity.first_name ?? profile.User.first_name, LastName = entity.last_name ?? profile.User.last_name,
            MobileNumber = entity.mobile ?? profile.User.mobile_number, IdNumber = entity.id_number, PassportNumber = entity.passport_no,
            EntityName = entity.entity_name, RegisteredName = entity.registered_name, CompanyRegistrationNumber = entity.company_registration_number,
            VatRegistrationNumber = entity.vat_registration_number, CompanyType = entity.company_type, Position = entity.position,
            Telephone = entity.telephone, Website = entity.website, PostalAddress = entity.postal_address,
            PhysicalAddress = entity.physical_address, Country = entity.country, CityTown = entity.city_town,
            Title = details.Title, Region = details.RegionId, Constituency = details.ConstituencyId, Geolocation = details.Geolocation,
            IndividualTypes = details.IndividualTypes, ProfileTags = details.ProfileTags, InterestTags = details.InterestTags,
            PreferredLanguage = details.PreferredLanguage, PreferredContactMethod = details.PreferredContactMethod,
            NotificationDigest = details.NotificationDigest, PreferredPortalLanding = details.PreferredPortalLanding,
            NotificationEmail = details.NotificationEmail, NotificationSms = details.NotificationSms, NotificationPush = details.NotificationPush,
            NotificationMarketing = details.NotificationMarketing, PrivacyProfileVisibility = details.PrivacyProfileVisibility,
            PrivacyDiscoverable = details.PrivacyDiscoverable, PrivacyShowContactDetails = details.PrivacyShowContactDetails,
            PrivacyAllowMessages = details.PrivacyAllowMessages, PrivacyPersonalizedServices = details.PrivacyPersonalizedServices
        };
        SetOnboardingOptions(database, model, details.Available);
        return View(model);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Onboarding(OnboardingViewModel model)
    {
        var destination = EntityProfileSession.NormalizeReturnUrl(Url, model.ReturnUrl);
        if (!EntityProfileSession.HasWorkspace(HttpContext.Session))
            return RedirectToAction(nameof(ContinueSignIn), new { returnUrl = destination });

        using var database = new BSABEntities(HttpContext.Session.GetString("ConnectionString"));
        using var transaction = database.Database.BeginTransaction(IsolationLevel.Serializable);
        if (database.Database.SqlQuery<long>(
            "SELECT id FROM dbo.user_profiles WITH (UPDLOCK, HOLDLOCK) WHERE id = @p0 AND is_deleted = 0", model.ProfileId)
            .SingleOrDefault() == 0)
            return NotFound();

        var profile = FindOnboardingProfile(database, model.ProfileId);
        if (profile == null || !CanCompleteOnboarding(profile)) return Forbid();
        if (profile.UserProfile.profile_completed == true) return RedirectToAction(nameof(ContinueSignIn), new { returnUrl = destination });

        model.ReturnUrl = destination;
        model.Email = profile.User.email_address ?? profile.User.username;
        var extended = EntityProfileAttributeService.HasExtendedProfile(database);
        SetOnboardingOptions(database, model, extended);
        if (model.ProfileType is not ("Individual" or "Company"))
            ModelState.AddModelError(nameof(model.ProfileType), "Choose a profile type.");
        var company = model.ProfileType == "Company";
        if (company && string.IsNullOrWhiteSpace(model.RegisteredName) && string.IsNullOrWhiteSpace(model.EntityName))
            ModelState.AddModelError(nameof(model.EntityName), "Enter a company name or registered name.");
        if (!company && string.IsNullOrWhiteSpace(model.FirstName) && string.IsNullOrWhiteSpace(model.LastName))
            ModelState.AddModelError(nameof(model.FirstName), "Enter a first name or last name.");

        if (model.Country.HasValue && !model.Countries.Any(item => item.Value == model.Country.Value.ToString()))
            ModelState.AddModelError(nameof(model.Country), "Choose an available country.");
        if (extended && (model.Region.HasValue && !model.Regions.Any(item => item.Value == model.Region.Value.ToString()) ||
            model.Constituency.HasValue && !model.Constituencies.Any(item => item.Id == model.Constituency.Value) ||
            model.CityTown.HasValue && !model.CityTowns.Any(item => item.Id == model.CityTown.Value) ||
            !EntityProfileAttributeService.IsLocalityValid(database, model.Region, model.Constituency, model.CityTown)))
            ModelState.AddModelError(nameof(model.CityTown), "Choose a city and constituency for the selected region.");
        if (!ModelState.IsValid) return View(model);

        UpdateOnboardingProfile(profile, model, company);
        database.SaveChanges();
        if (extended)
        {
            EntityProfileAttributeService.Save(database, profile.Entity.id, profile.User.id, new EntityProfileAttributes
            {
                Title = company ? "" : model.Title ?? "", RegionId = model.Region, ConstituencyId = model.Constituency,
                Geolocation = model.Geolocation ?? "", IndividualTypes = company ? [] : model.IndividualTypes,
                ProfileTags = model.ProfileTags, InterestTags = model.InterestTags, PreferredLanguage = model.PreferredLanguage,
                PreferredContactMethod = model.PreferredContactMethod, NotificationDigest = model.NotificationDigest,
                PreferredPortalLanding = model.PreferredPortalLanding, NotificationEmail = model.NotificationEmail,
                NotificationSms = model.NotificationSms, NotificationPush = model.NotificationPush, NotificationMarketing = model.NotificationMarketing,
                PrivacyProfileVisibility = model.PrivacyProfileVisibility, PrivacyDiscoverable = model.PrivacyDiscoverable,
                PrivacyShowContactDetails = model.PrivacyShowContactDetails, PrivacyAllowMessages = model.PrivacyAllowMessages,
                PrivacyPersonalizedServices = model.PrivacyPersonalizedServices
            });
        }
        transaction.Commit();
        EntityProfileSession.Select(HttpContext.Session, profile);
        if (extended && (destination == Url.Content("~/") || string.Equals(destination, Url.Content("~/Home"), StringComparison.OrdinalIgnoreCase)))
        {
            destination = model.PreferredPortalLanding switch
            {
                "My Profile" => Url.Action(nameof(UserProfile), "Account") ?? destination,
                "Online Forms" when HttpContext.Session.HasLicensedFeature(LicenseFeatureCatalog.Forms) => Url.Action("Index", "Forms") ?? destination,
                _ => destination
            };
        }
        return RedirectToAction(nameof(ContinueSignIn), new { returnUrl = destination });
    }

    private Profile? FindOnboardingProfile(BSABEntities database, long? profileId)
    {
        var platformUser = EntityProfileSession.FindUser(database, User.Identity?.Name);
        if (platformUser == null) return null;
        return profileId.HasValue
            ? EntityProfileSession.FindProfile(database, platformUser, profileId.Value)
            : EntityProfileSession.FindCurrent(database, platformUser, HttpContext.Session);
    }

    private static bool CanCompleteOnboarding(Profile profile)
    {
        var email = profile.User.email_address ?? profile.User.username;
        return profile.Entity.created_by == profile.User.id ||
            (!string.IsNullOrWhiteSpace(email) && string.Equals(profile.Entity.email_address, email, StringComparison.OrdinalIgnoreCase));
    }

    private static void UpdateOnboardingProfile(Profile profile, OnboardingViewModel model, bool company)
    {
        var entity = profile.Entity;
        var user = profile.User;
        var now = DateTime.Now;
        user.first_name = model.FirstName ?? user.first_name;
        user.last_name = model.LastName ?? user.last_name;
        user.mobile_number = model.MobileNumber;
        user.position = model.Position;
        user.entity_id = entity.id;
        user.status = "Active";
        user.date_updated = now;

        entity.profile_type = model.ProfileType;
        entity.entity_name = company
            ? (string.IsNullOrWhiteSpace(model.EntityName) ? model.RegisteredName : model.EntityName)
            : string.Join(" ", new[] { model.FirstName, model.LastName }.Where(value => !string.IsNullOrWhiteSpace(value))).Trim();
        entity.first_name = company ? null : model.FirstName;
        entity.last_name = company ? null : model.LastName;
        entity.id_number = company ? null : model.IdNumber;
        entity.passport_no = company ? null : model.PassportNumber;
        entity.registered_name = company ? model.RegisteredName : null;
        entity.company_registration_number = company ? model.CompanyRegistrationNumber : null;
        entity.vat_registration_number = company ? model.VatRegistrationNumber : null;
        entity.company_type = company ? model.CompanyType : null;
        entity.position = model.Position;
        entity.telephone = model.Telephone;
        entity.mobile = model.MobileNumber;
        entity.website = model.Website;
        entity.postal_address = model.PostalAddress;
        entity.physical_address = model.PhysicalAddress;
        entity.country = model.Country;
        if (model.HasExtendedProfile) entity.city_town = model.CityTown;
        entity.account_status = "Active";
        entity.account_type = company ? "Entity Portal Account" : "Portal User Account";
        entity.date_updated = now;
        entity.is_sync = true;

        profile.UserProfile.profile_completed = true;
        profile.UserProfile.date_updated = now;
        profile.UserProfile.is_sync = true;
    }

    private static void SetOnboardingOptions(BSABEntities database, OnboardingViewModel model, bool extended)
    {
        model.HasExtendedProfile = extended;
        model.Countries = database.Database.SqlQuery<EntityLookupOption>("""
            IF OBJECT_ID('dbo.countries', 'U') IS NOT NULL
                SELECT CAST(id AS bigint) AS Id, CAST(name AS nvarchar(max)) AS Name, CAST(NULL AS bigint) AS ParentId
                FROM dbo.countries WHERE ISNULL(is_deleted, 0) = 0 ORDER BY name;
            ELSE
                SELECT CAST(NULL AS bigint) AS Id, CAST(NULL AS nvarchar(max)) AS Name, CAST(NULL AS bigint) AS ParentId
                WHERE 1 = 0;
            """).ToList().Select(item => new SelectListItem(item.Name, item.Id.ToString())).ToList();
        if (!extended) return;

        var localitiesAvailable = database.Database.SqlQuery<int>("""
            SELECT CASE WHEN OBJECT_ID('dbo.regions', 'U') IS NOT NULL AND OBJECT_ID('dbo.constituencies', 'U') IS NOT NULL
                AND COL_LENGTH('dbo.citytowns', 'region') IS NOT NULL THEN 1 ELSE 0 END
            """).Single() == 1;
        if (!localitiesAvailable) return;

        model.Regions = database.Database.SqlQuery<EntityLookupOption>("""
            SELECT CAST(id AS bigint) AS Id, CAST(region AS nvarchar(max)) AS Name, CAST(NULL AS bigint) AS ParentId
            FROM dbo.regions WHERE ISNULL(is_deleted, 0) = 0 ORDER BY region
            """).ToList().Select(item => new SelectListItem(item.Name, item.Id.ToString())).ToList();
        model.Constituencies = database.Database.SqlQuery<EntityLookupOption>("""
            SELECT CAST(id AS bigint) AS Id, CAST(constituency_name AS nvarchar(max)) AS Name, CAST(region AS bigint) AS ParentId
            FROM dbo.constituencies WHERE ISNULL(is_deleted, 0) = 0 ORDER BY constituency_name
            """).ToList();
        model.CityTowns = database.Database.SqlQuery<EntityLookupOption>("""
            SELECT CAST(id AS bigint) AS Id, CAST(citytownname AS nvarchar(max)) AS Name, CAST(region AS bigint) AS ParentId
            FROM dbo.citytowns WHERE ISNULL(is_deleted, 0) = 0 ORDER BY citytownname
            """).ToList();
    }
}
