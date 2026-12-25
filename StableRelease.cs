using System.Net.Http;
using System.Text.Json;

namespace SuperZip;

internal sealed record StableRelease(Version Version, JsonElement Metadata)
{
    public string Tag => "v" + Version;

    internal static StableRelease? Highest(JsonElement page, StableRelease? best = null)
    {
        foreach (var release in page.EnumerateArray())
        {
            if (release.GetProperty("draft").GetBoolean() || release.GetProperty("prerelease").GetBoolean()) continue;
            var tag = release.GetProperty("tag_name").GetString();
            if (tag is not { Length: > 1 } || tag[0] != 'v' || !Version.TryParse(tag[1..], out var version)
                || version.Build < 0 || version.Revision >= 0 || tag != "v" + version) continue;
            if (best == null || version > best.Version)
                best = new StableRelease(version, release.Clone());
        }
        return best;
    }

    internal static async Task<StableRelease?> FindAsync(HttpClient client, string repo, Version installed)
    {
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(20));
        StableRelease? best = null;
        for (int page = 1; ; page++)
        {
            using var request = new HttpRequestMessage(HttpMethod.Get,
                $"https://api.github.com/repos/{repo}/releases?per_page=100&page={page}");
            request.Headers.UserAgent.ParseAdd("SuperZip/" + installed);
            request.Headers.CacheControl = new() { NoCache = true };
            using var response = await client.SendAsync(request, timeout.Token);
            if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                throw new InvalidDataException("The public update repository is unavailable.");
            response.EnsureSuccessStatusCode();
            using var json = JsonDocument.Parse(await response.Content.ReadAsByteArrayAsync(timeout.Token));
            best = Highest(json.RootElement, best);
            if (json.RootElement.GetArrayLength() < 100) return best;
        }
    }
}
