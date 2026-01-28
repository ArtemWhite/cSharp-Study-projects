namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Models;

public class FileSystemInfo
{
    public string Name { get; }

    public string FullPath { get; }

    public bool IsDirectory { get; }

    public long Size { get; }

    public DateTime CreationTime { get; }

    public DateTime LastModified { get; }

    public FileSystemInfo(
        string name,
        string fullPath,
        long size,
        bool isDirectory,
        DateTime creationTime,
        DateTime lastModified)
    {
        Name = name;
        FullPath = fullPath;
        IsDirectory = isDirectory;
        Size = size;
        CreationTime = creationTime;
        LastModified = lastModified;
    }
}