namespace SuperZip;

internal static class ArchiveWriter
{
    static string? RarPath => new[] { Environment.SpecialFolder.ProgramFiles, Environment.SpecialFolder.ProgramFilesX86 }
        .Select(folder => Path.Combine(Environment.GetFolderPath(folder), "WinRAR", "Rar.exe"))
        .FirstOrDefault(File.Exists);

    public static string? Validate(string type, List<string> files, bool individual, string password)
    {
        if (type == "rar" && RarPath == null)
            return "Install WinRAR to create RAR archives, or choose ZIP or 7z.";
        if (password.Length != 0 && type is not ("zip" or "7z" or "rar"))
            return "Only ZIP, 7z and RAR support passwords. Clear the password or choose one of those formats.";
        if ((type is "gz" or "bz2" or "xz") && ((!individual && files.Count > 1) || files.Any(Directory.Exists)))
            return $"Use tar.{type} for folders or multiple files, or compress individual files separately.";
        return null;
    }

    public static async Task Save(string type, int level, string password, IEnumerable<string> sources,
        string output, bool overwrite, IProgress<int> progress, CancellationToken token)
    {
        if (type == "sz")
        {
            await ArchiveEngine.CreateSz(output, sources, level, overwrite, progress, token);
            return;
        }
        bool rar = type == "rar";
        var temp = output + "." + Guid.NewGuid().ToString("N") + (rar ? ".tmp.rar" : ".tmp");
        var work = Directory.CreateTempSubdirectory("SuperZip-").FullName;
        var list = Path.Combine(work, "files.txt");
        string? tar = null;
        try
        {
            await File.WriteAllLinesAsync(list, sources, token);
            if (type.StartsWith("tar."))
            {
                tar = Path.Combine(work, Path.GetFileNameWithoutExtension(output) +
                    (Path.GetFileNameWithoutExtension(output).EndsWith(".tar", StringComparison.OrdinalIgnoreCase) ? "" : ".tar"));
                await SevenZip.Run(new[] { "a", "-ttar", "-scsUTF-8", tar, "@" + list }, null, token);
            }
            var format = type.Split('.').Last() switch
            {
                "gz" => "gzip", "bz2" => "bzip2", var other => other
            };
            var args = new List<string> { "a" };
            if (rar)
            {
                args.AddRange(new[] { "-cfg-", "-ep1", "-scfl", "-m" + new[] { 1, 3, 5 }[level] });
                if (password.Length > 0) args.Add("-hp" + password);
            }
            else
            {
                args.Add("-t" + format);
                args.Add("-scsUTF-8");
                if (format != "tar") args.Add("-mx=" + new[] { 1, 5, 9 }[level]);
                if (level == 2 && format == "7z")
                    args.AddRange(new[] { "-m0=lzma2", "-mfb=273", "-md=128m", "-ms=on", "-mmt=2" });
                if (level == 2 && format == "zip") args.AddRange(new[] { "-mfb=258", "-mpass=15" });
                if (password.Length > 0)
                {
                    args.Add("-p" + password);
                    args.Add(format == "7z" ? "-mhe=on" : "-mem=AES256");
                }
            }
            args.Add(temp);
            args.Add(tar ?? "@" + list);
            await SevenZip.Run(args, progress, token, rar);
            token.ThrowIfCancellationRequested();
            File.Move(temp, output, overwrite);
        }
        finally
        {
            File.Delete(temp);
            File.Delete(list);
            if (tar != null) File.Delete(tar);
            Directory.Delete(work);
        }
    }

    internal static string FindRar() => RarPath ?? throw new FileNotFoundException("WinRAR is required to create RAR files.");
}
