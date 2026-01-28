using Itmo.ObjectOrientedProgramming.Lab4.Core.Services.ConnectionServices;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Services.DirectoryNavigations;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Services.FileOperations;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Models;

public class FileSystem : IFileSystemFacade
{
    private IConnectionManager ConnectionManager { get; }

    private IDirectoryNavigator DirectoryNavigator { get; }

    private IFileOperations FileOperations { get; }

    public FileSystem(
        IConnectionManager connectionManager,
        IDirectoryNavigator directoryNavigator,
        IFileOperations fileOperations)
    {
        ConnectionManager = connectionManager ?? throw new ArgumentNullException(nameof(connectionManager));
        DirectoryNavigator = directoryNavigator ?? throw new ArgumentNullException(nameof(directoryNavigator));
        FileOperations = fileOperations ?? throw new ArgumentNullException(nameof(fileOperations));
    }

    public bool IsConnected => ConnectionManager.IsConnected;

    public string? CurrentPath => ConnectionManager.CurrentPath;

    public void Connect(string absolutePath, string? mode = "local")
    {
        ConnectionManager.Connect(absolutePath, mode);
    }

    public void Disconnect()
    {
        ConnectionManager.Disconnect();
    }

    public string CurrentLocalPath => DirectoryNavigator.CurrentLocalPath;

    public void ChangeDirectory(string path)
    {
        DirectoryNavigator.ChangeDirectory(path);
    }

    public FileSystemNode GetTree(int depth)
    {
        return DirectoryNavigator.GetTree(depth);
    }

    public string ReadFile(string path)
    {
        return FileOperations.ReadFile(path);
    }

    public void CopyFile(string source, string destination)
    {
        FileOperations.CopyFile(source, destination);
    }

    public void MoveFile(string source, string destination)
    {
        FileOperations.MoveFile(source, destination);
    }

    public void DeleteFile(string path)
    {
        FileOperations.DeleteFile(path);
    }

    public void RenameFile(string path, string newName)
    {
        FileOperations.RenameFile(path, newName);
    }
}