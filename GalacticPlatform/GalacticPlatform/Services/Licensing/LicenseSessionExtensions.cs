using System.Text;
using System.Text.Json;
using ThePlatformCore.Models.Licensing;

namespace ThePlatformCore.Services.Licensing;

public static class LicenseSessionExtensions
{
    public const string IsValidKey = "LICENSE_IS_VALID";
    public const string StatusKey = "LICENSE_STATUS";
    public const string MessageKey = "LICENSE_MESSAGE";
    public const string CustomerKey = "LICENSE_CUSTOMER";
    public const string ApplicationKey = "LICENSE_APPLICATION";
    public const string ApplicationTypeKey = "LICENSE_APPLICATION_TYPE";
    public const string IssuedOnKey = "LICENSE_ISSUED_ON";
    public const string ExpiresOnKey = "LICENSE_EXPIRES_ON";
    public const string MaxUsersKey = "LICENSE_MAX_USERS";
    public const string MachineBindingKey = "LICENSE_MACHINE_BINDING";
    public const string CurrentMachineBindingKey = "LICENSE_CURRENT_MACHINE_BINDING";
    public const string FeaturesKey = "LICENSE_FEATURES";
    public const string FeaturesJsonKey = "LICENSE_FEATURES_JSON";
    public const string FeatureCountKey = "LICENSE_FEATURE_COUNT";
    public const string FeatureFlagPrefix = "LICENSE_FEATURE_";
    public const string EnforcementBypassKey = "LICENSE_ENFORCEMENT_BYPASS";

    public static void RegisterLicenseValidation(this ISession session, LicenseValidationResult result)
    {
        ArgumentNullException.ThrowIfNull(session);
        ArgumentNullException.ThrowIfNull(result);

        ClearFeatureFlags(session);

        session.SetString(IsValidKey, result.IsValid ? "1" : "0");
        session.SetString(StatusKey, result.Status ?? "");
        session.SetString(MessageKey, result.Message ?? "");
        session.SetString(CurrentMachineBindingKey, result.CurrentMachineBinding ?? "");

        if (!result.IsValid || result.License == null)
        {
            ClearLicenseValues(session);
            return;
        }

        var license = result.License;
        var features = (license.Features ?? [])
            .Where(feature => !string.IsNullOrWhiteSpace(feature))
            .Select(feature => feature.Trim())
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .OrderBy(feature => feature, StringComparer.OrdinalIgnoreCase)
            .ToArray();

        session.SetString(CustomerKey, license.Customer ?? "");
        session.SetString(ApplicationKey, license.Application ?? "");
        session.SetString(ApplicationTypeKey, LicenseApplicationTypes.Normalize(license.ApplicationType));
        session.SetString(IssuedOnKey, license.IssuedOn.ToUniversalTime().ToString("O"));
        session.SetString(ExpiresOnKey, license.ExpiresOn.ToUniversalTime().ToString("O"));
        session.SetString(MaxUsersKey, license.MaxUsers.ToString());
        session.SetString(MachineBindingKey, license.MachineBinding ?? "");
        session.SetString(FeaturesKey, string.Join("|", features));
        session.SetString(FeaturesJsonKey, JsonSerializer.Serialize(features));
        session.SetString(FeatureCountKey, features.Length.ToString());

        foreach (var feature in features)
        {
            var key = FeatureFlagPrefix + NormalizeFeatureKey(feature);
            session.SetString(key, "1");
        }
    }

    public static bool HasLicensedFeature(this ISession session, string feature)
    {
        if (session.GetString(EnforcementBypassKey) == "1")
        {
            return true;
        }

        if (string.IsNullOrWhiteSpace(feature))
        {
            return false;
        }

        var key = FeatureFlagPrefix + NormalizeFeatureKey(feature);
        return session.GetString(IsValidKey) == "1" && session.GetString(key) == "1";
    }

    public static string GetLicensedApplicationType(this ISession session)
    {
        ArgumentNullException.ThrowIfNull(session);
        return LicenseApplicationTypes.Normalize(session.GetString(ApplicationTypeKey));
    }

    private static void ClearLicenseValues(ISession session)
    {
        session.Remove(CustomerKey);
        session.Remove(ApplicationKey);
        session.Remove(ApplicationTypeKey);
        session.Remove(IssuedOnKey);
        session.Remove(ExpiresOnKey);
        session.Remove(MaxUsersKey);
        session.Remove(MachineBindingKey);
        session.Remove(FeaturesKey);
        session.Remove(FeaturesJsonKey);
        session.Remove(FeatureCountKey);
    }

    private static void ClearFeatureFlags(ISession session)
    {
        foreach (var key in session.Keys.Where(key => key.StartsWith(FeatureFlagPrefix, StringComparison.OrdinalIgnoreCase)).ToArray())
        {
            session.Remove(key);
        }
    }

    private static string NormalizeFeatureKey(string feature)
    {
        var builder = new StringBuilder(feature.Length);

        foreach (var character in feature.Trim().ToUpperInvariant())
        {
            builder.Append(char.IsLetterOrDigit(character) ? character : '_');
        }

        return builder.ToString().Trim('_');
    }
}
