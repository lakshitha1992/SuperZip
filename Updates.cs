using System.Diagnostics;
using System.Net.Http;
using System.Reflection;
using System.Security.Cryptography;
using System.Text.Json;
using Microsoft.UI.Xaml.Controls;

namespace SuperZip;

public sealed partial class MainWindow
{
    static readonly HttpClient Updates = new() { Timeout = TimeSpan.FromMinutes(5) };
    const string InstallerName = "SuperZip-Setup-x64.exe";
    bool checking;
    bool reportCheck;

    async Task ShowReleaseStatus(string repo, Version installed, Version latest)
    {
        string versions = $"Installed {installed.ToString(3)}. Latest GitHub release {latest}.";
        try
        {
            using var request = new HttpRequestMessage(HttpMethod.Get,
                $"https://api.github.com/repos/{repo}/actions/workflows/release.yml/runs?branch=main&per_page=1");
            request.Headers.UserAgent.ParseAdd("SuperZip/" + installed);
            request.Headers.CacheControl = new() { NoCache = true };
            using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(5));
            using var response = await Updates.SendAsync(request, timeout.Token);
            if (response.IsSuccessStatusCode)
            {
                using var json = JsonDocument.Parse(await response.Content.ReadAsByteArrayAsync());
                var runs = json.RootElement.GetProperty("workflow_runs");
                if (runs.GetArrayLength() > 0)
                {
                    var run = runs[0];
                    if (run.GetProperty("status").GetString() != "completed")
                    {
                        Show($"{versions} A release is being prepared. Check again in a few minutes.", InfoBarSeverity.Informational);
                        return;
                    }
                    if (run.GetProperty("conclusion").GetString() != "success")
                    {
                        Show($"{versions} The latest GitHub release job did not finish successfully.", InfoBarSeverity.Warning);
                        return;
                    }
                }
            }
        }
        catch (Exception ex) when (ex is HttpRequestException or OperationCanceledException or JsonException or KeyNotFoundException)
        {
            // The release comparison remains valid if GitHub Actions is unavailable.
        }
        Show(versions + " No newer release is available.", InfoBarSeverity.Success);
    }

    async Task CheckUpdates(bool manual)
    {
        if (_cancel != null) return;
        if (manual)
        {
            reportCheck = true;
            Show("Checking GitHub for updates...", InfoBarSeverity.Informational);
        }
        if (checking) return;
        checking = true;
        try
        {
            var assembly = typeof(App).Assembly;
            var repo = assembly.GetCustomAttributes<AssemblyMetadataAttribute>()
                .FirstOrDefault(a => a.Key == "UpdateRepository")?.Value;
            if (string.IsNullOrWhiteSpace(repo))
                throw new InvalidOperationException("This build has no GitHub update repository.");

            var installed = assembly.GetName().Version!;
            var latest = await StableRelease.FindAsync(Updates, repo, installed);
            if (latest == null)
            {
                if (reportCheck) Show("No stable release has been published yet.", InfoBarSeverity.Informational);
                return;
            }
            if (latest.Version <= installed)
            {
                if (reportCheck) await ShowReleaseStatus(repo, installed, latest.Version);
                return;
            }

            while (true)
            {
                if (_cancel != null) return;
                if (reportCheck) Status.IsOpen = false;
                var prompt = new ContentDialog
                {
                    XamlRoot = Root.XamlRoot,
                    Title = $"SuperZip {latest.Version} is available",
                    Content = $"Update directly from {installed.ToString(3)} to {latest.Version}? SuperZip will restart automatically. Finish any work in other SuperZip windows first.",
                    PrimaryButtonText = "Download and install",
                    CloseButtonText = "Later"
                };
                if (await prompt.ShowAsync() != ContentDialogResult.Primary) return;
                reportCheck = true;
                Show("Confirming the latest release...", InfoBarSeverity.Informational);
                var current = await StableRelease.FindAsync(Updates, repo, installed);
                if (current == null || current.Version < latest.Version)
                    throw new InvalidDataException("The selected release is no longer available. Check again later.");
                bool confirmed = latest.Version == current.Version;
                latest = current;
                if (confirmed) break;
            }
            Status.IsOpen = false;
            if (_cancel != null) return;
            var version = latest.Version;
            var tag = latest.Tag;
            var asset = latest.Metadata.GetProperty("assets").EnumerateArray()
                .SingleOrDefault(a => a.GetProperty("name").GetString() == InstallerName);
            if (asset.ValueKind == JsonValueKind.Undefined)
                throw new InvalidDataException($"Release {tag} is missing {InstallerName}.");
            var digest = asset.GetProperty("digest").GetString();
            if (digest?.StartsWith("sha256:") != true || digest.Length != 71)
                throw new InvalidDataException("Installer checksum unavailable.");

            await Work("", async (progress, token) =>
            {
                Show("Downloading SuperZip " + version + "...", InfoBarSeverity.Informational);
                var url = $"https://github.com/{repo}/releases/download/{tag}/{InstallerName}";
                var file = Path.Combine(Path.GetTempPath(), $"SuperZip-{Guid.NewGuid():N}.exe");
                using var download = await Updates.GetAsync(url, HttpCompletionOption.ResponseHeadersRead, token);
                download.EnsureSuccessStatusCode();
                using var input = await download.Content.ReadAsStreamAsync(token);
                using var output = new FileStream(file, FileMode.CreateNew, FileAccess.ReadWrite, FileShare.Read, 81920, true);
                try
                {
                    var size = asset.GetProperty("size").GetInt64();
                    var buffer = new byte[81920];
                    int count;
                    while ((count = await input.ReadAsync(buffer, token)) > 0)
                    {
                        await output.WriteAsync(buffer.AsMemory(0, count), token);
                        if (output.Position > size) throw new InvalidDataException("Unexpected installer size.");
                        progress.Report((int)(100.0 * output.Position / size));
                    }
                    if (output.Length != size) throw new InvalidDataException("Incomplete installer.");
                    Show("Verifying installer...", InfoBarSeverity.Informational);
                    output.Position = 0;
                    var hash = Convert.ToHexString(await SHA256.HashDataAsync(output, token));
                    if (!hash.Equals(digest[7..], StringComparison.OrdinalIgnoreCase))
                        throw new InvalidDataException("Installer checksum mismatch. Update stopped.");
                    token.ThrowIfCancellationRequested();
                    output.Close();
                    var setup = new ProcessStartInfo(file)
                    {
                        UseShellExecute = true,
                        Arguments = "/SP- /SILENT /NORESTART /NOCLOSEAPPLICATIONS /NORESTARTAPPLICATIONS /SUPERZIPUPDATE=1"
                    };
                    using var installer = Process.Start(setup)
                        ?? throw new IOException("Could not start the SuperZip installer.");
                }
                catch
                {
                    output.Close();
                    File.Delete(file);
                    throw;
                }
                Close();
            });
        }
        catch (Exception ex)
        {
            if (reportCheck) Show("Update check failed. " + ex.Message, InfoBarSeverity.Warning);
        }
        finally { checking = reportCheck = false; }
    }
}
