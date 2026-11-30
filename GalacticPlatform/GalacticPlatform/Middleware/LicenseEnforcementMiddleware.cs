using Microsoft.Extensions.Options;
using ThePlatformCore.Services.Licensing;

namespace ThePlatformCore.Middleware;

public sealed class LicenseEnforcementMiddleware
{
    private readonly RequestDelegate _next;
    private readonly LicensingOptions _options;

    public LicenseEnforcementMiddleware(RequestDelegate next, IOptions<LicensingOptions> options)
    {
        _next = next;
        _options = options.Value;
    }

    public async Task InvokeAsync(
        HttpContext context,
        ILicenseValidationService licenseValidationService,
        IActiveUserTracker activeUserTracker)
    {
        if (!_options.Enforce)
        {
            context.Session.SetString(LicenseSessionExtensions.EnforcementBypassKey, "1");
            await _next(context);
            return;
        }

        context.Session.Remove(LicenseSessionExtensions.EnforcementBypassKey);

        if (IsExcludedPath(context.Request.Path))
        {
            await _next(context);
            return;
        }

        var result = await licenseValidationService.ValidateAsync(context.RequestAborted);
        context.Session.RegisterLicenseValidation(result);

        if (!result.IsValid)
        {
            await RejectAsync(context, StatusCodes.Status403Forbidden, result.Message, "/License");
            return;
        }

        if (context.User.Identity?.IsAuthenticated == true)
        {
            var userKey = context.User.Identity.Name ?? context.User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? context.Session.Id;
            var window = TimeSpan.FromMinutes(Math.Max(1, _options.ActiveUserWindowMinutes));

            if (!activeUserTracker.TryActivate(userKey, result.License?.MaxUsers ?? 0, window, out _))
            {
                await RejectAsync(context, StatusCodes.Status429TooManyRequests, "Maximum active licensed users reached.", "/License/LimitExceeded");
                return;
            }
        }

        var requiredFeatures = GetRequiredFeatures(context);
        var missingFeature = requiredFeatures.FirstOrDefault(feature => !context.Session.HasLicensedFeature(feature));
        if (missingFeature != null)
        {
            await RejectFeatureAsync(context, missingFeature);
            return;
        }

        await _next(context);
    }

    private static IReadOnlyList<string> GetRequiredFeatures(HttpContext context)
    {
        var path = context.Request.Path;
        var features = new List<string>();

        if (path.StartsWithSegments("/RegTech/Firm", StringComparison.OrdinalIgnoreCase)
            || path.StartsWithSegments("/RegTech/Portal", StringComparison.OrdinalIgnoreCase))
        {
            features.Add(LicenseFeatureCatalog.Portal);
            features.Add("REGULATORY_SUPERVISION");
            return features;
        }

        if (path.StartsWithSegments("/RegTech", StringComparison.OrdinalIgnoreCase))
        {
            features.Add("REGULATORY_SUPERVISION");
            return features;
        }

        if (path.StartsWithSegments("/Portal", StringComparison.OrdinalIgnoreCase))
        {
            features.Add(LicenseFeatureCatalog.Portal);

            if (path.StartsWithSegments("/Portal/ERecruitment", StringComparison.OrdinalIgnoreCase)) features.Add("E_RECRUITMENT");
            if (path.StartsWithSegments("/Portal/Procurement", StringComparison.OrdinalIgnoreCase)) features.Add("PROCUREMENT");
            if (path.StartsWithSegments("/Portal/Regulatory", StringComparison.OrdinalIgnoreCase)) features.Add("REGULATORY_SUPERVISION");
            if (path.StartsWithSegments("/Portal/Forms", StringComparison.OrdinalIgnoreCase)) features.Add(LicenseFeatureCatalog.Forms);
            if (path.StartsWithSegments("/Portal/Workflows", StringComparison.OrdinalIgnoreCase)) features.Add(LicenseFeatureCatalog.Workflows);
            if (path.StartsWithSegments("/Portal/Profile", StringComparison.OrdinalIgnoreCase)
                || path.StartsWithSegments("/Portal/Entity", StringComparison.OrdinalIgnoreCase)
                || path.StartsWithSegments("/Portal/EntityDashboard", StringComparison.OrdinalIgnoreCase))
            {
                features.Add(LicenseFeatureCatalog.EntityProfiles);
            }

            if (path.StartsWithSegments("/Portal/Billing", StringComparison.OrdinalIgnoreCase)) features.Add("PAYMENT_PROCESSING");
            if (path.StartsWithSegments("/Portal/Forms", StringComparison.OrdinalIgnoreCase)
                && string.Equals(context.Request.Query["tab"], "submissions", StringComparison.OrdinalIgnoreCase))
            {
                features.Add(LicenseFeatureCatalog.Submissions);
            }

            return features;
        }

        if (IsPortalLandingRequest(path) && context.User.Identity?.IsAuthenticated != true)
        {
            features.Add(LicenseFeatureCatalog.Portal);
        }

        if (path.StartsWithSegments("/ERecruitment", StringComparison.OrdinalIgnoreCase)) features.Add("E_RECRUITMENT");
        if (path.StartsWithSegments("/Procurement", StringComparison.OrdinalIgnoreCase)) features.Add("PROCUREMENT");
        if (path.StartsWithSegments("/Regulatory", StringComparison.OrdinalIgnoreCase)) features.Add("REGULATORY_SUPERVISION");
        if (path.StartsWithSegments("/Wallet", StringComparison.OrdinalIgnoreCase)) features.Add("UNIFIED_WALLET_CORE");
        if (path.StartsWithSegments("/Billing", StringComparison.OrdinalIgnoreCase)) features.Add("PAYMENT_PROCESSING");
        if (path.StartsWithSegments("/EntityDashboard", StringComparison.OrdinalIgnoreCase)) features.Add(LicenseFeatureCatalog.EntityProfiles);
        if (path.StartsWithSegments("/Subscription", StringComparison.OrdinalIgnoreCase)
            || path.StartsWithSegments("/Account/Subscriptions", StringComparison.OrdinalIgnoreCase)) features.Add(LicenseFeatureCatalog.Subscriptions);
        if (path.StartsWithSegments("/Account/ManageProfile", StringComparison.OrdinalIgnoreCase)
            || path.StartsWithSegments("/Account/Profile", StringComparison.OrdinalIgnoreCase)) features.Add(LicenseFeatureCatalog.EntityProfiles);
        if (path.StartsWithSegments("/FormViews", StringComparison.OrdinalIgnoreCase)
            || path.StartsWithSegments("/Forms", StringComparison.OrdinalIgnoreCase)) features.Add(LicenseFeatureCatalog.Forms);
        if (path.StartsWithSegments("/Forms/Submissions", StringComparison.OrdinalIgnoreCase)
            || path.StartsWithSegments("/Forms/MySubmissions", StringComparison.OrdinalIgnoreCase)
            || ((path.StartsWithSegments("/Forms", StringComparison.OrdinalIgnoreCase)
                    || path.StartsWithSegments("/FormViews", StringComparison.OrdinalIgnoreCase))
                && string.Equals(context.Request.Query["tab"], "submissions", StringComparison.OrdinalIgnoreCase)))
        {
            features.Add(LicenseFeatureCatalog.Submissions);
        }

        if (path.StartsWithSegments("/WorkViews/Builder", StringComparison.OrdinalIgnoreCase)
            || path.StartsWithSegments("/Workflow/Builder", StringComparison.OrdinalIgnoreCase))
        {
            features.Add(LicenseFeatureCatalog.WorkflowBuilder);
        }
        else if (path.StartsWithSegments("/WorkViews", StringComparison.OrdinalIgnoreCase)
            || path.StartsWithSegments("/Workflow", StringComparison.OrdinalIgnoreCase))
        {
            features.Add(LicenseFeatureCatalog.Workflows);
        }

        if (path.StartsWithSegments("/ReportViews/Builder", StringComparison.OrdinalIgnoreCase))
        {
            features.Add(LicenseFeatureCatalog.Reports);
            features.Add(LicenseFeatureCatalog.ReportBuilder);
        }
        else if (path.StartsWithSegments("/ReportViews", StringComparison.OrdinalIgnoreCase)
            || path.StartsWithSegments("/Reports", StringComparison.OrdinalIgnoreCase))
        {
            features.Add(LicenseFeatureCatalog.Reports);
        }

        if (path.StartsWithSegments("/Developer", StringComparison.OrdinalIgnoreCase)
            || path.StartsWithSegments("/Module/Developer", StringComparison.OrdinalIgnoreCase)) features.Add(LicenseFeatureCatalog.Developer);
        if (path.StartsWithSegments("/UserManagement", StringComparison.OrdinalIgnoreCase)
            && !path.StartsWithSegments("/UserManagement/MyUserAccount", StringComparison.OrdinalIgnoreCase)
            && !path.StartsWithSegments("/UserManagement/ChangeMyPassword", StringComparison.OrdinalIgnoreCase))
        {
            features.Add(LicenseFeatureCatalog.UserManagement);
        }

        if (path.StartsWithSegments("/Account/SystemSetting", StringComparison.OrdinalIgnoreCase)) features.Add(LicenseFeatureCatalog.SystemSettings);
        if (path.StartsWithSegments("/ApiBuilder", StringComparison.OrdinalIgnoreCase)) features.Add(LicenseFeatureCatalog.ApiBuilder);
        if (string.Equals(path.Value?.TrimEnd('/'), "/App", StringComparison.OrdinalIgnoreCase)
            || path.StartsWithSegments("/App/Index", StringComparison.OrdinalIgnoreCase)
            || path.StartsWithSegments("/App/Builder", StringComparison.OrdinalIgnoreCase)
            || path.StartsWithSegments("/App/MenuDesigner", StringComparison.OrdinalIgnoreCase)
            || path.StartsWithSegments("/App/Create", StringComparison.OrdinalIgnoreCase)
            || path.StartsWithSegments("/App/Edit", StringComparison.OrdinalIgnoreCase)
            || path.StartsWithSegments("/App/Delete", StringComparison.OrdinalIgnoreCase)) features.Add(LicenseFeatureCatalog.AppBuilder);
        if (path.StartsWithSegments("/USSDBuilder", StringComparison.OrdinalIgnoreCase)) features.Add(LicenseFeatureCatalog.UssdBuilder);

        return features;
    }

    private static bool IsPortalLandingRequest(PathString path)
    {
        return path == "/"
            || path.Equals("/Home", StringComparison.OrdinalIgnoreCase)
            || path.Equals("/Home/Index", StringComparison.OrdinalIgnoreCase);
    }

    private bool IsExcludedPath(PathString requestPath)
    {
        return _options.ExcludedPathPrefixes.Any(prefix =>
            !string.IsNullOrWhiteSpace(prefix) &&
            requestPath.StartsWithSegments(prefix.TrimEnd('/'), StringComparison.OrdinalIgnoreCase));
    }

    private static async Task RejectAsync(HttpContext context, int statusCode, string message, string redirectPath)
    {
        if (WantsJson(context))
        {
            context.Response.StatusCode = statusCode;
            context.Response.ContentType = "application/json";
            await context.Response.WriteAsJsonAsync(new
            {
                status = "license_blocked",
                message
            });
            return;
        }

        context.Response.Redirect(context.Request.PathBase.Add(new PathString(redirectPath)).ToUriComponent());
    }

    private static async Task RejectFeatureAsync(HttpContext context, string feature)
    {
        var message = $"The {feature} feature is not included in the current license.";
        if (WantsJson(context))
        {
            context.Response.StatusCode = StatusCodes.Status403Forbidden;
            context.Response.ContentType = "application/json";
            await context.Response.WriteAsJsonAsync(new
            {
                status = "feature_not_licensed",
                feature,
                message
            });
            return;
        }

        if (string.Equals(feature, LicenseFeatureCatalog.Portal, StringComparison.OrdinalIgnoreCase))
        {
            context.Response.Redirect(context.Request.PathBase.Add(new PathString("/Identity/Account/Login")).ToUriComponent());
            return;
        }

        context.Response.Redirect(context.Request.PathBase.Add(new PathString("/Home")).ToUriComponent());
    }

    private static bool WantsJson(HttpContext context)
    {
        var path = context.Request.Path.Value ?? "";
        var accept = context.Request.Headers.Accept.ToString();
        var requestedWith = context.Request.Headers["X-Requested-With"].ToString();

        return path.StartsWith("/api", StringComparison.OrdinalIgnoreCase) ||
               accept.Contains("application/json", StringComparison.OrdinalIgnoreCase) ||
               string.Equals(requestedWith, "XMLHttpRequest", StringComparison.OrdinalIgnoreCase);
    }
}
