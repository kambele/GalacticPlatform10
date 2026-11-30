using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using System.Security.Cryptography;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.Win32;

var command = args.FirstOrDefault()?.Trim().ToLowerInvariant();

try
{
    switch (command)
    {
        case "keys":
            GenerateKeys(CommandOptions.Parse(args.Skip(1)));
            return 0;

        case "issue":
            IssueLicense(CommandOptions.Parse(args.Skip(1)));
            return 0;

        case "verify":
            VerifyLicense(CommandOptions.Parse(args.Skip(1)));
            return 0;

        case "machine":
        case "machine-binding":
            PrintMachineBinding();
            return 0;

        case "help":
        case "-h":
        case "--help":
        case null:
        case "":
            PrintHelp();
            return 0;

        default:
            Console.Error.WriteLine($"Unknown command '{command}'.");
            PrintHelp();
            return 1;
    }
}
catch (Exception ex)
{
    Console.Error.WriteLine("License generator failed.");
    Console.Error.WriteLine(ex.Message);
    return 1;
}

static void GenerateKeys(CommandOptions options)
{
    var outputDirectory = options.Get("out", "keys");
    Directory.CreateDirectory(outputDirectory);

    using var rsa = RSA.Create(3072);

    var privateKeyPath = Path.Combine(outputDirectory, options.Get("private", "galactic_license_private.pem"));
    var publicKeyPath = Path.Combine(outputDirectory, options.Get("public", "galactic_license_public.pem"));

    File.WriteAllText(privateKeyPath, rsa.ExportRSAPrivateKeyPem(), Encoding.UTF8);
    File.WriteAllText(publicKeyPath, rsa.ExportSubjectPublicKeyInfoPem(), Encoding.UTF8);

    Console.WriteLine("RSA key pair generated.");
    Console.WriteLine($"Private key: {privateKeyPath}");
    Console.WriteLine($"Public key : {publicKeyPath}");
    Console.WriteLine("Keep the private key offline. Deploy only the public key to GalacticPlatform.");
}

static void IssueLicense(CommandOptions options)
{
    var privateKeyPath = options.Require("private");
    var outputPath = options.Get("out", "license.json");
    var issuedOn = options.Has("issued")
        ? ParseDateTimeUtc(options.Require("issued"), endOfDayWhenDateOnly: false)
        : DateTime.UtcNow;
    var expiresOn = ParseDateTimeUtc(options.Require("expires"), endOfDayWhenDateOnly: true);

    if (expiresOn <= issuedOn)
    {
        throw new InvalidOperationException("The expiry date must be after the issue date.");
    }

    var license = new AppLicense
    {
        Customer = options.Require("customer"),
        Application = options.Get("application", "GalacticPlatform"),
        ApplicationType = ParseApplicationType(options.Get("application-type", ApplicationTypes.Standard)),
        IssuedOn = issuedOn,
        ExpiresOn = expiresOn,
        MaxUsers = int.Parse(options.Get("max-users", "1")),
        Features = SplitFeatures(options.Get("features", "")),
        MachineBinding = options.Has("bind-current-machine")
            ? MachineBindingProvider.GetCurrentMachineBinding()
            : options.GetNullable("machine-binding")
    };

    var signer = new RsaLicenseSigner();
    var privateKeyPem = File.ReadAllText(privateKeyPath, Encoding.UTF8);
    var signedLicense = signer.Sign(license, privateKeyPem);
    var publicKeyPem = ExportPublicKeyFromPrivateKey(privateKeyPem);

    if (string.IsNullOrWhiteSpace(signedLicense.Signature))
    {
        throw new InvalidOperationException("The generated license signature is empty. The license was not written.");
    }

    if (!signer.Verify(signedLicense, publicKeyPem))
    {
        throw new InvalidOperationException("The generated license signature could not be verified. The license was not written.");
    }

    var directory = Path.GetDirectoryName(Path.GetFullPath(outputPath));
    if (!string.IsNullOrWhiteSpace(directory))
    {
        Directory.CreateDirectory(directory);
    }

    File.WriteAllText(outputPath, LicenseJson.Serialize(signedLicense, indented: true), Encoding.UTF8);

    Console.WriteLine("Signed license generated.");
    Console.WriteLine($"License file    : {outputPath}");
    Console.WriteLine($"Customer        : {license.Customer}");
    Console.WriteLine($"Application     : {license.Application}");
    Console.WriteLine($"Application type: {license.ApplicationType}");
    Console.WriteLine($"Issued on       : {license.IssuedOn:O}");
    Console.WriteLine($"Expires on      : {license.ExpiresOn:O}");
    Console.WriteLine($"Max active users: {license.MaxUsers}");
    Console.WriteLine($"Features        : {(license.Features.Count == 0 ? "None" : string.Join(", ", license.Features))}");
    Console.WriteLine($"Machine binding : {(string.IsNullOrWhiteSpace(license.MachineBinding) ? "Not bound" : license.MachineBinding)}");
    Console.WriteLine($"Signature       : {signedLicense.Signature.Length} characters, verified");
}

static void VerifyLicense(CommandOptions options)
{
    var publicKeyPath = options.Require("public");
    var licensePath = options.Require("license");
    var expectedApplication = options.GetNullable("application");
    var expectedMachineBinding = options.GetNullable("machine-binding");

    if (options.Has("current-machine"))
    {
        expectedMachineBinding = MachineBindingProvider.GetCurrentMachineBinding();
    }

    var signedLicense = JsonSerializer.Deserialize<SignedLicense>(
        File.ReadAllText(licensePath, Encoding.UTF8),
        LicenseJson.SerializerOptions) ?? throw new InvalidOperationException("The license file could not be read.");

    var signer = new RsaLicenseSigner();
    var signatureValid = signer.Verify(signedLicense, File.ReadAllText(publicKeyPath, Encoding.UTF8));
    var now = DateTime.UtcNow;
    var applicationValid = string.IsNullOrWhiteSpace(expectedApplication) ||
                           string.Equals(signedLicense.License.Application, expectedApplication, StringComparison.OrdinalIgnoreCase);
    var dateValid = signedLicense.License.IssuedOn <= now && signedLicense.License.ExpiresOn >= now;
    var machineValid = string.IsNullOrWhiteSpace(signedLicense.License.MachineBinding) ||
                       string.IsNullOrWhiteSpace(expectedMachineBinding) ||
                       string.Equals(signedLicense.License.MachineBinding, expectedMachineBinding, StringComparison.OrdinalIgnoreCase);

    Console.WriteLine(signatureValid && applicationValid && dateValid && machineValid
        ? "License verification passed."
        : "License verification failed.");

    Console.WriteLine($"Signature exists: {(string.IsNullOrWhiteSpace(signedLicense.Signature) ? "No" : "Yes")}");
    Console.WriteLine($"Signature       : {(signatureValid ? "Valid" : "Invalid")}");
    Console.WriteLine($"Application     : {signedLicense.License.Application}");
    Console.WriteLine($"Application type: {ParseApplicationType(signedLicense.License.ApplicationType)}");
    Console.WriteLine($"Application test: {(applicationValid ? "Valid" : "Invalid")}");
    Console.WriteLine($"Date test       : {(dateValid ? "Valid" : "Invalid")}");
    Console.WriteLine($"Machine test    : {(machineValid ? "Valid" : "Invalid or not supplied")}");
    Console.WriteLine($"Customer        : {signedLicense.License.Customer}");
    Console.WriteLine($"Expires on      : {signedLicense.License.ExpiresOn:O}");
    Console.WriteLine($"Max active users: {signedLicense.License.MaxUsers}");
}

static void PrintMachineBinding()
{
    Console.WriteLine(MachineBindingProvider.GetCurrentMachineBinding());
}

static string ExportPublicKeyFromPrivateKey(string privateKeyPem)
{
    using var rsa = RSA.Create();
    rsa.ImportFromPem(privateKeyPem.AsSpan());
    return rsa.ExportSubjectPublicKeyInfoPem();
}

static DateTime ParseDateTimeUtc(string value, bool endOfDayWhenDateOnly)
{
    if (DateOnly.TryParse(value, out var dateOnly) && !value.Contains('T') && !value.Contains(' '))
    {
        var date = dateOnly.ToDateTime(TimeOnly.MinValue);
        if (endOfDayWhenDateOnly)
        {
            date = date.AddDays(1).AddTicks(-1);
        }

        return DateTime.SpecifyKind(date, DateTimeKind.Utc);
    }

    if (!DateTimeOffset.TryParse(value, out var parsed))
    {
        throw new InvalidOperationException($"'{value}' is not a valid date/time.");
    }

    return parsed.UtcDateTime;
}

static List<string> SplitFeatures(string features)
{
    return features
        .Split([',', ';', '|'], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
        .Distinct(StringComparer.OrdinalIgnoreCase)
        .OrderBy(feature => feature, StringComparer.OrdinalIgnoreCase)
        .ToList();
}

static string ParseApplicationType(string? value)
{
    if (string.Equals(value, ApplicationTypes.Standard, StringComparison.OrdinalIgnoreCase))
    {
        return ApplicationTypes.Standard;
    }

    if (string.Equals(value, ApplicationTypes.Regulatory, StringComparison.OrdinalIgnoreCase))
    {
        return ApplicationTypes.Regulatory;
    }

    throw new InvalidOperationException($"Application type '{value}' is not supported. Use Standard or Regulatory.");
}

static void PrintHelp()
{
    Console.WriteLine("""
GalacticLicenseGen - Offline RSA license generator for GalacticPlatform

Commands:
  keys
    Generate RSA private/public key pair.

  issue
    Create and sign a GalacticPlatform license file.

  verify
    Verify a signed license using the public key.

  machine
    Print the current machine binding hash.

Examples:
  GalacticLicenseGen keys --out D:\Licensing\Galactic

  GalacticLicenseGen issue --private D:\Licensing\Galactic\galactic_license_private.pem --out D:\Licensing\MTC\license.json --customer "MTC Maris" --application GalacticPlatform --expires 2027-06-30 --max-users 50 --features "AML,Wallet,USSD"

  GalacticLicenseGen issue --private D:\Licensing\Galactic\galactic_license_private.pem --out license.json --customer "MTC Maris" --expires 2027-06-30 --max-users 50 --bind-current-machine

  GalacticLicenseGen verify --public D:\Licensing\Galactic\galactic_license_public.pem --license license.json --application GalacticPlatform --current-machine

Options:
  --customer              Customer or licensee name.
  --application           Application name. Defaults to GalacticPlatform.
  --application-type      Standard (default) or Regulatory.
  --issued                Issue date/time. Defaults to current UTC time.
  --expires               Expiry date/time. Date-only values expire at 23:59:59 UTC.
  --max-users             Maximum active users allowed by the platform middleware.
  --features              Comma-separated feature list, for example AML,Wallet,USSD.
  --machine-binding       Machine binding hash supplied by a target deployment.
  --bind-current-machine  Bind the license to the current machine.
""");
}

public class AppLicense
{
    public string Customer { get; set; } = "";
    public string Application { get; set; } = "";
    public string ApplicationType { get; set; } = ApplicationTypes.Standard;
    public DateTime IssuedOn { get; set; }
    public DateTime ExpiresOn { get; set; }
    public int MaxUsers { get; set; }
    public List<string> Features { get; set; } = new();
    public string? MachineBinding { get; set; }
}

public static class ApplicationTypes
{
    public const string Standard = "Standard";
    public const string Regulatory = "Regulatory";
}

public class SignedLicense
{
    public AppLicense License { get; set; } = new();
    public string Signature { get; set; } = "";
}

public sealed class RsaLicenseSigner
{
    public SignedLicense Sign(AppLicense license, string privateKeyPem)
    {
        ArgumentNullException.ThrowIfNull(license);

        if (string.IsNullOrWhiteSpace(privateKeyPem))
        {
            throw new ArgumentException("Private key is required to sign a license.", nameof(privateKeyPem));
        }

        using var rsa = RSA.Create();
        rsa.ImportFromPem(privateKeyPem.AsSpan());

        var payload = Encoding.UTF8.GetBytes(LicenseJson.Canonicalize(license));
        var signature = rsa.SignData(payload, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);

        return new SignedLicense
        {
            License = license,
            Signature = Convert.ToBase64String(signature)
        };
    }

    public bool Verify(SignedLicense signedLicense, string publicKeyPem)
    {
        if (signedLicense == null || signedLicense.License == null || string.IsNullOrWhiteSpace(signedLicense.Signature))
        {
            return false;
        }

        if (string.IsNullOrWhiteSpace(publicKeyPem))
        {
            return false;
        }

        try
        {
            using var rsa = RSA.Create();
            rsa.ImportFromPem(publicKeyPem.AsSpan());

            var signature = Convert.FromBase64String(signedLicense.Signature);
            var payload = Encoding.UTF8.GetBytes(LicenseJson.Canonicalize(signedLicense.License));
            if (rsa.VerifyData(payload, signature, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1))
            {
                return true;
            }

            if (!string.Equals(
                    signedLicense.License.ApplicationType,
                    ApplicationTypes.Standard,
                    StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }

            var legacyPayload = Encoding.UTF8.GetBytes(LicenseJson.CanonicalizeLegacy(signedLicense.License));
            return rsa.VerifyData(legacyPayload, signature, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);
        }
        catch
        {
            return false;
        }
    }
}

public static class LicenseJson
{
    public static readonly JsonSerializerOptions SerializerOptions = new()
    {
        PropertyNamingPolicy = null,
        WriteIndented = true,
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
        DefaultIgnoreCondition = JsonIgnoreCondition.Never
    };

    private static readonly JsonSerializerOptions CanonicalJsonOptions = new()
    {
        PropertyNamingPolicy = null,
        WriteIndented = false,
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
        DefaultIgnoreCondition = JsonIgnoreCondition.Never
    };

    public static string Serialize(SignedLicense signedLicense, bool indented)
    {
        var options = new JsonSerializerOptions(SerializerOptions)
        {
            WriteIndented = indented
        };

        return JsonSerializer.Serialize(signedLicense, options);
    }

    public static string Canonicalize(AppLicense license)
    {
        return JsonSerializer.Serialize(license, CanonicalJsonOptions);
    }

    public static string CanonicalizeLegacy(AppLicense license)
    {
        var legacyLicense = new
        {
            license.Customer,
            license.Application,
            license.IssuedOn,
            license.ExpiresOn,
            license.MaxUsers,
            license.Features,
            license.MachineBinding
        };

        return JsonSerializer.Serialize(legacyLicense, CanonicalJsonOptions);
    }
}

public static class MachineBindingProvider
{
    public static string GetCurrentMachineBinding()
    {
        var raw = GetStableMachineValue();
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(raw));
        return Convert.ToHexString(bytes);
    }

    private static string GetStableMachineValue()
    {
        var parts = new List<string>();

        if (OperatingSystem.IsWindows())
        {
            var machineGuid = TryGetWindowsMachineGuid();
            if (!string.IsNullOrWhiteSpace(machineGuid))
            {
                parts.Add(machineGuid);
            }
        }
        else
        {
            var machineId = TryReadFirstExistingFile("/etc/machine-id", "/var/lib/dbus/machine-id");
            if (!string.IsNullOrWhiteSpace(machineId))
            {
                parts.Add(machineId);
            }
        }

        parts.Add(Environment.MachineName);
        parts.Add(RuntimeInformation.OSDescription);
        parts.Add(Environment.UserDomainName);

        return string.Join("|", parts.Where(part => !string.IsNullOrWhiteSpace(part)));
    }

    [SupportedOSPlatform("windows")]
    private static string? TryGetWindowsMachineGuid()
    {
        try
        {
            using var key = Registry.LocalMachine.OpenSubKey(@"SOFTWARE\Microsoft\Cryptography");
            return key?.GetValue("MachineGuid")?.ToString();
        }
        catch
        {
            return null;
        }
    }

    private static string? TryReadFirstExistingFile(params string[] paths)
    {
        foreach (var path in paths)
        {
            try
            {
                if (File.Exists(path))
                {
                    return File.ReadAllText(path, Encoding.UTF8).Trim();
                }
            }
            catch
            {
                // Keep trying other stable identifiers.
            }
        }

        return null;
    }
}

public sealed class CommandOptions
{
    private readonly Dictionary<string, string?> _values;

    private CommandOptions(Dictionary<string, string?> values)
    {
        _values = values;
    }

    public static CommandOptions Parse(IEnumerable<string> args)
    {
        var values = new Dictionary<string, string?>(StringComparer.OrdinalIgnoreCase);
        var items = args.ToArray();

        for (var i = 0; i < items.Length; i++)
        {
            var item = items[i];
            if (!item.StartsWith("--", StringComparison.Ordinal))
            {
                continue;
            }

            var key = item[2..];
            string? value = null;

            if (i + 1 < items.Length && !items[i + 1].StartsWith("--", StringComparison.Ordinal))
            {
                value = items[++i];
            }

            values[key] = value ?? "true";
        }

        return new CommandOptions(values);
    }

    public bool Has(string key)
    {
        return _values.ContainsKey(key);
    }

    public string Require(string key)
    {
        var value = GetNullable(key);
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new InvalidOperationException($"Required option '--{key}' was not supplied.");
        }

        return value;
    }

    public string Get(string key, string defaultValue)
    {
        return GetNullable(key) ?? defaultValue;
    }

    public string? GetNullable(string key)
    {
        return _values.TryGetValue(key, out var value) ? value : null;
    }
}
