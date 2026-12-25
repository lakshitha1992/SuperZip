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

    async Task CheckUpdates(bool manual)
    {
        if (checking || _cancel != null) return;
        checking = true;
        try
        {
            var assembly = typeof(App).Assembly;
            var repo = assembly.GetCustomAttributes<AssemblyMetadataAttribute>()
                .FirstOrDefault(a => a.Key == "UpdateRepository")?.Value;
            if (string.IsNullOrWhiteSpace(repo))
                throw new InvalidOperationException("This build has no GitHub update repository.");

            using var request = new HttpRequestMessage(HttpMethod.Get,
                $"https://api.github.com/repos/{repo}/releases/latest");
            request.Headers.UserAgent.ParseAdd("SuperZip/" + assembly.GetName().Version);
            using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(15));
            using var response = await Updates.SendAsync(request, timeout.Token);
            if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
            {
                if (!manual) return;
                using var probe = new HttpRequestMessage(HttpMethod.Get, $"https://api.github.com/repos/{repo}");
                probe.Headers.UserAgent.ParseAdd("SuperZip/" + assembly.GetName().Version);
                using var metadata = await Updates.SendAsync(probe, timeout.Token);
                if (metadata.StatusCode == System.Net.HttpStatusCode.NotFound)
                {
                    Show($"GitHub cannot find a public update repository at {repo}. It may be private or moved.",
                        InfoBarSeverity.Warning);
                    return;
                }
                metadata.EnsureSuccessStatusCode();
                Show($"No stable release has been published at {repo} yet.", InfoBarSeverity.Informational);
                return;
            }
            response.EnsureSuccessStatusCode();
            using var json = JsonDocument.Parse(await response.Content.ReadAsByteArrayAsync());
            var release = json.RootElement;
            var tag = release.GetProperty("tag_name").GetString()!;
            if (!tag.StartsWith('v') || !Version.TryParse(tag[1..], out var version) ||
                version.Build < 0 || tag != $"v{version.ToString(3)}")
                throw new InvalidDataException("Unexpected release version.");
            if (version <= assembly.GetName().Version)
            {
                if (manual) Show("SuperZip is up to date.", InfoBarSeverity.Success);
                return;
            }

            var asset = release.GetProperty("assets").EnumerateArray()
                .SingleOrDefault(a => a.GetProperty("name").GetString() == InstallerName);
            if (asset.ValueKind == JsonValueKind.Undefined)
                throw new InvalidDataException($"Release {tag} is missing {InstallerName}.");
            var digest = asset.GetProperty("digest").GetString();
            if (digest?.StartsWith("sha256:") != true || digest.Length != 71)
                throw new InvalidDataException("Installer checksum unavailable.");
            if (_cancel != null) return;
            var prompt = new ContentDialog
            {
                XamlRoot = Root.XamlRoot,
                Title = $"SuperZip {version} is available",
                Content = $"Download and install version {version} from {repo} on GitHub? SuperZip will close and reopen automatically. Please finish any work in other SuperZip windows first.",
                PrimaryButtonText = "Download and install",
                CloseButtonText = "Later"
            };
            if (await prompt.ShowAsync() != ContentDialogResult.Primary) return;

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
            if (manual) Show("Update check failed. " + ex.Message, InfoBarSeverity.Warning);
        }
        finally { checking = false; }
    }
}
