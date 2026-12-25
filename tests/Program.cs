using SuperZip;
using System.Text.Json;

static void Assert(bool condition)
{
    if (!condition) throw new Exception("Release selection test failed.");
}

using var releases = JsonDocument.Parse("""
[
  {"tag_name":"v1.3.1","draft":false,"prerelease":false},
  {"tag_name":"v1.4.0","draft":false,"prerelease":false},
  {"tag_name":"v1.5.0","draft":true,"prerelease":false},
  {"tag_name":"v2.0.0","draft":false,"prerelease":true},
  {"tag_name":"v1.2.2","draft":false,"prerelease":false}
]
""");
var best = StableRelease.Highest(releases.RootElement)!;
Assert(best.Tag == "v1.4.0" && best.Version > new Version("1.3.0.0"));
Assert(best.Version <= new Version("1.4.0.0"));
using var nextPage = JsonDocument.Parse("""[{"tag_name":"v1.10.0","draft":false,"prerelease":false}]""");
Assert(StableRelease.Highest(nextPage.RootElement, best)!.Tag == "v1.10.0");
if (args.Contains("--live"))
{
    using var client = new HttpClient();
    var live = await StableRelease.FindAsync(client, "lakshitha1992/SuperZip", new Version("1.3.0.0"));
    Console.WriteLine($"1.3.0 -> {live?.Tag}");
}
Console.WriteLine("Release selection checks passed.");
