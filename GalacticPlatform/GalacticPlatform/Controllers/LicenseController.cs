using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using ThePlatformCore.Models.Licensing;
using ThePlatformCore.Services.Licensing;

namespace ThePlatformCore.Controllers;

public class LicenseController : Controller
{
    private static readonly string[] DefaultLicenseFeatures =
    [
        LicenseFeatureCatalog.Workflows,
        LicenseFeatureCatalog.Submissions,
        LicenseFeatureCatalog.Subscriptions,
        LicenseFeatureCatalog.Forms,
        LicenseFeatureCatalog.EntityProfiles,
        LicenseFeatureCatalog.ApiBuilder,
        LicenseFeatureCatalog.AppBuilder,
        LicenseFeatureCatalog.Developer,
        LicenseFeatureCatalog.Portal,
        LicenseFeatureCatalog.Reports,
        LicenseFeatureCatalog.ReportBuilder,
        LicenseFeatureCatalog.SubscriptionManagement,
        LicenseFeatureCatalog.SystemSettings,
        LicenseFeatureCatalog.UserManagement,
        LicenseFeatureCatalog.UssdBuilder,
        LicenseFeatureCatalog.WorkflowBuilder,
        LicenseFeatureCatalog.UssdEngine
    ];

    private readonly ILicenseStore _licenseStore;
    private readonly ILicenseValidationService _licenseValidationService;
    private readonly IActiveUserTracker _activeUserTracker;
    private readonly LicensingOptions _options;
    private readonly ILogger<LicenseController> _logger;

    public LicenseController(
        ILicenseStore licenseStore,
        ILicenseValidationService licenseValidationService,
        IActiveUserTracker activeUserTracker,
        IOptions<LicensingOptions> options,
        ILogger<LicenseController> logger)
    {
        _licenseStore = licenseStore;
        _licenseValidationService = licenseValidationService;
        _activeUserTracker = activeUserTracker;
        _options = options.Value;
        _logger = logger;
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> Index(string? message = null)
    {
        var model = await BuildStatusViewModelAsync(message);
        return View(model);
    }

    [HttpPost]
    [AllowAnonymous]
    [ValidateAntiForgeryToken]
    [RequestSizeLimit(256 * 1024)]
    public async Task<IActionResult> Install(IFormFile? licenseFile, string? licenseJson, string? setupKey)
    {
        if (!CanInstallLicense(setupKey))
        {
            return RedirectToAction(nameof(Index), new { message = "License installation requires a system administrator, the configured setup key, or a localhost request when no setup key is configured." });
        }

        var json = "";
        if (licenseFile != null && licenseFile.Length > 0)
        {
            using var reader = new StreamReader(licenseFile.OpenReadStream());
            json = await reader.ReadToEndAsync(HttpContext.RequestAborted);
        }
        else if (!string.IsNullOrWhiteSpace(licenseJson))
        {
            json = licenseJson;
        }

        if (string.IsNullOrWhiteSpace(json))
        {
            return RedirectToAction(nameof(Index), new { message = "No license file or JSON payload was supplied." });
        }

        var validation = _licenseValidationService.ValidateCandidate(json);
        if (!validation.IsValid)
        {
            return RedirectToAction(nameof(Index), new { message = validation.Message });
        }

        try
        {
            await _licenseStore.SaveLicenseAsync(json, HttpContext.RequestAborted);
            HttpContext.Session.RegisterLicenseValidation(validation);
            return RedirectToAction(nameof(Index), new { message = "License installed successfully." });
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            _logger.LogWarning(ex, "The license could not be written.");
            return RedirectToAction(nameof(Index), new { message = "The server could not save the license file." });
        }
    }

    [HttpPost]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> GenerateCommand(LicenseStatusViewModel request)
    {
        if (!IsSystemAdministrator())
        {
            return Forbid();
        }

        var form = request.LicenseGenerator ?? new LicenseCommandFormModel();
        var model = await BuildStatusViewModelAsync(generator: form);

        form.Customer = form.Customer?.Trim() ?? string.Empty;
        form.Application = form.Application?.Trim() ?? string.Empty;
        form.ApplicationType = form.ApplicationType?.Trim() ?? string.Empty;
        form.ProjectPath = form.ProjectPath?.Trim() ?? string.Empty;
        form.PrivateKeyPath = form.PrivateKeyPath?.Trim() ?? string.Empty;
        form.OutputPath = form.OutputPath?.Trim() ?? string.Empty;
        form.MachineBindingMode = form.MachineBindingMode?.Trim().ToUpperInvariant() ?? string.Empty;
        form.SelectedFeatures = (form.SelectedFeatures ?? new List<string>())
            .Where(feature => !string.IsNullOrWhiteSpace(feature))
            .Select(feature => feature.Trim().ToUpperInvariant())
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();

        if (form.MachineBindingMode == "CURRENT")
        {
            form.MachineBinding = model.Validation.CurrentMachineBinding;
        }
        else if (form.MachineBindingMode == "NONE")
        {
            form.MachineBinding = null;
        }
        else
        {
            form.MachineBinding = form.MachineBinding?.Trim().ToUpperInvariant();
        }

        ValidateGenerator(form, model);

        if (ModelState.IsValid)
        {
            form.ApplicationType = LicenseApplicationTypes.Normalize(form.ApplicationType);
            model.GeneratedCommand = BuildGeneratorCommand(form);
        }

        model.LicenseGenerator = form;
        return View("Index", model);
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> LimitExceeded()
    {
        var model = await BuildStatusViewModelAsync("Maximum active licensed users reached.");
        return View("Index", model);
    }

    private async Task<LicenseStatusViewModel> BuildStatusViewModelAsync(
        string? message = null,
        LicenseCommandFormModel? generator = null)
    {
        var validation = await _licenseValidationService.ValidateAsync(HttpContext.RequestAborted);
        HttpContext.Session.RegisterLicenseValidation(validation);

        var availableFeatures = GetAvailableFeatures();
        var activeWindow = TimeSpan.FromMinutes(Math.Max(1, _options.ActiveUserWindowMinutes));

        return new LicenseStatusViewModel
        {
            Validation = validation,
            ActiveUsers = _activeUserTracker.GetActiveUsers(activeWindow),
            LicensePath = _licenseStore.LicensePath,
            EnforcementEnabled = _options.Enforce,
            SetupKeyRequired = !string.IsNullOrWhiteSpace(_options.InstallationKey),
            UploadMessage = message,
            AvailableFeatures = availableFeatures,
            CanGenerateLicense = IsSystemAdministrator(),
            LicenseGenerator = generator ?? CreateDefaultGenerator(validation, availableFeatures)
        };
    }

    private static LicenseCommandFormModel CreateDefaultGenerator(
        LicenseValidationResult validation,
        IReadOnlyCollection<string> availableFeatures)
    {
        var available = new HashSet<string>(availableFeatures, StringComparer.OrdinalIgnoreCase);
        return new LicenseCommandFormModel
        {
            MachineBinding = validation.CurrentMachineBinding,
            ApplicationType = LicenseApplicationTypes.Normalize(validation.License?.ApplicationType),
            SelectedFeatures = DefaultLicenseFeatures.Where(available.Contains).ToList()
        };
    }

    private void ValidateGenerator(LicenseCommandFormModel form, LicenseStatusViewModel model)
    {
        if (form.ExpiresOn.Date <= DateTime.UtcNow.Date)
        {
            ModelState.AddModelError("LicenseGenerator.ExpiresOn", "The expiry date must be in the future.");
        }

        if (!string.Equals(form.Application, _options.Application, StringComparison.OrdinalIgnoreCase))
        {
            ModelState.AddModelError("LicenseGenerator.Application", $"Only {_options.Application} licenses can be generated here.");
        }

        if (!LicenseApplicationTypes.IsSupported(form.ApplicationType))
        {
            ModelState.AddModelError("LicenseGenerator.ApplicationType", "Select a valid application type.");
        }

        var available = new HashSet<string>(model.AvailableFeatures, StringComparer.OrdinalIgnoreCase);
        if (form.SelectedFeatures.Count == 0)
        {
            ModelState.AddModelError("LicenseGenerator.SelectedFeatures", "Select at least one licensed feature.");
        }
        else
        {
            var unknownFeatures = form.SelectedFeatures.Where(feature => !available.Contains(feature)).ToArray();
            if (unknownFeatures.Length > 0)
            {
                ModelState.AddModelError("LicenseGenerator.SelectedFeatures", $"Unknown features: {string.Join(", ", unknownFeatures)}.");
            }
        }

        if (form.MachineBindingMode is not ("CURRENT" or "CUSTOM" or "NONE"))
        {
            ModelState.AddModelError("LicenseGenerator.MachineBindingMode", "Select a valid machine-binding option.");
        }
        else if (form.MachineBindingMode != "NONE" && !IsSha256Hash(form.MachineBinding))
        {
            ModelState.AddModelError("LicenseGenerator.MachineBinding", "Machine binding must be a 64-character SHA-256 hexadecimal value.");
        }

        ValidateCommandText("LicenseGenerator.Customer", form.Customer);
        ValidateCommandText("LicenseGenerator.Application", form.Application);
        ValidateCommandText("LicenseGenerator.ApplicationType", form.ApplicationType);
        ValidateCommandText("LicenseGenerator.ProjectPath", form.ProjectPath);
        ValidateCommandText("LicenseGenerator.PrivateKeyPath", form.PrivateKeyPath);
        ValidateCommandText("LicenseGenerator.OutputPath", form.OutputPath);
        ValidateCommandText("LicenseGenerator.MachineBinding", form.MachineBinding);
        ValidateCommandText("LicenseGenerator.SelectedFeatures", string.Join(',', form.SelectedFeatures));
    }

    private void ValidateCommandText(string key, string? value)
    {
        if (!string.IsNullOrEmpty(value) && value.IndexOfAny(['"', '\r', '\n']) >= 0)
        {
            ModelState.AddModelError(key, "Double quotes and line breaks are not allowed in command values.");
        }
    }

    private static bool IsSha256Hash(string? value)
    {
        return !string.IsNullOrWhiteSpace(value) && value.Length == 64 && value.All(Uri.IsHexDigit);
    }

    private static string BuildGeneratorCommand(LicenseCommandFormModel form)
    {
        var orderedFeatures = form.SelectedFeatures
            .OrderBy(feature =>
            {
                var index = Array.FindIndex(DefaultLicenseFeatures, configured =>
                    string.Equals(configured, feature, StringComparison.OrdinalIgnoreCase));
                return index < 0 ? int.MaxValue : index;
            })
            .ThenBy(feature => feature, StringComparer.OrdinalIgnoreCase)
            .ToArray();

        var command = new StringBuilder()
            .Append("dotnet run --project ").Append(FormatArgument(form.ProjectPath))
            .Append(" -- issue")
            .Append(" --private ").Append(FormatArgument(form.PrivateKeyPath))
            .Append(" --out ").Append(FormatArgument(form.OutputPath))
            .Append(" --customer ").Append(FormatArgument(form.Customer))
            .Append(" --application ").Append(FormatArgument(form.Application))
            .Append(" --application-type ").Append(FormatArgument(form.ApplicationType))
            .Append(" --expires ").Append(form.ExpiresOn.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture))
            .Append(" --max-users ").Append(form.MaxUsers.ToString(CultureInfo.InvariantCulture))
            .Append(" --features ").Append(FormatArgument(string.Join(',', orderedFeatures)));

        if (!string.IsNullOrWhiteSpace(form.MachineBinding))
        {
            command.Append(" --machine-binding ").Append(FormatArgument(form.MachineBinding));
        }

        return command.ToString();
    }

    private static string FormatArgument(string value)
    {
        return "'" + value.Replace("'", "''", StringComparison.Ordinal) + "'";
    }

    private bool IsSystemAdministrator()
    {
        if (User.Identity?.IsAuthenticated != true || string.IsNullOrWhiteSpace(User.Identity.Name))
        {
            return false;
        }

        try
        {
            var sessions = GetSessionValues();
            if (!sessions.ContainsKey("ConnectionString"))
            {
                return false;
            }

            using var db = new BSAB_RegulatGen.BSABEntities(BSAB_RegulatGen.Helper.GetSessionConnectionString(sessions));
            var appUser = db.users.FirstOrDefault(user => user.username == User.Identity.Name);
            return appUser?.is_admin == true;
        }
        catch
        {
            return false;
        }
    }

    private Dictionary<string, object> GetSessionValues()
    {
        return HttpContext.Session.Keys.ToDictionary(
            key => key,
            key => (object)(HttpContext.Session.GetString(key) ?? string.Empty));
    }

    private bool CanInstallLicense(string? setupKey)
    {
        if (IsSystemAdministrator())
        {
            return true;
        }

        if (!string.IsNullOrWhiteSpace(_options.InstallationKey))
        {
            return setupKey != null && CryptographicOperations.FixedTimeEquals(
                Encoding.UTF8.GetBytes(_options.InstallationKey),
                Encoding.UTF8.GetBytes(setupKey));
        }

        var remoteIp = HttpContext.Connection.RemoteIpAddress;
        return remoteIp != null && System.Net.IPAddress.IsLoopback(remoteIp);
    }

    private IReadOnlyCollection<string> GetAvailableFeatures()
    {
        var componentCodes = new List<string?>();

        try
        {
            var sessions = GetSessionValues();

            if (sessions.ContainsKey("ConnectionString"))
            {
                using var db = new BSAB_RegulatGen.BSABEntities(BSAB_RegulatGen.Helper.GetSessionConnectionString(sessions));
                componentCodes.AddRange(db.system_components
                    .Where(component => !component.is_deleted)
                    .Select(component => component.code)
                    .ToList());
            }
        }
        catch
        {
            // License installation remains available before an application database is selected.
        }

        return LicenseFeatureCatalog.Build(componentCodes);
    }
}
