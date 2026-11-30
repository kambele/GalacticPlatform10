namespace ThePlatformCore.Services.Licensing;

public static class LicenseFeatureCatalog
{
    public const string Portal = "PORTAL";
    public const string Workflows = "WORKFLOWS";
    public const string Submissions = "SUBMISSIONS";
    public const string Subscriptions = "SUBSCRIPTIONS";
    public const string Forms = "FORMS";
    public const string EntityProfiles = "ENTITY_PROFILES";
    public const string Reports = "REPORTS";
    public const string Developer = "DEVELOPER";
    public const string UserManagement = "USER_MANAGEMENT";
    public const string SystemSettings = "SYSTEM_SETTINGS";
    public const string WorkflowBuilder = "WORKFLOW_BUILDER";
    public const string ApiBuilder = "API_BUILDER";
    public const string AppBuilder = "APP_BUILDER";
    public const string UssdBuilder = "USSD_BUILDER";
    public const string ReportBuilder = "REPORT_BUILDER";
    public const string SubscriptionManagement = "SUBSCRIPTION_MANAGEMENT";
    public const string UssdEngine = "USSD_ENGINE";

    public static IReadOnlyList<string> PlatformFeatures { get; } =
    [
        Portal,
        Workflows,
        Submissions,
        Subscriptions,
        Forms,
        EntityProfiles,
        Reports,
        Developer,
        UserManagement,
        SystemSettings,
        WorkflowBuilder,
        ApiBuilder,
        AppBuilder,
        UssdBuilder,
        ReportBuilder,
        SubscriptionManagement,
        UssdEngine
    ];

    public static IReadOnlyList<string> Build(IEnumerable<string?> systemComponentCodes)
    {
        return systemComponentCodes
            .Where(code => !string.IsNullOrWhiteSpace(code))
            .Select(code => code!.Trim())
            .Concat(PlatformFeatures)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .OrderBy(code => code, StringComparer.OrdinalIgnoreCase)
            .ToArray();
    }
}
