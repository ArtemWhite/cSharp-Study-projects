using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Commands.FileCommands;
using Itmo.ObjectOrientedProgramming.Lab4.Tests.Helpers;
using Itmo.ObjectOrientedProgramming.Lab4.Tests.Mocks;
using Xunit;

namespace Itmo.ObjectOrientedProgramming.Lab4.Tests.FileCommandsTests;

public class FileRenameCommandTests : IDisposable
{
    private MockFileSystemFacade? _mock;

    [Fact]
    public void Execute_WhenConnectedAndValidParameters_CallsRenameFile()
    {
        using var consoleOutput = new ConsoleOutput();
        _mock = new MockFileSystemFacade { IsConnected = true };
        var command = new FileRenameCommand("newName.txt", "oldName.txt", _mock);

        command.Execute();

        Assert.Equal(1, _mock.RenameFileCalledCount);
        Assert.Equal("oldName.txt", _mock.LastRenameFileParams?.Path);
        Assert.Equal("newName.txt", _mock.LastRenameFileParams?.Name);

        string output = consoleOutput.GetOutput();
        Assert.Contains("Start rename file in oldName.txt on newName.txt", output, StringComparison.Ordinal);
        Assert.Contains("Rename completed", output, StringComparison.Ordinal);
    }

    [Fact]
    public void Execute_WithEmptyFileName_ShouldHandleCorrectly()
    {
        using var consoleOutput = new ConsoleOutput();
        _mock = new MockFileSystemFacade { IsConnected = true };

        var command = new FileRenameCommand(string.Empty, "oldName.txt", _mock);

        try
        {
            command.Execute();

            Assert.Equal(1, _mock.RenameFileCalledCount);
        }
        catch (ArgumentException ex)
        {
            Assert.Contains("cannot be empty", ex.Message, StringComparison.Ordinal);
        }
    }

    [Fact]
    public void Execute_WithSpecialCharactersInName_ShouldWork()
    {
        using var consoleOutput = new ConsoleOutput();
        _mock = new MockFileSystemFacade { IsConnected = true };

        var command = new FileRenameCommand(
            "new file name (v2).txt",
            "old file.txt",
            _mock);

        command.Execute();

        Assert.Equal(1, _mock.RenameFileCalledCount);
        Assert.Equal("old file.txt", _mock.LastRenameFileParams?.Path);
        Assert.Equal("new file name (v2).txt", _mock.LastRenameFileParams?.Name);

        string output = consoleOutput.GetOutput();
        Assert.Contains("Start rename file in old file.txt on new file name (v2).txt", output, StringComparison.Ordinal);
        Assert.Contains("Rename completed", output, StringComparison.Ordinal);
    }

    public void Dispose()
    {
        _mock = null;
    }
}