using Itmo.ObjectOrientedProgramming.Lab4.Core.Models;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Services.DirectoryNavigations;

namespace Itmo.ObjectOrientedProgramming.Lab4.Tests.Mocks;

public class MockFileSystemFacade : IFileSystemFacade
{
    public bool IsConnected { get; set; }

    public string? CurrentPath { get; set; }

    public string CurrentLocalPath { get; set; } = "/";

    public int ConnectCalledCount { get; private set; }

    public int DisconnectCalledCount { get; private set; }

    public int ChangeDirectoryCalledCount { get; private set; }

    public int ReadFileCalledCount { get; private set; }

    public int CopyFileCalledCount { get; private set; }

    public int MoveFileCalledCount { get; private set; }

    public int DeleteFileCalledCount { get; private set; }

    public int RenameFileCalledCount { get; private set; }

    public int GetTreeCalledCount { get; private set; }

    public string? LastConnectPath { get; private set; }

    public string? LastConnectMode { get; private set; }

    public string? LastChangeDirectoryPath { get; private set; }

    public string? LastReadFilePath { get; private set; }

    public (string Source, string Dest)? LastCopyFileParams { get; private set; }

    public (string Source, string Dest)? LastMoveFileParams { get; private set; }

    public string? LastDeleteFilePath { get; private set; }

    public (string Path, string Name)? LastRenameFileParams { get; private set; }

    public int LastGetTreeDepth { get; private set; }

    public bool ShouldThrowExceptionOnConnect { get; set; }

    public bool ShouldThrowExceptionOnDisconnect { get; set; }

    public Exception? ExceptionToThrow { get; set; }

    public string? ReadFileReturnValue { get; set; } = "Test file content";

    public FileSystemNode? GetTreeReturnValue { get; set; }

    public void Connect(string absolutePath, string? mode = "local")
    {
        ConnectCalledCount++;
        LastConnectPath = absolutePath;
        LastConnectMode = mode;

        if (ShouldThrowExceptionOnConnect)
            throw ExceptionToThrow ?? new InvalidOperationException("Test exception");

        IsConnected = true;
        CurrentPath = absolutePath;
        CurrentLocalPath = "/";
    }

    public void Disconnect()
    {
        DisconnectCalledCount++;

        if (ShouldThrowExceptionOnDisconnect)
            throw ExceptionToThrow ?? new InvalidOperationException("Test exception");

        IsConnected = false;
        CurrentPath = null;
        CurrentLocalPath = "/";
    }

    public void ChangeDirectory(string path)
    {
        ChangeDirectoryCalledCount++;
        LastChangeDirectoryPath = path;
        CurrentLocalPath = path;
    }

    public FileSystemNode GetTree(int depth)
    {
        GetTreeCalledCount++;
        LastGetTreeDepth = depth;

        return GetTreeReturnValue ?? FileSystemNode.CreateDirectory(
            "test",
            CurrentLocalPath,
            DateTime.Now,
            DateTime.Now);
    }

    public string ReadFile(string path)
    {
        ReadFileCalledCount++;
        LastReadFilePath = path;
        return ReadFileReturnValue ?? "Test content";
    }

    public void CopyFile(string source, string destination)
    {
        CopyFileCalledCount++;
        LastCopyFileParams = (source, destination);
    }

    public void MoveFile(string source, string destination)
    {
        MoveFileCalledCount++;
        LastMoveFileParams = (source, destination);
    }

    public void DeleteFile(string path)
    {
        DeleteFileCalledCount++;
        LastDeleteFilePath = path;
    }

    public void RenameFile(string path, string newName)
    {
        RenameFileCalledCount++;
        LastRenameFileParams = (path, newName);
    }
}