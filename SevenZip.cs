using System.Diagnostics;
using System.Text;
using System.Text.RegularExpressions;
namespace SuperZip;

public record Entry(string Name, string Size, bool Folder);

public static class SevenZip
{
    static string Find()
    {
        string[] paths =
        {
            Path.Combine(AppContext.BaseDirectory, "Engine", "7z.exe"),
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles), "7-Zip", "7z.exe")
        };
        return paths.FirstOrDefault(File.Exists)
            ?? throw new FileNotFoundException("7-Zip was not found. Install it from 7-zip.org, then try again.");
    }

    public static async Task<string> Run(IEnumerable<string> args, IProgress<int>? progress, CancellationToken token, bool rar = false)
    {
        var info = new ProcessStartInfo(rar ? ArchiveWriter.FindRar() : Find())
        {
            UseShellExecute = false, CreateNoWindow = true,
            RedirectStandardOutput = true, RedirectStandardError = true, RedirectStandardInput = true,
            StandardOutputEncoding = Encoding.UTF8, StandardErrorEncoding = Encoding.UTF8
        };
        info.Environment.Remove("OPENAI_API_KEY");
        if (!rar)
        {
            info.ArgumentList.Add("-sccUTF-8");
            info.ArgumentList.Add("-bsp1");
        }
        foreach (var a in args) info.ArgumentList.Add(a);

        using var process = Process.Start(info)!;
        process.StandardInput.Close();
        using var stop = token.Register(() => { try { process.Kill(true); } catch { } });

        var errors = process.StandardError.ReadToEndAsync();
        var output = new StringBuilder();
        var buffer = new char[4096];
        int read;
        while ((read = await process.StandardOutput.ReadAsync(buffer)) > 0)
        {
            output.Append(buffer, 0, read);
            var match = Regex.Match(new string(buffer, 0, read), @"(\d{1,3})%", RegexOptions.RightToLeft);
            if (match.Success) progress?.Report(int.Parse(match.Groups[1].Value));
        }
        await process.WaitForExitAsync();
        token.ThrowIfCancellationRequested();
        var error = await errors;
        if (process.ExitCode != 0)
            throw new InvalidOperationException(string.IsNullOrWhiteSpace(error)
                ? $"{(rar ? "WinRAR" : "7-Zip")} stopped with code {process.ExitCode}." : error.Trim());
        return output.ToString();
    }

    public static async Task<List<Entry>> List(string archive, string password, CancellationToken token)
    {
        var text = await Run(new[] { "l", "-slt", "-p" + password, "--", archive }, null, token);
        var list = new List<Entry>();
        var start = text.IndexOf("----------", StringComparison.Ordinal);
        if (start < 0) return list;
        foreach (var block in text[start..].Replace("\r", "").Split("\n\n"))
        {
            var fields = block.Split('\n').Select(l => l.Split(" = ", 2)).Where(p => p.Length == 2)
                .GroupBy(p => p[0]).ToDictionary(g => g.Key, g => g.First()[1]);
            if (fields.Count == 0) continue;
            var name = fields.GetValueOrDefault("Path", Path.GetFileNameWithoutExtension(archive));
            var folder = fields.GetValueOrDefault("Folder") == "+" || fields.GetValueOrDefault("Attributes","").StartsWith("D");
            long.TryParse(fields.GetValueOrDefault("Size"), out var bytes);
            list.Add(new Entry(name, BrowserRow.Bytes(bytes), folder));
        }
        return list;
    }
}
