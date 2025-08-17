using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;

namespace UpdateInstaller.Core;

public record class UpdateInfo
{
    public required Version Version { get; init; }
    public required string DownloadUrl { get; init; }
    public bool IsDowngrade { get; set; }
}

public class UpdateManager(string currentApplicationPath, string targetApplicationPath)
{
    public bool IsUpdateAvailable { get; private set; } = false;
    
    public void CheckForUpdates()
    {
        var localVersion = GetApplicationVersion(currentApplicationPath);
        var remoteVersion = GetApplicationVersion(targetApplicationPath);
        if (remoteVersion > localVersion)
        {
            IsUpdateAvailable = true; 
        }
    }

    public UpdateInfo GetUpdateInfo()
    {
        if (!IsUpdateAvailable)
        {
            throw new InvalidOperationException("No update is available.");
        }
        var localVersion = GetApplicationVersion(currentApplicationPath);
        var remoteVersion = GetApplicationVersion(targetApplicationPath);
        return new UpdateInfo
        {
            Version = remoteVersion,
            DownloadUrl = targetApplicationPath,
            IsDowngrade = remoteVersion < localVersion
        };
    }
    
    public static Version GetApplicationVersion(string applicationPath)
    {
        if (!File.Exists(applicationPath))
        {
            throw new FileNotFoundException("Current application not found.", applicationPath);
        }
        var versionInfo = FileVersionInfo.GetVersionInfo(applicationPath);
        return string.IsNullOrEmpty(versionInfo.FileVersion) 
            ? throw new Exception($"Unable to retrieve file version for {applicationPath}.") 
            : new Version(versionInfo.FileVersion);
    }
}