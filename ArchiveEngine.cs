using System.Diagnostics;
using System.Text;
using System.Text.Json;

namespace SuperZip;

internal static class ArchiveEngine
{
    static bool IsSz(string archive) => Path.GetExtension(archive).Equals(".sz", StringComparison.OrdinalIgnoreCase);

    static async Task<JsonElement> RunSz(object request, CancellationToken token)
    {
        token.ThrowIfCancellationRequested();
        var engine = Path.Combine(AppContext.BaseDirectory, "Engine", "SZip");
        var info = new ProcessStartInfo(Path.Combine(engine, "python.exe"))
        {
            WorkingDirectory = engine, UseShellExecute = false, CreateNoWindow = true,
            RedirectStandardInput = true, RedirectStandardOutput = true, RedirectStandardError = true,
            StandardInputEncoding = new UTF8Encoding(false), StandardOutputEncoding = Encoding.UTF8,
            StandardErrorEncoding = Encoding.UTF8
        };
        foreach (var arg in new[] { "-I", "-B", "-X", "utf8", Path.Combine(engine, "desktop.py") })
            info.ArgumentList.Add(arg);
        using var process = Process.Start(info)!;
        using var cancel = token.Register(() => { try { process.Kill(true); } catch (InvalidOperationException) {} });
        var output = process.StandardOutput.ReadToEndAsync();
        var errors = process.StandardError.ReadToEndAsync();
        try
        {
            await process.StandardInput.WriteAsync(JsonSerializer.Serialize(request));
            process.StandardInput.Close();
        }
        catch (IOException) when (process.HasExited || token.IsCancellationRequested) {}
        await process.WaitForExitAsync();
        token.ThrowIfCancellationRequested();
        if (process.ExitCode != 0) throw new InvalidDataException((await errors).Trim());
        var json = await output;
        return await Task.Run(() => JsonSerializer.Deserialize<JsonElement>(json), token);
    }

    public static async Task CreateSz(string output, IEnumerable<string> inputs, int level,
        bool overwrite, IProgress<int> progress, CancellationToken token)
    {
        // Keep the engine's intermediate files together for cancellation cleanup.
        var work = Path.Combine(Path.GetDirectoryName(output)!, ".superzip-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(work);
        try
        {
            var archive = Path.Combine(work, "result.sz");
            await RunSz(new { action = "create", archive, inputs, level = new[] { "fast", "normal", "max" }[level] }, token);
            token.ThrowIfCancellationRequested();
            File.Move(archive, output, overwrite);
            progress.Report(100);
        }
        finally { Directory.Delete(work, true); }
    }

    public static async Task<List<Entry>> List(string archive, string password, CancellationToken token)
    {
        if (!IsSz(archive)) return await SevenZip.List(archive, password, token);
        var result = await RunSz(new { action = "list", archive }, token).ConfigureAwait(false);
        return result.EnumerateArray().Select(e => new Entry(e[0].GetString()!,
            BrowserRow.Bytes(e[1].GetInt64()), e[2].GetBoolean())).ToList();
    }

    public static async Task Test(string archive, string password, IProgress<int> progress, CancellationToken token)
    {
        if (IsSz(archive))
            await RunSz(new { action = "test", archive }, token);
        else
            await SevenZip.Run(new[] { "t", "-p" + password, "--", archive }, progress, token);
        progress.Report(100);
    }

    public static async Task Extract(string archive, string output, string[] selected, string password,
        IProgress<int> progress, CancellationToken token)
    {
        if (IsSz(archive))
        {
            await RunSz(new { action = "extract", archive, output, selected }, token);
            progress.Report(100);
            return;
        }
        var args = new List<string> { "x", "-aou", "-y", "-spd", "-p" + password, "-o" + output };
        string? list = null;
        try
        {
            if (selected.Length > 0)
            {
                if (selected.Any(n => n.IndexOfAny(['\r','\n','\0']) >= 0))
                    throw new InvalidDataException("Invalid archive entry name.");
                list = Path.Combine(Path.GetTempPath(), $"SuperZip-{Guid.NewGuid():N}.txt");
                await File.WriteAllLinesAsync(list, selected, token);
                args.Add("-scsUTF-8");
                args.Add("-ssc");
                args.Add("-i@" + list);
            }
            args.Add("--");
            args.Add(archive);
            await SevenZip.Run(args, progress, token);
        }
        finally { if (list != null) File.Delete(list); }
    }
}
