namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Services.ConnectionServices;

public class ConnectionManager : IConnectionManager
{
    public bool IsConnected { get; private set; }

    public string? CurrentPath { get; private set; }

    public string? Mode { get; private set; }

    public void Connect(string absolutePath, string? mode)
    {
        if (string.IsNullOrWhiteSpace(absolutePath))
            throw new ArgumentException("Path cannot be null or empty", nameof(absolutePath));

        if (!Path.IsPathRooted(absolutePath))
            throw new ArgumentException("Path must be absolute", nameof(absolutePath));

        if (!Directory.Exists(absolutePath))
            throw new DirectoryNotFoundException($"Directory not found: {absolutePath}");

        CurrentPath = Path.GetFullPath(absolutePath);
        Mode = mode;
        IsConnected = true;
    }

    public void Disconnect()
    {
        if (!IsConnected)
            throw new InvalidOperationException("No active connection");

        IsConnected = false;
        CurrentPath = null;
        Mode = null;
    }
}