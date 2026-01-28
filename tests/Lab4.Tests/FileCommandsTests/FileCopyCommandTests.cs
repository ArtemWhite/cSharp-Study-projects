using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Commands.FileCommands;
using Itmo.ObjectOrientedProgramming.Lab4.Tests.Helpers;
using Itmo.ObjectOrientedProgramming.Lab4.Tests.Mocks;
using Xunit;

namespace Itmo.ObjectOrientedProgramming.Lab4.Tests.FileCommandsTests;

public class FileCopyCommandTests : IDisposable
{
    private MockFileSystemFacade? _mock;

    [Fact]
    public void Execute_WhenConnected_CallsCopyFileWithCorrectParameters()
    {
        using var consoleOutput = new ConsoleOutput();
        _mock = new MockFileSystemFacade { IsConnected = true };
        var command = new FileCopyCommand("source.txt", "destination.txt", _mock);

        command.Execute();

        Assert.Equal(1, _mock.CopyFileCalledCount);
        Assert.Equal("source.txt", _mock.LastCopyFileParams?.Source);
        Assert.Equal("destination.txt", _mock.LastCopyFileParams?.Dest);

        Dispose();
    }

    [Fact]
    public void Execute_ShowsCorrectConsoleMessage()
    {
        using var consoleOutput = new ConsoleOutput();
        _mock = new MockFileSystemFacade { IsConnected = true };
        var command = new FileCopyCommand("file.txt", "backup.txt", _mock);

        command.Execute();

        string output = consoleOutput.GetOutput();
        Assert.Contains("Start copying file file.txt to backup.txt", output, StringComparison.Ordinal);

        Dispose();
    }

    [Fact]
    public void Execute_WhenNotConnected_StillCallsCopyFile()
    {
        using var consoleOutput = new ConsoleOutput();
        _mock = new MockFileSystemFacade { IsConnected = false };
        var command = new FileCopyCommand("src.txt", "dest.txt", _mock);

        command.Execute();

        Assert.Equal(1, _mock.CopyFileCalledCount);

        Dispose();
    }

    public void Dispose()
    {
        _mock = null;
    }
}