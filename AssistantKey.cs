namespace SuperZip;

internal static class AssistantKey
{
    public static string? Read()
    {
        var path = Environment.GetEnvironmentVariable("SUPERZIP_ENV_FILE", EnvironmentVariableTarget.User);
        if (string.IsNullOrWhiteSpace(path))
            return Environment.GetEnvironmentVariable("OPENAI_API_KEY");
        try
        {
            return ReadFile(path);
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException or ArgumentException or NotSupportedException)
        {
            throw new AssistantException("Cannot read the configured .env file. Check SUPERZIP_ENV_FILE in Windows user settings.");
        }
    }

    internal static string ReadFile(string path)
    {
        var lines = File.ReadLines(path).Select(line => line.Trim())
            .Where(line => line.Length > 0 && !line.StartsWith('#')).ToArray();
        foreach (var line in lines)
        {
            var parts = line.Split('=', 2);
            if (parts.Length == 2 && parts[0].Trim() == "OPENAI_API_KEY")
                return Validate(parts[1]);
        }
        if (lines.Length == 1 && !lines[0].Contains('=')) return Validate(lines[0]);
        throw new AssistantException("Set OPENAI_API_KEY in your .env file or put the key on a line by itself.");
    }

    static string Validate(string value)
    {
        var key = value.Trim().Trim('"', (char)39);
        if (key.Length == 0 || key.Any(c => c <= ' ' || c >= 127))
            throw new AssistantException("The configured .env key is empty or contains invalid characters.");
        return key;
    }
}
