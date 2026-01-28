using Itmo.ObjectOrientedProgramming.Lab4.Core.Services.ConnectionServices;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Services.DirectoryNavigations;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Services.DirectoryNavigations.ServicesForDirectoryNovigation;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Services.FileOperations;

public class FileOperation : IFileOperations
{
    private IConnectionManager ConnectionManager { get; }

    private IDirectoryNavigator DirectoryNavigator { get; }

    public FileOperation(IConnectionManager connectionManager, IDirectoryNavigator directoryNavigator)
    {
        ConnectionManager = connectionManager;
        DirectoryNavigator = directoryNavigator;
    }

    public string ReadFile(string path)
    {
        PathValidator.ValidateConnection(ConnectionManager.IsConnected);

        string absolutePath = PathResolver.GetAbsolutePath(path, DirectoryNavigator.CurrentLocalPath);

        PathValidator.ValidateFileExists(absolutePath, path);

        string connectionPath = ConnectionManager.CurrentPath
                                ?? throw new InvalidOperationException("No connection path found");
        PathValidator.ValidatePathWithinConnection(connectionPath, absolutePath, path);

        return File.ReadAllText(absolutePath);
    }

    public void CopyFile(string source, string destination)
    {
        PathValidator.ValidateConnection(ConnectionManager.IsConnected);

        string absoluteSourcePath = PathResolver.GetAbsolutePath(source, DirectoryNavigator.CurrentLocalPath);
        string absoluteDestinationPath = PathResolver.GetAbsolutePath(destination, DirectoryNavigator.CurrentLocalPath);

        PathValidator.ValidateFileExists(absoluteSourcePath, source);

        string connectionPath = ConnectionManager.CurrentPath
                                ?? throw new InvalidOperationException("No connection path found");

        PathValidator.ValidatePathWithinConnection(connectionPath, absoluteSourcePath, source);
        PathValidator.ValidatePathWithinConnection(connectionPath, absoluteDestinationPath, destination);

        if (Directory.Exists(absoluteDestinationPath))
        {
            string fileName = Path.GetFileName(absoluteDestinationPath);
            absoluteDestinationPath = Path.Combine(absoluteDestinationPath, fileName);
        }
        else
        {
            string? parentDirectory = Path.GetDirectoryName(absoluteDestinationPath);
            if (string.IsNullOrEmpty(parentDirectory))
                throw new DirectoryNotFoundException($"Destination not found: {destination}");

            if (!Directory.Exists(parentDirectory))
                throw new DirectoryNotFoundException($"Destination directory not found: {parentDirectory}");
        }

        File.Copy(absoluteSourcePath, absoluteDestinationPath, true);
    }

    public void MoveFile(string source, string destination)
    {
        PathValidator.ValidateConnection(ConnectionManager.IsConnected);

        string absoluteSourcePath = PathResolver.GetAbsolutePath(source, DirectoryNavigator.CurrentLocalPath);
        string absoluteDestinationPath = PathResolver.GetAbsolutePath(destination, DirectoryNavigator.CurrentLocalPath);

        PathValidator.ValidateFileExists(absoluteSourcePath, source);

        string connectionPath = ConnectionManager.CurrentPath
                                ?? throw new InvalidOperationException("No connection path found");

        PathValidator.ValidatePathWithinConnection(connectionPath, absoluteSourcePath, source);
        PathValidator.ValidatePathWithinConnection(connectionPath, absoluteDestinationPath, destination);

        if (Directory.Exists(absoluteDestinationPath))
        {
            string fileName = Path.GetFileName(absoluteSourcePath);
            absoluteDestinationPath = Path.Combine(absoluteDestinationPath, fileName);
        }
        else
        {
            string? parentDirectory = Path.GetDirectoryName(absoluteDestinationPath);
            if (string.IsNullOrEmpty(parentDirectory))
                throw new ArgumentException($"Invalid destination path: {destination}");

            if (!Directory.Exists(parentDirectory))
                throw new DirectoryNotFoundException($"Destination directory not found: {parentDirectory}");
        }

        if (Path.GetFullPath(absoluteSourcePath)
            .Equals(
                Path.GetFullPath(absoluteDestinationPath),
                StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException("Source and destination paths are the same");
        }

        if (File.Exists(absoluteDestinationPath))
        {
            throw new IOException($"File already exists at destination: {absoluteDestinationPath}");
        }

        File.Move(absoluteSourcePath, absoluteDestinationPath, true);
    }

    public void DeleteFile(string path)
    {
        PathValidator.ValidateConnection(ConnectionManager.IsConnected);
        string absolutePath = PathResolver.GetAbsolutePath(path, DirectoryNavigator.CurrentLocalPath);

        PathValidator.ValidateFileExists(absolutePath, path);

        string connectionPath = ConnectionManager.CurrentPath
                                ?? throw new InvalidOperationException("No connection path found");
        PathValidator.ValidatePathWithinConnection(connectionPath, absolutePath, path);

        File.Delete(absolutePath);

        if (File.Exists(absolutePath))
        {
            throw new IOException($"Failed to delete file: {path}");
        }
    }

    public void RenameFile(string path, string newName)
    {
        PathValidator.ValidateConnection(ConnectionManager.IsConnected);
        string absolutePath = PathResolver.GetAbsolutePath(path, DirectoryNavigator.CurrentLocalPath);

        PathValidator.ValidateFileExists(absolutePath, path);

        string connectionPath = ConnectionManager.CurrentPath
                                ?? throw new InvalidOperationException("No connection path found");
        PathValidator.ValidatePathWithinConnection(connectionPath, absolutePath, path);

        if (string.IsNullOrWhiteSpace(newName))
            throw new ArgumentException("New name cannot be empty", nameof(newName));

        if (newName.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0)
            throw new ArgumentException($"Invalid characters in new name: {newName}");

        if (newName.Contains('/', StringComparison.Ordinal) || newName.Contains('\\', StringComparison.Ordinal) || newName.Contains(':', StringComparison.Ordinal))
            throw new ArgumentException($"New name cannot be a path. Only filename is allowed: {newName}");

        string? directory = Path.GetDirectoryName(absolutePath);
        if (string.IsNullOrEmpty(directory))
            throw new InvalidOperationException($"Cannot get directory from path: {path}");

        string newAbsolutePath = Path.Combine(directory, newName);

        PathValidator.ValidatePathWithinConnection(connectionPath, newAbsolutePath, newName);

        if (File.Exists(newAbsolutePath))
        {
            throw new IOException($"File with name '{newName}' already exists in directory");
        }

        string oldDirectory = Path.GetDirectoryName(absolutePath) ?? string.Empty;
        string newDirectory = Path.GetDirectoryName(newAbsolutePath) ?? string.Empty;

        if (!string.Equals(oldDirectory, newDirectory, StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException("Renaming should not change directory. Use 'file move' instead.");
        }

        File.Move(absolutePath, newAbsolutePath);
    }
}