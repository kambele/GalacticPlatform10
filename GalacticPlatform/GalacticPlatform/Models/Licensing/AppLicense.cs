using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using ThePlatformCore.Services.Licensing;

namespace ThePlatformCore.Models.Licensing;

public class AppLicense
{
    public string Customer { get; set; } = "";
    public string Application { get; set; } = "";
    public string ApplicationType { get; set; } = LicenseApplicationTypes.Standard;
    public DateTime IssuedOn { get; set; }
    public DateTime ExpiresOn { get; set; }
    public int MaxUsers { get; set; }
    public List<string> Features { get; set; } = new();
    public string? MachineBinding { get; set; }
}

public static class LicenseApplicationTypes
{
    public const string Standard = "Standard";
    public const string Regulatory = "Regulatory";

    public static IReadOnlyList<string> All { get; } = [Standard, Regulatory];

    public static string Normalize(string? value)
    {
        if (string.Equals(value, Regulatory, StringComparison.OrdinalIgnoreCase))
        {
            return Regulatory;
        }

        return Standard;
    }

    public static bool IsSupported(string? value)
    {
        return All.Any(item => string.Equals(item, value, StringComparison.OrdinalIgnoreCase));
    }
}

public class SignedLicense
{
    public AppLicense License { get; set; } = new();
    public string Signature { get; set; } = "";
}

public class LicenseValidationResult
{
    public bool IsValid { get; set; }
    public string Status { get; set; } = "INVALID";
    public string Message { get; set; } = "";
    public SignedLicense? SignedLicense { get; set; }
    public string CurrentMachineBinding { get; set; } = "";
    public DateTime CheckedAt { get; set; } = DateTime.UtcNow;

    [JsonIgnore]
    public AppLicense? License => SignedLicense?.License;

    public static LicenseValidationResult Valid(SignedLicense signedLicense, string machineBinding)
    {
        return new LicenseValidationResult
        {
            IsValid = true,
            Status = "VALID",
            Message = "License is valid.",
            SignedLicense = signedLicense,
            CurrentMachineBinding = machineBinding,
            CheckedAt = DateTime.UtcNow
        };
    }

    public static LicenseValidationResult Invalid(string message, string machineBinding = "", string status = "INVALID")
    {
        return new LicenseValidationResult
        {
            IsValid = false,
            Status = status,
            Message = message,
            CurrentMachineBinding = machineBinding,
            CheckedAt = DateTime.UtcNow
        };
    }
}

public class LicenseStatusViewModel
{
    public LicenseValidationResult Validation { get; set; } = LicenseValidationResult.Invalid("Not checked.");
    public IReadOnlyCollection<ActiveUserInfo> ActiveUsers { get; set; } = Array.Empty<ActiveUserInfo>();
    public string LicensePath { get; set; } = "";
    public bool EnforcementEnabled { get; set; }
    public bool SetupKeyRequired { get; set; }
    public string? UploadMessage { get; set; }
    public IReadOnlyCollection<string> AvailableFeatures { get; set; } = Array.Empty<string>();
    public bool CanGenerateLicense { get; set; }
    public LicenseCommandFormModel LicenseGenerator { get; set; } = new();
    public string? GeneratedCommand { get; set; }
}

public class LicenseCommandFormModel
{
    [Required, StringLength(200)]
    [Display(Name = "Customer")]
    public string Customer { get; set; } = "Galactic Technologies CC";

    [Required, StringLength(100)]
    [Display(Name = "Application")]
    public string Application { get; set; } = "GalacticPlatform";

    [Required]
    [Display(Name = "Application type")]
    public string ApplicationType { get; set; } = LicenseApplicationTypes.Standard;

    [Required, DataType(DataType.Date)]
    [Display(Name = "Expiry date")]
    public DateTime ExpiresOn { get; set; } = new(2027, 12, 31);

    [Range(1, 1_000_000)]
    [Display(Name = "Maximum users")]
    public int MaxUsers { get; set; } = 100;

    [Required, StringLength(500)]
    [Display(Name = "Generator project")]
    public string ProjectPath { get; set; } = "GalacticLicenseGen";

    [Required, StringLength(500)]
    [Display(Name = "Private key")]
    public string PrivateKeyPath { get; set; } = @"D:\Licensing\Galactic\galactic_license_private.pem";

    [Required, StringLength(500)]
    [Display(Name = "Output license")]
    public string OutputPath { get; set; } = @"D:\Licensing\GalacticPlatform\license.json";

    [Required]
    [Display(Name = "Machine binding")]
    public string MachineBindingMode { get; set; } = "CURRENT";

    [StringLength(200)]
    public string? MachineBinding { get; set; }

    [Display(Name = "Licensed features")]
    public List<string> SelectedFeatures { get; set; } = new();
}
