namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Services.DirectoryNavigations.ServicesForDirectoryNovigation;

public static class PathValidator
{
    public static void ValidateConnection(bool isConnected)
    {
        if (!isConnected)
            throw new InvalidOperationException("Not connected to any file system. Use 'connect' first.");
    }

    public static void ValidateDepth(int depth)
    {
        if (depth <= 0)
            throw new ArgumentException("Depth must be greater than 0", nameof(depth));
    }

    public static void ValidateDirectoryExists(string absolutePath, string localPath)
    {
        if (!Directory.Exists(absolutePath))
            throw new DirectoryNotFoundException($"Directory does not exist: {localPath}");
    }

    public static void ValidateFileExists(string absolutePath, string localPath)
    {
        if (!File.Exists(absolutePath))
            throw new FileNotFoundException($"File does not exist: {localPath}");
    }

    public static void ValidatePathWithinConnection(string connectionPath, string absolutePath, string localPath)
    {
        if (!PathResolver.IsWithinConnection(connectionPath, absolutePath))
            throw new ArgumentException($"Cannot go outside connection path. Path: {localPath}");
    }

    public static void ValidateLocalPathWithinBounds(string localPath)
    {
        if (!PathResolver.IsLocalPathWithinBounds(localPath))
            throw new ArgumentException($"Path goes outside connection bounds: {localPath}");
    }
}