using BSAB_RegulatGen;
using System.Data.SqlClient;

namespace ThePlatformCore.Services
{
    public sealed class EntityProfileAttributes
    {
        public bool Available { get; set; }
        public string Title { get; set; } = "";
        public long? RegionId { get; set; }
        public long? ConstituencyId { get; set; }
        public string Geolocation { get; set; } = "";
        public List<string> IndividualTypes { get; set; } = new();
        public List<string> ProfileTags { get; set; } = new();
        public List<string> InterestTags { get; set; } = new();
        public string PreferredLanguage { get; set; } = "English";
        public string PreferredContactMethod { get; set; } = "Email";
        public string NotificationDigest { get; set; } = "Immediate";
        public string PreferredPortalLanding { get; set; } = "Home";
        public bool NotificationEmail { get; set; } = true;
        public bool NotificationSms { get; set; }
        public bool NotificationPush { get; set; } = true;
        public bool NotificationMarketing { get; set; }
        public string PrivacyProfileVisibility { get; set; } = "Private";
        public bool PrivacyDiscoverable { get; set; } = true;
        public bool PrivacyShowContactDetails { get; set; }
        public bool PrivacyAllowMessages { get; set; } = true;
        public bool PrivacyPersonalizedServices { get; set; } = true;
    }

    public static class EntityProfileAttributeService
    {
        private const string RequiredColumn = "privacy_profile_visibility";

        public static readonly string[] TitleOptions = { "Mr", "Mrs", "Miss", "Ms", "Dr", "Prof", "Hon", "Rev", "Adv", "Eng", "Other" };
        public static readonly string[] IndividualTypeOptions = { "Student", "Employee", "Employer", "Farmer", "Teacher", "Lecturer", "Activist", "Entrepreneur", "Professional", "Job Seeker", "Volunteer", "Retired", "Other" };
        public static readonly string[] ProfileTagSuggestions = { "Verified", "Service Provider", "Customer", "Partner", "Community Member", "SME", "Enterprise", "Public Entity", "Non-profit" };
        public static readonly string[] InterestTagSuggestions = { "Employment", "Education", "Agriculture", "Technology", "Finance", "Health", "Business", "Community", "Public Services", "Training" };
        public static readonly string[] LanguageOptions = { "English", "Afrikaans", "Oshiwambo", "Otjiherero", "Nama/Damara", "Rukwangali", "Silozi", "German", "Portuguese", "Other" };
        public static readonly string[] ContactMethodOptions = { "Email", "SMS", "Phone", "In-app" };
        public static readonly string[] DigestOptions = { "Immediate", "Daily", "Weekly", "Off" };
        public static readonly string[] PortalLandingOptions = { "Home", "My Profile", "Online Forms" };
        public static readonly string[] VisibilityOptions = { "Private", "Platform Members", "Public" };

        public static EntityProfileAttributes Load(BSABEntities db, long entityId)
        {
            if (!HasExtendedProfile(db)) return new EntityProfileAttributes();

            var row = db.Database.SqlQuery<EntityProfileAttributeRow>(@"
SELECT TOP (1)
    title AS Title,
    region AS RegionId,
    constituency AS ConstituencyId,
    geolocation AS Geolocation,
    individual_types AS IndividualTypes,
    profile_tags AS ProfileTags,
    interest_tags AS InterestTags,
    preferred_language AS PreferredLanguage,
    preferred_contact_method AS PreferredContactMethod,
    notification_digest AS NotificationDigest,
    preferred_portal_landing AS PreferredPortalLanding,
    notification_email AS NotificationEmail,
    notification_sms AS NotificationSms,
    notification_push AS NotificationPush,
    notification_marketing AS NotificationMarketing,
    privacy_profile_visibility AS PrivacyProfileVisibility,
    privacy_discoverable AS PrivacyDiscoverable,
    privacy_show_contact_details AS PrivacyShowContactDetails,
    privacy_allow_messages AS PrivacyAllowMessages,
    privacy_personalized_services AS PrivacyPersonalizedServices
FROM dbo.entities
WHERE id=@entity AND ISNULL(is_deleted,0)=0;", new SqlParameter("@entity", entityId)).FirstOrDefault();

            if (row == null) return new EntityProfileAttributes { Available = true };
            return new EntityProfileAttributes
            {
                Available = true,
                Title = row.Title ?? "",
                RegionId = row.RegionId,
                ConstituencyId = row.ConstituencyId,
                Geolocation = row.Geolocation ?? "",
                IndividualTypes = Split(row.IndividualTypes),
                ProfileTags = Split(row.ProfileTags),
                InterestTags = Split(row.InterestTags),
                PreferredLanguage = ValueOrDefault(row.PreferredLanguage, "English"),
                PreferredContactMethod = ValueOrDefault(row.PreferredContactMethod, "Email"),
                NotificationDigest = ValueOrDefault(row.NotificationDigest, "Immediate"),
                PreferredPortalLanding = ValueOrDefault(row.PreferredPortalLanding, "Home"),
                NotificationEmail = row.NotificationEmail ?? true,
                NotificationSms = row.NotificationSms ?? false,
                NotificationPush = row.NotificationPush ?? true,
                NotificationMarketing = row.NotificationMarketing ?? false,
                PrivacyProfileVisibility = ValueOrDefault(row.PrivacyProfileVisibility, "Private"),
                PrivacyDiscoverable = row.PrivacyDiscoverable ?? true,
                PrivacyShowContactDetails = row.PrivacyShowContactDetails ?? false,
                PrivacyAllowMessages = row.PrivacyAllowMessages ?? true,
                PrivacyPersonalizedServices = row.PrivacyPersonalizedServices ?? true
            };
        }

        public static void Save(BSABEntities db, long entityId, long? updatedBy, EntityProfileAttributes attributes)
        {
            if (!HasExtendedProfile(db))
                throw new InvalidOperationException("The extended entity profile migration has not been applied.");

            db.Database.ExecuteSqlCommand(@"
UPDATE dbo.entities SET
    title=@title,
    region=@region,
    constituency=@constituency,
    geolocation=@geolocation,
    individual_types=@individualTypes,
    profile_tags=@profileTags,
    interest_tags=@interestTags,
    preferred_language=@preferredLanguage,
    preferred_contact_method=@preferredContactMethod,
    notification_digest=@notificationDigest,
    preferred_portal_landing=@preferredPortalLanding,
    notification_email=@notificationEmail,
    notification_sms=@notificationSms,
    notification_push=@notificationPush,
    notification_marketing=@notificationMarketing,
    privacy_profile_visibility=@privacyProfileVisibility,
    privacy_discoverable=@privacyDiscoverable,
    privacy_show_contact_details=@privacyShowContactDetails,
    privacy_allow_messages=@privacyAllowMessages,
    privacy_personalized_services=@privacyPersonalizedServices,
    date_updated=GETDATE(), updated_by=@updatedBy, is_sync=1
WHERE id=@entity AND ISNULL(is_deleted,0)=0;",
                new SqlParameter("@title", DbValue(AllowedOrNull(attributes.Title, TitleOptions))),
                new SqlParameter("@region", DbValue(attributes.RegionId)),
                new SqlParameter("@constituency", DbValue(attributes.ConstituencyId)),
                new SqlParameter("@geolocation", DbValue(Clean(attributes.Geolocation, 200))),
                new SqlParameter("@individualTypes", DbValue(JoinAllowed(attributes.IndividualTypes, IndividualTypeOptions))),
                new SqlParameter("@profileTags", DbValue(Join(attributes.ProfileTags, 30, 60))),
                new SqlParameter("@interestTags", DbValue(Join(attributes.InterestTags, 30, 60))),
                new SqlParameter("@preferredLanguage", AllowedOrDefault(attributes.PreferredLanguage, LanguageOptions, "English")),
                new SqlParameter("@preferredContactMethod", AllowedOrDefault(attributes.PreferredContactMethod, ContactMethodOptions, "Email")),
                new SqlParameter("@notificationDigest", AllowedOrDefault(attributes.NotificationDigest, DigestOptions, "Immediate")),
                new SqlParameter("@preferredPortalLanding", AllowedOrDefault(attributes.PreferredPortalLanding, PortalLandingOptions, "Home")),
                new SqlParameter("@notificationEmail", attributes.NotificationEmail),
                new SqlParameter("@notificationSms", attributes.NotificationSms),
                new SqlParameter("@notificationPush", attributes.NotificationPush),
                new SqlParameter("@notificationMarketing", attributes.NotificationMarketing),
                new SqlParameter("@privacyProfileVisibility", AllowedOrDefault(attributes.PrivacyProfileVisibility, VisibilityOptions, "Private")),
                new SqlParameter("@privacyDiscoverable", attributes.PrivacyDiscoverable),
                new SqlParameter("@privacyShowContactDetails", attributes.PrivacyShowContactDetails),
                new SqlParameter("@privacyAllowMessages", attributes.PrivacyAllowMessages),
                new SqlParameter("@privacyPersonalizedServices", attributes.PrivacyPersonalizedServices),
                new SqlParameter("@updatedBy", DbValue(updatedBy)),
                new SqlParameter("@entity", entityId));
        }

        public static bool IsLocalityValid(BSABEntities db, long? regionId, long? constituencyId, long? cityTownId)
        {
            if (!regionId.HasValue) return !constituencyId.HasValue;
            var validRegion = db.Database.SqlQuery<int>("SELECT COUNT(1) FROM dbo.regions WHERE id=@id AND ISNULL(is_deleted,0)=0;", new SqlParameter("@id", regionId.Value)).Single() > 0;
            if (!validRegion) return false;
            if (constituencyId.HasValue && db.Database.SqlQuery<int>("SELECT COUNT(1) FROM dbo.constituencies WHERE id=@id AND region=@region AND ISNULL(is_deleted,0)=0;", new SqlParameter("@id", constituencyId.Value), new SqlParameter("@region", regionId.Value)).Single() == 0) return false;
            if (cityTownId.HasValue)
            {
                var validCity = db.Database.SqlQuery<int>(@"SELECT COUNT(1) FROM dbo.citytowns
WHERE id=@id AND ISNULL(is_deleted,0)=0 AND (region=@region OR region IS NULL);", new SqlParameter("@id", cityTownId.Value), new SqlParameter("@region", regionId.Value)).Single() > 0;
                if (!validCity) return false;
            }
            return true;
        }

        internal static bool HasExtendedProfile(BSABEntities db) => db.Database.SqlQuery<int>(
            "SELECT CASE WHEN COL_LENGTH('dbo.entities',@column) IS NULL THEN 0 ELSE 1 END;",
            new SqlParameter("@column", RequiredColumn)).Single() == 1;

        private static List<string> Split(string? value) => (value ?? "")
            .Split(new[] { ';', ',', '|', '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Where(item => !string.IsNullOrWhiteSpace(item))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();

        private static string? Join(IEnumerable<string>? values, int maxCount, int maxLength)
        {
            var cleaned = (values ?? Array.Empty<string>()).Select(value => Clean(value, maxLength))
                .Where(value => !string.IsNullOrWhiteSpace(value)).Distinct(StringComparer.OrdinalIgnoreCase).Take(maxCount).ToList();
            return cleaned.Count == 0 ? null : string.Join(";", cleaned);
        }

        private static string? JoinAllowed(IEnumerable<string>? values, IEnumerable<string> allowed)
        {
            var accepted = new HashSet<string>(allowed, StringComparer.OrdinalIgnoreCase);
            var cleaned = (values ?? Array.Empty<string>()).Select(value => Clean(value, 80))
                .Where(value => value != null && accepted.Contains(value)).Distinct(StringComparer.OrdinalIgnoreCase).Take(12).ToList();
            return cleaned.Count == 0 ? null : string.Join(";", cleaned);
        }

        private static string? AllowedOrNull(string? value, IEnumerable<string> allowed)
        {
            var cleaned = Clean(value, 50);
            return cleaned != null && allowed.Contains(cleaned, StringComparer.OrdinalIgnoreCase) ? cleaned : null;
        }

        private static string AllowedOrDefault(string? value, IEnumerable<string> allowed, string fallback) => AllowedOrNull(value, allowed) ?? fallback;

        private static string? Clean(string? value, int maxLength)
        {
            value = value?.Trim();
            if (string.IsNullOrWhiteSpace(value)) return null;
            return value.Length <= maxLength ? value : value[..maxLength];
        }

        private static string ValueOrDefault(string? value, string fallback) => string.IsNullOrWhiteSpace(value) ? fallback : value;
        private static object DbValue(object? value) => value ?? DBNull.Value;

        private sealed class EntityProfileAttributeRow
        {
            public string? Title { get; set; }
            public long? RegionId { get; set; }
            public long? ConstituencyId { get; set; }
            public string? Geolocation { get; set; }
            public string? IndividualTypes { get; set; }
            public string? ProfileTags { get; set; }
            public string? InterestTags { get; set; }
            public string? PreferredLanguage { get; set; }
            public string? PreferredContactMethod { get; set; }
            public string? NotificationDigest { get; set; }
            public string? PreferredPortalLanding { get; set; }
            public bool? NotificationEmail { get; set; }
            public bool? NotificationSms { get; set; }
            public bool? NotificationPush { get; set; }
            public bool? NotificationMarketing { get; set; }
            public string? PrivacyProfileVisibility { get; set; }
            public bool? PrivacyDiscoverable { get; set; }
            public bool? PrivacyShowContactDetails { get; set; }
            public bool? PrivacyAllowMessages { get; set; }
            public bool? PrivacyPersonalizedServices { get; set; }
        }
    }
}
