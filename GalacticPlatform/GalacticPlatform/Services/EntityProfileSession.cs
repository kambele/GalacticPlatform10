using BSAB_RegulatGen;
using System.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using ThePlatformCore.ViewModel;

namespace ThePlatformCore.Services;

internal static class EntityProfileSession
{
    internal const string ProfileId = "CURRENT_USER_PROFILE_ID";
    internal const string EntityId = "CURRENT_USER_ENTITY_ID";
    internal const string EntityType = "CURRENT_USER_ENTITY_PROFILE_TYPE";
    internal const string ProfileCompleted = "CURRENT_USER_PROFILE_COMPLETED";
    internal const string IndividualSetupPage = "Complete Setup for Individual";
    internal const string CompanySetupPage = "Complete Setup for Company";

    internal static bool HasWorkspace(ISession session) =>
        !string.IsNullOrWhiteSpace(session.GetString("ConnectionString")) &&
        !string.IsNullOrWhiteSpace(session.GetString("ConnectionStringIdentity"));

    internal static Dictionary<string, object> Read(ISession session) =>
        session.Keys.ToDictionary(key => key, key => (object)(session.GetString(key) ?? string.Empty));

    internal static Dictionary<string, object> Read(ISession session, Profile profile)
    {
        var values = Read(session);
        values["CURRENT_USER_ID"] = profile.User.id.ToString();
        values["CURRENT_USERNAME"] = profile.User.username ?? string.Empty;
        values["CURRENT_USER_ROLES"] = profile.User.roles ?? string.Empty;
        values["USER_IS_ADMIN"] = profile.User.is_admin == true ? "1" : "0";
        values[ProfileId] = profile.UserProfile.id.ToString();
        values[EntityId] = profile.Entity.id.ToString();
        values[EntityType] = profile.Entity.profile_type ?? string.Empty;
        values[ProfileCompleted] = profile.UserProfile.profile_completed == true ? "1" : "0";
        return values;
    }

    internal static user? FindUser(BSABEntities db, string? username) =>
        string.IsNullOrWhiteSpace(username)
            ? null
            : db.users.FirstOrDefault(item => item.username == username && !item.is_deleted);

    internal static user? EnsurePlatformUser(BSABEntities db, IdentityUser identity)
    {
        if (string.IsNullOrWhiteSpace(identity.UserName)) return null;

        using var transaction = db.Database.BeginTransaction(IsolationLevel.Serializable);
        var existing = db.users.FirstOrDefault(item => item.username == identity.UserName);
        if (existing != null)
        {
            transaction.Commit();
            return existing.is_deleted ? null : existing;
        }

        var now = DateTime.Now;
        var platformUser = new user
        {
            username = identity.UserName,
            email_address = identity.Email ?? identity.UserName,
            date_created = now,
            last_login = now,
            status = "Active",
            is_admin = false,
            is_sync = true
        };
        db.users.Add(platformUser);
        db.SaveChanges();
        transaction.Commit();
        return platformUser;
    }

    internal static List<Profile> LoadProfiles(BSABEntities db, user platformUser) =>
        (from profile in db.user_profiles
         join entity in db.entities on profile.entity equals (long?)entity.id
         where profile.user == platformUser.id && !profile.is_deleted && !entity.is_deleted
         orderby profile.id
         select new { profile, entity })
        .ToList()
        .Select(item => new Profile { User = platformUser, UserProfile = item.profile, Entity = item.entity })
        .ToList();

    internal static Profile? FindProfile(BSABEntities db, user platformUser, long profileId)
    {
        var match = (from profile in db.user_profiles
                     join entity in db.entities on profile.entity equals (long?)entity.id
                     where profile.id == profileId && profile.user == platformUser.id &&
                         !profile.is_deleted && !entity.is_deleted
                     select new { profile, entity }).FirstOrDefault();
        return match == null ? null : new Profile { User = platformUser, UserProfile = match.profile, Entity = match.entity };
    }

    internal static List<Profile> EnsureFirstProfile(BSABEntities db, user platformUser)
    {
        using var transaction = db.Database.BeginTransaction(IsolationLevel.Serializable);
        // Serialize first-profile provisioning for the same user across simultaneous sign-ins.
        var lockedUser = db.Database.SqlQuery<long>(
            "SELECT id FROM dbo.users WITH (UPDLOCK, HOLDLOCK) WHERE id = @p0 AND is_deleted = 0", platformUser.id).SingleOrDefault();
        if (lockedUser == 0) return new List<Profile>();
        var profiles = LoadProfiles(db, platformUser);
        if (profiles.Count > 0 || db.user_profiles.Any(item => item.user == platformUser.id))
        {
            transaction.Commit();
            return profiles;
        }

        var now = DateTime.Now;
        var entity = platformUser.entity_id is long entityId
            ? db.entities.FirstOrDefault(item => item.id == entityId && !item.is_deleted)
            : null;
        var email = platformUser.email_address ?? platformUser.username;
        if (entity == null && (platformUser.entity_id.HasValue ||
            db.entities.Any(item => item.email_address == email && !item.is_deleted)))
        {
            transaction.Commit();
            return profiles;
        }

        if (entity == null)
        {
            entity = new entity
            {
                profile_type = "Individual",
                entity_name = email,
                email_address = email,
                entity_group = 1,
                balance = 0,
                commission = 0,
                points = 0,
                activation_date = now,
                account_status = "Pending Onboarding",
                account_type = "Basic User Account",
                date_created = now,
                is_sync = true
            };
            db.entities.Add(entity);
            db.SaveChanges();
            platformUser.entity_id = entity.id;
        }

        var profile = new user_profiles
        {
            user = platformUser.id,
            entity = entity.id,
            profile_completed = false,
            date_created = now,
            is_sync = true
        };
        db.user_profiles.Add(profile);
        db.SaveChanges();
        transaction.Commit();
        profiles.Add(new Profile { User = platformUser, UserProfile = profile, Entity = entity });
        return profiles;
    }

    internal static Profile? FindCurrent(BSABEntities db, user platformUser, ISession session) =>
        long.TryParse(session.GetString(ProfileId), out var id) ? FindProfile(db, platformUser, id) : null;

    internal static bool HasSelection(ISession session, string? username) =>
        !string.IsNullOrWhiteSpace(username) &&
        string.Equals(session.GetString("CURRENT_USERNAME"), username, StringComparison.OrdinalIgnoreCase) &&
        long.TryParse(session.GetString(ProfileId), out var profileId) && profileId > 0 &&
        long.TryParse(session.GetString(EntityId), out var entityId) && entityId > 0;

    internal static Profile? ResolveSelection(IReadOnlyList<Profile> profiles, string? storedProfileId)
    {
        if (long.TryParse(storedProfileId, out var id))
        {
            var current = profiles.FirstOrDefault(profile => profile.UserProfile.id == id);
            if (current != null) return current;
        }

        return profiles.Count == 1 ? profiles[0] : null;
    }

    internal static void SetIdentity(ISession session, user platformUser)
    {
        session.SetString("CURRENT_USER_ID", platformUser.id.ToString());
        session.SetString("CURRENT_USERNAME", platformUser.username ?? string.Empty);
        session.SetString("CURRENT_USER_ROLES", platformUser.roles ?? string.Empty);
        session.SetString("USER_IS_ADMIN", platformUser.is_admin == true ? "1" : "0");
    }

    internal static void Select(ISession session, Profile profile)
    {
        SetIdentity(session, profile.User);
        session.SetString(ProfileId, profile.UserProfile.id.ToString());
        session.SetString(EntityId, profile.Entity.id.ToString());
        session.SetString(EntityType, profile.Entity.profile_type ?? string.Empty);
        session.SetString(ProfileCompleted, profile.UserProfile.profile_completed == true ? "1" : "0");
    }

    internal static void ClearSelection(ISession session)
    {
        session.Remove(ProfileId);
        session.Remove(EntityId);
        session.Remove(EntityType);
        session.Remove(ProfileCompleted);
        session.Remove("CURRENT_USER_MODULE_ID");
    }

    internal static void ClearIdentity(ISession session)
    {
        foreach (var key in session.Keys.Where(key => key.StartsWith("CURRENT_USER_", StringComparison.Ordinal) ||
                     key.StartsWith("USER_", StringComparison.Ordinal) ||
                     key.StartsWith("SYSTEM_SETTING_", StringComparison.Ordinal) || key is "CURRENT_USERNAME" or "ReturnUrl").ToArray())
        {
            session.Remove(key);
        }
    }

    internal static string NormalizeReturnUrl(IUrlHelper url, string? returnUrl)
    {
        if (string.IsNullOrWhiteSpace(returnUrl) || !url.IsLocalUrl(returnUrl)) return url.Content("~/")!;

        var path = returnUrl.Split('?', '#')[0].TrimStart('~').TrimEnd('/');
        var pathBase = url.ActionContext.HttpContext?.Request.PathBase ?? PathString.Empty;
        if (pathBase.HasValue && new PathString(path).StartsWithSegments(pathBase, out var relativePath))
            path = relativePath.ToString();

        return path.Equals("/Account/ContinueSignIn", StringComparison.OrdinalIgnoreCase) ||
            path.Equals("/Account/SelectProfile", StringComparison.OrdinalIgnoreCase) ||
            path.Equals("/Account/SetProfile", StringComparison.OrdinalIgnoreCase) ||
            path.Equals("/Account/Onboarding", StringComparison.OrdinalIgnoreCase) ||
            (path.StartsWith("/Identity/Account/", StringComparison.OrdinalIgnoreCase) &&
             !path.StartsWith("/Identity/Account/Manage", StringComparison.OrdinalIgnoreCase))
                ? url.Content("~/")! : returnUrl;
    }
}
