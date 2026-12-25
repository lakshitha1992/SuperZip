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

var work = Directory.CreateTempSubdirectory("SuperZipTest-");
try
{
    string root = Path.Combine(work.FullName, "Folder with spaces");
    Directory.CreateDirectory(Path.Combine(root, "nested", "empty"));
    File.WriteAllText(Path.Combine(root, "nested", "café.txt"), "inside");
    File.WriteAllText(Path.Combine(root, "second.txt"), "second");
    File.WriteAllText(Path.Combine(root, "omit.txt"), "not selected");
    var progress = new Progress<int>();
    foreach (var type in new[] { "zip", "sz", "7z" })
    {
        var file = Path.Combine(work.FullName, "archive." + type);
        await ArchiveWriter.Save(type, 0, "", [root], file, false, progress, default);
        await ArchiveEngine.Test(file, "", progress, default);
        var entries = await ArchiveEngine.List(file, "", default);
        Assert(entries.Any(entry => entry.Name.EndsWith("café.txt")));
        var stage = Path.Combine(work.FullName, type);
        string[] selected = [@"Folder with spaces\nested", @"Folder with spaces\second.txt"];
        await ArchiveEngine.Extract(file, stage, selected, "", progress, default);
        Assert(File.ReadAllText(DragPath.Resolve(stage, selected[1])) == "second");
        var folder = DragPath.Resolve(stage, selected[0]);
        Assert(File.ReadAllText(Path.Combine(folder, "café.txt")) == "inside");
        Assert(Directory.Exists(Path.Combine(folder, "empty")));
        Assert(!File.Exists(Path.Combine(stage, "Folder with spaces", "omit.txt")));
        var one = Path.Combine(work.FullName, type + "-single");
        var child = selected[0] + @"\café.txt";
        await ArchiveEngine.Extract(file, one, [child], "", progress, default);
        Assert(File.ReadAllText(DragPath.Resolve(one, child)) == "inside");
        try { DragPath.Resolve(stage, @"..\outside"); throw new Exception("Unsafe path accepted"); }
        catch (InvalidDataException) {}
        Console.WriteLine($"{type} archive and drag staging passed.");
    }
}
finally { work.Delete(true); }

static class BrowserRow
{
    public static string Bytes(long value) => value.ToString();
}
