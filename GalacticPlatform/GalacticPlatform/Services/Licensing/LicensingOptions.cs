namespace ThePlatformCore.Services.Licensing;

public class LicensingOptions
{
    public bool Enforce { get; set; } = true;
    public string Application { get; set; } = "GalacticPlatform";
    public string LicensePath { get; set; } = "Licensing/license.json";
    public string InstallationKey { get; set; } = "";
    public int ActiveUserWindowMinutes { get; set; } = 20;
    public List<string> ExcludedPathPrefixes { get; set; } = new()
    {
        "/License",
        "/Identity",
        "/Account/Login",
        "/assets",
        "/css",
        "/js",
        "/lib",
        "/images",
        "/favicon"
    };
}
