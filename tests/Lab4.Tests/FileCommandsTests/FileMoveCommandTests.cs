using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Commands.FileCommands;
using Itmo.ObjectOrientedProgramming.Lab4.Tests.Helpers;
using Itmo.ObjectOrientedProgramming.Lab4.Tests.Mocks;
using Xunit;

namespace Itmo.ObjectOrientedProgramming.Lab4.Tests.FileCommandsTests;

public class FileMoveCommandTests : IDisposable
{
    private MockFileSystemFacade? _mock;

    [Fact]
    public void Execute_WhenConnected_CallsMoveFileWithCorrectParameters()
    {
        using var consoleOutput = new ConsoleOutput();
        _mock = new MockFileSystemFacade { IsConnected = true };
        var command = new FileMoveCommand("source.txt", "destination.txt", _mock);

        command.Execute();

        Assert.Equal(1, _mock.MoveFileCalledCount);
        Assert.Equal("source.txt", _mock.LastMoveFileParams?.Source);
        Assert.Equal("destination.txt", _mock.LastMoveFileParams?.Dest);

        string output = consoleOutput.GetOutput();
        Assert.Contains("Moving source.txt to destination.txt", output, StringComparison.Ordinal);
        Assert.Contains("Moving completed", output, StringComparison.Ordinal);

        Dispose();
    }

    [Fact]
    public void Execute_MixedWithOtherCommands_DoesNotInterfere()
    {
        using var consoleOutput = new ConsoleOutput();
        _mock = new MockFileSystemFacade { IsConnected = true };

        var copyCommand = new FileCopyCommand("source.txt", "copy.txt", _mock);
        var moveCommand = new FileMoveCommand("old.txt", "new.txt", _mock);
        var deleteCommand = new FileDeleteCommand("temp.txt", _mock);

        copyCommand.Execute();
        moveCommand.Execute();
        deleteCommand.Execute();

        Assert.Equal(1, _mock.CopyFileCalledCount);
        Assert.Equal(1, _mock.MoveFileCalledCount);
        Assert.Equal(1, _mock.DeleteFileCalledCount);

        Assert.Equal("old.txt", _mock.LastMoveFileParams?.Source);
        Assert.Equal("new.txt", _mock.LastMoveFileParams?.Dest);

        Dispose();
    }

    public void Dispose()
    {
        _mock = null;
    }
}