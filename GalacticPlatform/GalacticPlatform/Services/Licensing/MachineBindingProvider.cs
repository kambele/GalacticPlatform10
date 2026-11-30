using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using Microsoft.Win32;

namespace ThePlatformCore.Services.Licensing;

public interface IMachineBindingProvider
{
    string GetMachineBinding(string applicationName);
    string GetMachineIdentitySource();
}

public sealed class MachineBindingProvider : IMachineBindingProvider
{
    private readonly IWebHostEnvironment _environment;

    public MachineBindingProvider(IWebHostEnvironment environment)
    {
        _environment = environment;
    }

    public string GetMachineBinding(string applicationName)
    {
        var source = $"{applicationName}|{GetMachineIdentitySource()}|{RuntimeInformation.OSArchitecture}";
        var hash = SHA256.HashData(Encoding.UTF8.GetBytes(source));
        return Convert.ToHexString(hash);
    }

    public string GetMachineIdentitySource()
    {
        var machineId = TryGetOperatingSystemMachineId();
        if (!string.IsNullOrWhiteSpace(machineId))
        {
            return machineId.Trim();
        }

        return $"{Environment.MachineName}|{RuntimeInformation.OSDescription}|{_environment.ContentRootPath}";
    }

    private static string TryGetOperatingSystemMachineId()
    {
        try
        {
            if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
            {
                using var key = Registry.LocalMachine.OpenSubKey(@"SOFTWARE\Microsoft\Cryptography");
                return key?.GetValue("MachineGuid")?.ToString() ?? "";
            }

            if (File.Exists("/etc/machine-id"))
            {
                return File.ReadAllText("/etc/machine-id");
            }

            if (File.Exists("/var/lib/dbus/machine-id"))
            {
                return File.ReadAllText("/var/lib/dbus/machine-id");
            }
        }
        catch
        {
            return "";
        }

        return "";
    }
}
