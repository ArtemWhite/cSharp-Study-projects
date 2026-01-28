using Itmo.ObjectOrientedProgramming.Lab4.Core.Services.ConnectionServices;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Services.DirectoryNavigations.ServicesForDirectoryNovigation;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Services.DirectoryNavigations;

public class DirectoryNavigation : IDirectoryNavigator
{
    private IConnectionManager ConnectionManager { get; }

    private string CurrentLocalPath1 { get; set; } = "/";

    public DirectoryNavigation(IConnectionManager connectionManager)
    {
        ConnectionManager = connectionManager ?? throw new ArgumentNullException(nameof(connectionManager));
    }

    public string CurrentLocalPath => CurrentLocalPath1;

    public string ConnectionPath
    {
        get
        {
            ValidateConnected();
            return ConnectionManager.CurrentPath ?? throw new InvalidOperationException();
        }
    }

    public void ChangeDirectory(string path)
    {
        ValidateConnected();

        string newLocalPath = PathResolver.Combine(CurrentLocalPath1, path ?? "/");

        PathValidator.ValidateLocalPathWithinBounds(newLocalPath);

        string absolutePath =
            PathResolver.GetAbsolutePath(
                ConnectionManager.CurrentPath ?? throw new InvalidOperationException(),
                newLocalPath);
        PathValidator.ValidateDirectoryExists(absolutePath, newLocalPath);
        PathValidator.ValidatePathWithinConnection(ConnectionManager.CurrentPath, absolutePath, newLocalPath);

        CurrentLocalPath1 = newLocalPath;
    }

    public FileSystemNode GetTree(int depth)
    {
        ValidateConnected();
        PathValidator.ValidateDepth(depth);

        var treeBuilder = new TreeBuilder(ConnectionManager.CurrentPath ?? throw new InvalidOperationException());
        return treeBuilder.BuildTree(CurrentLocalPath1, depth);
    }

    private void ValidateConnected()
    {
        PathValidator.ValidateConnection(ConnectionManager.IsConnected);
    }
}