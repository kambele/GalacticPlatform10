using System.Text.Json;
using Microsoft.Extensions.Options;
using ThePlatformCore.Models.Licensing;

namespace ThePlatformCore.Services.Licensing;

public interface ILicenseStore
{
    string LicensePath { get; }
    Task<string?> ReadRawLicenseAsync(CancellationToken cancellationToken = default);
    Task<SignedLicense?> ReadLicenseAsync(CancellationToken cancellationToken = default);
    Task SaveLicenseAsync(string licenseJson, CancellationToken cancellationToken = default);
}

public sealed class FileLicenseStore : ILicenseStore
{
    private readonly IWebHostEnvironment _environment;
    private readonly IOptions<LicensingOptions> _options;
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public FileLicenseStore(IWebHostEnvironment environment, IOptions<LicensingOptions> options)
    {
        _environment = environment;
        _options = options;
    }

    public string LicensePath => ResolvePath(_options.Value.LicensePath);

    public async Task<string?> ReadRawLicenseAsync(CancellationToken cancellationToken = default)
    {
        if (!File.Exists(LicensePath))
        {
            return null;
        }

        return await File.ReadAllTextAsync(LicensePath, cancellationToken);
    }

    public async Task<SignedLicense?> ReadLicenseAsync(CancellationToken cancellationToken = default)
    {
        var raw = await ReadRawLicenseAsync(cancellationToken);
        if (string.IsNullOrWhiteSpace(raw))
        {
            return null;
        }

        return ParseLicense(raw);
    }

    internal static SignedLicense? ParseLicense(string licenseJson)
    {
        return JsonSerializer.Deserialize<SignedLicense>(licenseJson, JsonOptions);
    }

    public async Task SaveLicenseAsync(string licenseJson, CancellationToken cancellationToken = default)
    {
        var parsed = ParseLicense(licenseJson);
        if (parsed?.License == null || string.IsNullOrWhiteSpace(parsed.Signature))
        {
            throw new InvalidOperationException("The uploaded license must contain a license payload and signature.");
        }

        var path = LicensePath;
        var directory = Path.GetDirectoryName(path)!;
        Directory.CreateDirectory(directory);
        var temporaryPath = Path.Combine(directory, Path.GetRandomFileName());
        try
        {
            await File.WriteAllTextAsync(temporaryPath, licenseJson, cancellationToken);
            cancellationToken.ThrowIfCancellationRequested();
            File.Move(temporaryPath, path, overwrite: true);
        }
        finally
        {
            File.Delete(temporaryPath);
        }
    }

    private string ResolvePath(string path)
    {
        if (Path.IsPathRooted(path))
        {
            return path;
        }

        return Path.Combine(_environment.ContentRootPath, path);
    }
}
