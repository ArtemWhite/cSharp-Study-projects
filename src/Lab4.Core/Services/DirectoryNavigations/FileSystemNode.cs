using FileSystemInfo = Itmo.ObjectOrientedProgramming.Lab4.Core.Models.FileSystemInfo;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Services.DirectoryNavigations;

public class FileSystemNode
{
    public Func<IEnumerable<FileSystemNode>>? ChildrenLoader { get; set; }

    public IEnumerable<FileSystemNode>? LoadedChildren { get; private set; }

    public bool IsChildrenLoaded { get; set; }

    public FileSystemInfo? Info { get; }

    public string? Name => Info?.Name;

    public string? FullPath => Info?.FullPath;

    public bool IsDirectory => Info?.IsDirectory == true;

    public long? Size => Info?.Size;

    public DateTime? CreationTime => Info?.CreationTime;

    public DateTime? LastModified => Info?.LastModified;

    public IEnumerable<FileSystemNode> Children
    {
        get
        {
            if (!IsDirectory)
                return Enumerable.Empty<FileSystemNode>();

            if (!IsChildrenLoaded && ChildrenLoader != null)
            {
                LoadedChildren = ChildrenLoader();
                IsChildrenLoaded = true;
            }

            return LoadedChildren ?? [];
        }
    }

    public FileSystemNode(FileSystemInfo? info, Func<IEnumerable<FileSystemNode>>? childrenLoader = null)
    {
        Info = info ?? throw new ArgumentNullException(nameof(info));
        ChildrenLoader = childrenLoader;
    }

    public static FileSystemNode CreateFile(
        string name,
        string fullPath,
        long size,
        DateTime creationTime,
        DateTime lastModified)
    {
        var info = new FileSystemInfo(
            name: name,
            fullPath: fullPath,
            size: size,
            isDirectory: false,
            creationTime: creationTime,
            lastModified: lastModified);

        return new FileSystemNode(info);
    }

    public static FileSystemNode CreateDirectory(
        string name,
        string fullPath,
        DateTime creationTime,
        DateTime lastModified)
    {
        var info = new FileSystemInfo(
            name: name,
            fullPath: fullPath,
            size: 0,
            isDirectory: true,
            creationTime: creationTime,
            lastModified: lastModified);

        return new FileSystemNode(info);
    }

    public void SetChildrenLoader(Func<IEnumerable<FileSystemNode>>? loader)
    {
        if (!IsDirectory)
            throw new InvalidOperationException("Cannot set children loader when it is not a directory.");

        ChildrenLoader = loader;
    }

    public override string ToString()
    {
        return $"{Name} ({(IsDirectory ? "DIR" : "FILE")}, {Size} bytes)";
    }
}