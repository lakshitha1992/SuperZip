namespace SuperZip;

internal static class DragPath
{
    public static string Resolve(string stage, string entry)
    {
        var path = stage;
        foreach (string part in entry.Split('/', '\\'))
        {
            if (part.Length == 0 || part.EndsWith('.') || part.EndsWith(' ') ||
                part.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0)
                throw new InvalidDataException("Unsafe entry name.");
            path = Path.Combine(path, part);
            if ((File.GetAttributes(path) & FileAttributes.ReparsePoint) != 0)
                throw new InvalidDataException("Linked entries cannot be dragged out.");
        }
        return path;
    }
}
