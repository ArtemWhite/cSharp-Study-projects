namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Services.DirectoryNavigations.ServicesForDirectoryNovigation;

public class TreeBuilder
{
    private string ConnectionPath { get; }

    public TreeBuilder(string connectionPath)
    {
        ConnectionPath = connectionPath ?? throw new ArgumentNullException(nameof(connectionPath));
    }

    public FileSystemNode BuildTree(string localPath, int depth)
    {
        string absolutePath = PathResolver.GetAbsolutePath(ConnectionPath, localPath);
        return BuildDirectoryNode(absolutePath, depth, 0);
    }

    private FileSystemNode BuildDirectoryNode(string absolutePath, int depth, int currentDepth)
    {
        var dirInfo = new DirectoryInfo(absolutePath);

        var node = FileSystemNode.CreateDirectory(
            name: dirInfo.Name,
            fullPath: PathResolver.GetLocalPath(ConnectionPath, absolutePath),
            creationTime: dirInfo.CreationTime,
            lastModified: dirInfo.LastWriteTime);

        if (currentDepth < depth - 1)
        {
            node.SetChildrenLoader(() => LoadChildren(absolutePath, depth, currentDepth + 1));
        }

        return node;
    }

    private List<FileSystemNode> LoadChildren(string parentAbsolutePath, int depth, int nextDepth)
    {
        var children = new List<FileSystemNode>();

        try
        {
            foreach (string dirPath in Directory.GetDirectories(parentAbsolutePath).OrderBy(d => d))
            {
                children.Add(BuildDirectoryNode(dirPath, depth, nextDepth));
            }

            foreach (string filePath in Directory.GetFiles(parentAbsolutePath).OrderBy(f => f))
            {
                var fileInfo = new FileInfo(filePath);
                children.Add(FileSystemNode.CreateFile(
                    name: fileInfo.Name,
                    fullPath: PathResolver.GetLocalPath(ConnectionPath, filePath),
                    size: fileInfo.Length,
                    creationTime: fileInfo.CreationTime,
                    lastModified: fileInfo.LastWriteTime));
            }
        }
        catch (UnauthorizedAccessException)
        {
        }

        return children;
    }
}