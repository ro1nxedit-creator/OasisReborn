#nullable disable warnings
using System.IO.Compression;
using System.Net.Http;
using System.Text;
using System.Text.Json;

namespace OasisReborn.Core.Update;

/// <summary>
///     The result of a check against the latest published build.
/// </summary>
public sealed class UpdateCheckResult
{
    public bool HasUpdate { get; init; }

    public string LocalVersion { get; init; }

    public string RemoteVersion { get; init; }

    public string Error { get; init; }
}

/// <summary>
///     Checks the GitHub "latest" release for a newer build and downloads it: the small
///     OasisReborn-update.zip when the installed build is the previous one, the full
///     OasisReborn-win-x64.zip otherwise. The download is applied by a helper script after
///     the app exits (the files are locked while it runs).
/// </summary>
public sealed class UpdateService
{
    public const string DefaultRepository = "ro1nxedit-creator/OasisReborn";
    public const string ReleaseTag = "latest";

    private static readonly HttpClient Http = new() { Timeout = TimeSpan.FromMinutes(10) };

    private const string ApplyScript = @"
param(
    [int]$ProcessId,
    [string]$InstallPath,
    [string]$Zip,
    [string]$Manifest,
    [string]$Executable
)

$ErrorActionPreference = 'SilentlyContinue'

try { Wait-Process -Id $ProcessId -Timeout 120 } catch { }
Start-Sleep -Milliseconds 500

Expand-Archive -LiteralPath $Zip -DestinationPath $InstallPath -Force
Remove-Item -LiteralPath (Join-Path $InstallPath 'update.json') -Force
if (Test-Path -LiteralPath $Manifest) {
    Copy-Item -LiteralPath $Manifest -Destination (Join-Path $InstallPath 'manifest.json') -Force
}
Remove-Item -LiteralPath $Zip -Force
Remove-Item -LiteralPath $Manifest -Force

Start-Process -FilePath $Executable -WorkingDirectory $InstallPath
";

    public UpdateService(string appDirectory = null, string repository = DefaultRepository)
    {
        AppDirectory = appDirectory ?? AppContext.BaseDirectory;
        Repository = repository ?? DefaultRepository;
    }

    public string AppDirectory { get; }

    public string Repository { get; }

    /// <summary>The version recorded in the manifest.json next to the executable.</summary>
    public string LocalVersion => ReadManifestVersion(Path.Combine(AppDirectory, "manifest.json"));

    /// <summary>Where the downloaded package is kept until the app restarts.</summary>
    public string PendingZipPath => Path.Combine(AppDirectory, "update-pending.zip");

    /// <summary>The manifest of the downloaded build, copied into place when the update is applied.</summary>
    public string PendingManifestPath => Path.Combine(AppDirectory, "update-pending-manifest.json");

    /// <summary>The version of the latest published build, or <c>null</c> when it cannot be read.</summary>
    public async Task<UpdateCheckResult> CheckAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            var manifest = await GetRemoteManifestAsync(cancellationToken);
            var local = LocalVersion;

            return new UpdateCheckResult
            {
                LocalVersion = local,
                RemoteVersion = manifest.Version,
                HasUpdate = !string.Equals(local, manifest.Version, StringComparison.OrdinalIgnoreCase),
            };
        }
        catch (Exception ex)
        {
            return new UpdateCheckResult { LocalVersion = LocalVersion, Error = ex.Message };
        }
    }

    /// <summary>
    ///     Downloads the latest build into <see cref="PendingZipPath" /> (only the changed files
    ///     when possible) and its manifest into <see cref="PendingManifestPath" />.
    /// </summary>
    public async Task<bool> DownloadAsync(CancellationToken cancellationToken = default)
    {
        var manifest = await GetRemoteManifestAsync(cancellationToken);
        var local = LocalVersion;

        var incrementalZip = Path.Combine(Path.GetTempPath(), "oasisreborn-update-" + Guid.NewGuid().ToString("N") + ".zip");

        try
        {
            if (await TryDownloadAsync(BuildUrl("OasisReborn-update.zip"), incrementalZip, cancellationToken)
                && IsIncrementalFor(incrementalZip, local))
            {
                File.Move(incrementalZip, PendingZipPath, true);
                File.WriteAllText(PendingManifestPath, manifest.Json, Encoding.UTF8);
                return true;
            }
        }
        finally
        {
            if (File.Exists(incrementalZip))
                File.Delete(incrementalZip);
        }

        // no incremental package for this build: the full one
        if (await TryDownloadAsync(BuildUrl("OasisReborn-win-x64.zip"), PendingZipPath, cancellationToken))
        {
            File.WriteAllText(PendingManifestPath, manifest.Json, Encoding.UTF8);
            return true;
        }

        return false;
    }

    /// <summary>
    ///     Starts the helper script that waits for this process to exit, applies the downloaded
    ///     package and starts the app again. The caller should exit right after this.
    /// </summary>
    public void ApplyPendingAndRestart()
    {
        var scriptPath = Path.Combine(Path.GetTempPath(), "oasisreborn-apply-update.ps1");
        File.WriteAllText(scriptPath, ApplyScript, Encoding.UTF8);

        var executable = Path.Combine(AppDirectory, "OasisReborn.App.exe");
        var arguments =
            $"-NoProfile -ExecutionPolicy Bypass -WindowStyle Hidden -File \"{scriptPath}\" "
            + $"-ProcessId {Environment.ProcessId} -InstallPath \"{AppDirectory}\" "
            + $"-Zip \"{PendingZipPath}\" -Manifest \"{PendingManifestPath}\" -Executable \"{executable}\"";

        System.Diagnostics.Process.Start(
            new System.Diagnostics.ProcessStartInfo("powershell.exe", arguments)
            {
                UseShellExecute = false,
                CreateNoWindow = true,
            }
        );
    }

    /// <summary>
    ///     True when the update package was built for the installed version (its update.json
    ///     says <c>from</c> = the local version).
    /// </summary>
    public static bool IsIncrementalFor(string zipPath, string localVersion)
    {
        if (string.IsNullOrEmpty(localVersion) || !File.Exists(zipPath))
            return false;

        try
        {
            using var zip = ZipFile.OpenRead(zipPath);
            var entry = zip.GetEntry("update.json");
            if (entry == null)
                return false;

            using var stream = entry.Open();
            using var document = JsonDocument.Parse(stream);

            var from = document.RootElement.TryGetProperty("from", out var value) ? value.GetString() : null;

            return string.Equals(from, localVersion, StringComparison.OrdinalIgnoreCase);
        }
        catch
        {
            return false;
        }
    }

    private string BuildUrl(string asset) =>
        $"https://github.com/{Repository}/releases/download/{ReleaseTag}/{asset}";

    private async Task<(string Version, string Json)> GetRemoteManifestAsync(CancellationToken cancellationToken)
    {
        var json = await Http.GetStringAsync(BuildUrl("manifest.json"), cancellationToken);

        using var document = JsonDocument.Parse(json);
        var version = document.RootElement.GetProperty("version").GetString();

        return (version, json);
    }

    private static async Task<bool> TryDownloadAsync(string url, string path, CancellationToken cancellationToken)
    {
        try
        {
            using var response = await Http.GetAsync(url, HttpCompletionOption.ResponseHeadersRead, cancellationToken);
            if (!response.IsSuccessStatusCode)
                return false;

            await using var file = File.Create(path);
            await response.Content.CopyToAsync(file, cancellationToken);
            return true;
        }
        catch
        {
            if (File.Exists(path))
                File.Delete(path);

            return false;
        }
    }

    private static string ReadManifestVersion(string path)
    {
        try
        {
            if (!File.Exists(path))
                return null;

            using var document = JsonDocument.Parse(File.ReadAllText(path));

            return document.RootElement.TryGetProperty("version", out var value) ? value.GetString() : null;
        }
        catch
        {
            return null;
        }
    }
}
