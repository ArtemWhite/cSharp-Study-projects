namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Services.DirectoryNavigations;

public interface IDirectoryNavigator
{
    string CurrentLocalPath { get; }

    void ChangeDirectory(string path);

    FileSystemNode GetTree(int depth);
}