namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Services.DirectoryNavigations.ServicesForDirectoryNovigation;

public static class PathResolver
{
    public static string Normalize(string path)
    {
        if (string.IsNullOrEmpty(path))
            return "/";

        path = path.Replace('\\', '/').Replace("//", "/", StringComparison.OrdinalIgnoreCase);

        var parts = new Stack<string>();

        foreach (string part in path.Split('/', StringSplitOptions.RemoveEmptyEntries))
        {
            if (part == ".")
            {
                continue;
            }
            else if (part == "..")
            {
                if (parts.Count > 0)
                    parts.Pop();
            }
            else
            {
                parts.Push(part);
            }
        }

        string[] normalized = parts.Reverse().ToArray();
        return "/" + string.Join("/", normalized);
    }

    public static bool IsAbsolute(string path)
    {
        if (string.IsNullOrEmpty(path))
            return false;

        return path.StartsWith('/') ||
               (path.Length >= 2 && char.IsLetter(path[0]) && path[1] == ':');
    }

    public static string Combine(string basePath, string relativePath)
    {
        if (string.IsNullOrEmpty(relativePath))
            return basePath;

        if (IsAbsolute(relativePath))
            return Normalize(relativePath);

        string combined = basePath.TrimEnd('/') + "/" + relativePath.TrimStart('/');
        return Normalize(combined);
    }

    public static string GetAbsolutePath(string connectionPath, string localPath)
    {
        if (localPath == "/" || string.IsNullOrEmpty(localPath))
            return connectionPath;

        string relativePart = localPath.TrimStart('/');
        return Path.Combine(connectionPath, relativePart);
    }

    public static string GetLocalPath(string connectionPath, string absolutePath)
    {
        if (absolutePath.StartsWith(connectionPath))
        {
            string relative = absolutePath.Substring(connectionPath.Length);
            return "/" + relative.TrimStart(Path.DirectorySeparatorChar)
                .Replace(Path.DirectorySeparatorChar, '/');
        }

        throw new InvalidOperationException($"Path is outside connection: {absolutePath}");
    }

    public static bool IsWithinConnection(string connectionPath, string absolutePath)
    {
        return absolutePath.StartsWith(connectionPath);
    }

    public static bool IsLocalPathWithinBounds(string localPath)
    {
        string normalized = Normalize(localPath);
        return !normalized.StartsWith("../") && normalized != "..";
    }
}