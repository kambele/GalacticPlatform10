using System.Security.Cryptography;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using ThePlatformCore.Models.Licensing;

namespace ThePlatformCore.Services.Licensing;

public interface IRsaLicenseSigner
{
    SignedLicense Sign(AppLicense license, string privateKeyPem);
    bool Verify(SignedLicense signedLicense, string publicKeyPem);
    RsaKeyPair GenerateKeyPair();
    string Canonicalize(AppLicense license);
}

public sealed class RsaLicenseSigner : IRsaLicenseSigner
{
    private static readonly JsonSerializerOptions CanonicalJsonOptions = new()
    {
        PropertyNamingPolicy = null,
        WriteIndented = false,
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
    };

    public SignedLicense Sign(AppLicense license, string privateKeyPem)
    {
        ArgumentNullException.ThrowIfNull(license);

        if (string.IsNullOrWhiteSpace(privateKeyPem))
        {
            throw new ArgumentException("Private key is required to sign a license.", nameof(privateKeyPem));
        }

        using var rsa = RSA.Create();
        rsa.ImportFromPem(privateKeyPem.AsSpan());

        var payload = Encoding.UTF8.GetBytes(Canonicalize(license));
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
            var payload = Encoding.UTF8.GetBytes(Canonicalize(signedLicense.License));
            if (rsa.VerifyData(payload, signature, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1))
            {
                return true;
            }

            // Licenses issued before ApplicationType existed did not include that
            // property in their signed payload. They are Standard licenses by
            // definition and must continue to validate after this upgrade.
            if (!string.Equals(
                    LicenseApplicationTypes.Normalize(signedLicense.License.ApplicationType),
                    LicenseApplicationTypes.Standard,
                    StringComparison.Ordinal))
            {
                return false;
            }

            var legacyPayload = Encoding.UTF8.GetBytes(CanonicalizeLegacy(signedLicense.License));
            return rsa.VerifyData(legacyPayload, signature, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);
        }
        catch
        {
            return false;
        }
    }

    public RsaKeyPair GenerateKeyPair()
    {
        using var rsa = RSA.Create(3072);
        return new RsaKeyPair
        {
            PrivateKeyPem = rsa.ExportRSAPrivateKeyPem(),
            PublicKeyPem = rsa.ExportSubjectPublicKeyInfoPem()
        };
    }

    public string Canonicalize(AppLicense license)
    {
        return JsonSerializer.Serialize(license, CanonicalJsonOptions);
    }

    private static string CanonicalizeLegacy(AppLicense license)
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

public sealed class RsaKeyPair
{
    public string PrivateKeyPem { get; set; } = "";
    public string PublicKeyPem { get; set; } = "";
}
