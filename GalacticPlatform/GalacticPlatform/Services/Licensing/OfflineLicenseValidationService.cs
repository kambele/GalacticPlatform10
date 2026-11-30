using System.Text.Json;
using Microsoft.Extensions.Options;
using ThePlatformCore.Models.Licensing;

namespace ThePlatformCore.Services.Licensing;

public interface ILicenseValidationService
{
    Task<LicenseValidationResult> ValidateAsync(CancellationToken cancellationToken = default);
    LicenseValidationResult ValidateCandidate(string licenseJson);
}

public sealed class OfflineLicenseValidationService : ILicenseValidationService
{
    private const string HardcodedPublicKeyPem = """
-----BEGIN PUBLIC KEY-----
MIIBojANBgkqhkiG9w0BAQEFAAOCAY8AMIIBigKCAYEAqNEo5WlqoRZDYWz+Il3Q
89XTMt6vHzAXgt+s5ISA8+EnJTvg+odOBuOj2txmexQ/Y+VeHfqQRDHQdHA7ersc
ACTf0CVXeKdsCxajLrUiNcKpK8hAq033fIDPrhc9/iGegMDj25KFjajY4hJtvssV
/+cNM/oTOUG7jceKfVZaMk8+00F5jlFPiY29yHU7neXzSLVnAWP/HxIeyK/xwGZ2
oj5i2ha+C9QGHNaxQ2TYMg/bM2Btwz0B2W7AulKpdhckMJ5me07kWBbkeFipnsyz
ANpm7DtiXSId1pLE3qgd+Ar32qktqUqG2cc7rS32xHrMvkt+XBPkR8YMrm7C0gxt
Km3QkhP+7LFz0Bz/JPAkQgfMATkCutB6lMOxKB+mvIotsxJCUezwJ53YyuS5S4wE
9n9Y6qKyqutL4CFdjUMNw3Q0xKXxJ6kA97mn23U2TVYxCrT0y3vGHJEMzRs1OYxb
WBjCuzQ9nF4scnU+P/fYfDXub/Xj6EfTPJjWvsB/wjGRAgMBAAE=
-----END PUBLIC KEY-----
""";

    private readonly ILicenseStore _licenseStore;
    private readonly IRsaLicenseSigner _signer;
    private readonly IMachineBindingProvider _machineBindingProvider;
    private readonly IOptions<LicensingOptions> _options;
    private readonly ILogger<OfflineLicenseValidationService> _logger;

    public OfflineLicenseValidationService(
        ILicenseStore licenseStore,
        IRsaLicenseSigner signer,
        IMachineBindingProvider machineBindingProvider,
        IOptions<LicensingOptions> options,
        ILogger<OfflineLicenseValidationService> logger)
    {
        _licenseStore = licenseStore;
        _signer = signer;
        _machineBindingProvider = machineBindingProvider;
        _options = options;
        _logger = logger;
    }

    public async Task<LicenseValidationResult> ValidateAsync(CancellationToken cancellationToken = default)
    {
        var machineBinding = _machineBindingProvider.GetMachineBinding(_options.Value.Application);
        SignedLicense? signedLicense;
        try
        {
            signedLicense = await _licenseStore.ReadLicenseAsync(cancellationToken);
        }
        catch (JsonException)
        {
            return LicenseValidationResult.Invalid("The installed license is not valid JSON.", machineBinding, "INVALID_PAYLOAD");
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            _logger.LogWarning(ex, "The license file could not be read.");
            return LicenseValidationResult.Invalid("The installed license could not be read.", machineBinding, "LICENSE_UNREADABLE");
        }

        if (signedLicense == null)
        {
            _logger.LogWarning("License verification failed. Status=NOT_INSTALLED; LicensePath={LicensePath}", _licenseStore.LicensePath);
            return LicenseValidationResult.Invalid("License file is not installed.", machineBinding, "NOT_INSTALLED");
        }

        return Validate(signedLicense, machineBinding);
    }

    public LicenseValidationResult ValidateCandidate(string licenseJson)
    {
        var machineBinding = _machineBindingProvider.GetMachineBinding(_options.Value.Application);
        try
        {
            var signedLicense = FileLicenseStore.ParseLicense(licenseJson);
            return signedLicense == null
                ? LicenseValidationResult.Invalid("License payload is missing.", machineBinding, "INVALID_PAYLOAD")
                : Validate(signedLicense, machineBinding);
        }
        catch (JsonException)
        {
            return LicenseValidationResult.Invalid("The uploaded license is not valid JSON.", machineBinding, "INVALID_PAYLOAD");
        }
    }

    private LicenseValidationResult Validate(SignedLicense signedLicense, string machineBinding)
    {
        var options = _options.Value;
        var license = signedLicense.License;
        if (license == null)
        {
            _logger.LogWarning("License verification failed. Status=INVALID_PAYLOAD; Reason=License payload is missing.");
            return LicenseValidationResult.Invalid("License payload is missing.", machineBinding, "INVALID_PAYLOAD");
        }

        _logger.LogDebug(
            "License file loaded. Customer={Customer}; LicenseApplication={LicenseApplication}; ApplicationType={ApplicationType}; IssuedOn={IssuedOn:o}; ExpiresOn={ExpiresOn:o}; MaxUsers={MaxUsers}; Features={Features}; MachineBinding={LicenseMachineBinding}; SignatureLength={SignatureLength}",
            license.Customer,
            license.Application,
            LicenseApplicationTypes.Normalize(license.ApplicationType),
            license.IssuedOn,
            license.ExpiresOn,
            license.MaxUsers,
            string.Join(",", license.Features ?? new List<string>()),
            string.IsNullOrWhiteSpace(license.MachineBinding) ? "NotBound" : Mask(license.MachineBinding),
            signedLicense.Signature?.Length ?? 0);

        var publicKey = GetHardcodedPublicKey();
        if (string.IsNullOrWhiteSpace(publicKey))
        {
            _logger.LogWarning("License verification failed. Status=PUBLIC_KEY_MISSING; Source=HardcodedPublicKey; Reason=The hardcoded public key placeholder has not been replaced.");
            return LicenseValidationResult.Invalid("License public key is not configured in code.", machineBinding, "PUBLIC_KEY_MISSING");
        }

        if (string.IsNullOrWhiteSpace(signedLicense.Signature))
        {
            _logger.LogWarning("License verification failed. Status=SIGNATURE_MISSING; Customer={Customer}; LicenseApplication={LicenseApplication}", license.Customer, license.Application);
            return LicenseValidationResult.Invalid("License signature is missing.", machineBinding, "SIGNATURE_MISSING");
        }

        if (!_signer.Verify(signedLicense, publicKey))
        {
            _logger.LogWarning("License verification failed. Status=BAD_SIGNATURE; Customer={Customer}; LicenseApplication={LicenseApplication}", license.Customer, license.Application);
            return LicenseValidationResult.Invalid("License signature is invalid.", machineBinding, "BAD_SIGNATURE");
        }

        if (!string.Equals(license.Application, options.Application, StringComparison.OrdinalIgnoreCase))
        {
            _logger.LogWarning(
                "License verification failed. Status=APPLICATION_MISMATCH; LicenseApplication={LicenseApplication}; ExpectedApplication={ExpectedApplication}",
                license.Application,
                options.Application);
            return LicenseValidationResult.Invalid($"License is for '{license.Application}', but this application is '{options.Application}'.", machineBinding, "APPLICATION_MISMATCH");
        }

        if (!LicenseApplicationTypes.IsSupported(license.ApplicationType))
        {
            _logger.LogWarning(
                "License verification failed. Status=APPLICATION_TYPE_INVALID; ApplicationType={ApplicationType}",
                license.ApplicationType);
            return LicenseValidationResult.Invalid($"The application type '{license.ApplicationType}' is not supported.", machineBinding, "APPLICATION_TYPE_INVALID");
        }

        if (license.IssuedOn.ToUniversalTime() > DateTime.UtcNow.AddMinutes(5))
        {
            _logger.LogWarning("License verification failed. Status=NOT_YET_VALID; IssuedOn={IssuedOn:o}; UtcNow={UtcNow:o}", license.IssuedOn.ToUniversalTime(), DateTime.UtcNow);
            return LicenseValidationResult.Invalid("License issue date is in the future.", machineBinding, "NOT_YET_VALID");
        }

        if (license.ExpiresOn.ToUniversalTime() < DateTime.UtcNow)
        {
            _logger.LogWarning("License verification failed. Status=EXPIRED; ExpiresOn={ExpiresOn:o}; UtcNow={UtcNow:o}", license.ExpiresOn.ToUniversalTime(), DateTime.UtcNow);
            return LicenseValidationResult.Invalid("License has expired.", machineBinding, "EXPIRED");
        }

        if (!string.IsNullOrWhiteSpace(license.MachineBinding) &&
            !string.Equals(license.MachineBinding.Trim(), machineBinding, StringComparison.OrdinalIgnoreCase))
        {
            _logger.LogWarning(
                "License verification failed. Status=MACHINE_MISMATCH; LicenseMachineBinding={LicenseMachineBinding}; CurrentMachineBinding={CurrentMachineBinding}",
                Mask(license.MachineBinding),
                Mask(machineBinding));
            return LicenseValidationResult.Invalid("License is not bound to this machine.", machineBinding, "MACHINE_MISMATCH");
        }

        _logger.LogDebug(
            "License verification succeeded. Customer={Customer}; Application={Application}; ApplicationType={ApplicationType}; ExpiresOn={ExpiresOn:o}; MaxUsers={MaxUsers}; FeatureCount={FeatureCount}",
            license.Customer,
            license.Application,
            LicenseApplicationTypes.Normalize(license.ApplicationType),
            license.ExpiresOn.ToUniversalTime(),
            license.MaxUsers,
            license.Features?.Count ?? 0);

        return LicenseValidationResult.Valid(signedLicense, machineBinding);
    }

    private static string GetHardcodedPublicKey()
    {
        var publicKey = HardcodedPublicKeyPem.Trim();

        if (string.IsNullOrWhiteSpace(publicKey) ||
            publicKey.Contains("PASTE_PRODUCTION_PUBLIC_KEY_HERE", StringComparison.OrdinalIgnoreCase))
        {
            return "";
        }

        return publicKey;
    }

    private static string Mask(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return "";
        }

        var trimmed = value.Trim();
        return trimmed.Length <= 12
            ? trimmed
            : $"{trimmed[..6]}...{trimmed[^6..]}";
    }
}
