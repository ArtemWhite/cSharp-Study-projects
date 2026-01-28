using Itmo.ObjectOrientedProgramming.Lab4.Core.Services.DirectoryNavigations;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Models;

public interface IFileSystemFacade
{
    bool IsConnected { get; }

    string? CurrentPath { get; }

    string CurrentLocalPath { get; }

    void Connect(string absolutePath, string? mode = "local");

    void Disconnect();

    void ChangeDirectory(string path);

    FileSystemNode GetTree(int depth);

    string ReadFile(string path);

    void CopyFile(string source, string destination);

    void MoveFile(string source, string destination);

    void DeleteFile(string path);

    void RenameFile(string path, string newName);
}