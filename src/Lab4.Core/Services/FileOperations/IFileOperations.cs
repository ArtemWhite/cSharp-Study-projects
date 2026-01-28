namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Services.FileOperations;

public interface IFileOperations
{
    string ReadFile(string path);

    void CopyFile(string source, string destination);

    void MoveFile(string source, string destination);

    void DeleteFile(string path);

    void RenameFile(string path, string newName);
}