using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Commands.FileCommands;
using Itmo.ObjectOrientedProgramming.Lab4.Tests.Helpers;
using Itmo.ObjectOrientedProgramming.Lab4.Tests.Mocks;
using Xunit;

namespace Itmo.ObjectOrientedProgramming.Lab4.Tests.FileCommandsTests;

public class FileDeleteCommandTests : IDisposable
{
    private MockFileSystemFacade? _mock;

    [Fact]
    public void Execute_WhenConnected_CallsDeleteFileWithCorrectPath()
    {
        using var consoleOutput = new ConsoleOutput();
        _mock = new MockFileSystemFacade { IsConnected = true };
        var command = new FileDeleteCommand("file.txt", _mock);

        command.Execute();

        Assert.Equal(1, _mock.DeleteFileCalledCount);
        Assert.Equal("file.txt", _mock.LastDeleteFilePath);

        string output = consoleOutput.GetOutput();
        Assert.Contains("Delete file file.txt", output, StringComparison.Ordinal);
        Assert.Contains("Deleted file file.txt completed!!!!", output, StringComparison.Ordinal);

        Dispose();
    }

    [Theory]
    [InlineData("document.pdf")]
    [InlineData("folder/file.txt")]
    [InlineData("C:/Users/Admin/docs/report.docx")]
    [InlineData("../parent/file.txt")]
    [InlineData("./current/file.txt")]
    public void Execute_WithDifferentPaths_CallsDeleteFileWithCorrectPath(string path)
    {
        using var consoleOutput = new ConsoleOutput();
        _mock = new MockFileSystemFacade { IsConnected = true };
        var command = new FileDeleteCommand(path, _mock);

        command.Execute();

        Assert.Equal(1, _mock.DeleteFileCalledCount);
        Assert.Equal(path, _mock.LastDeleteFilePath);

        string output = consoleOutput.GetOutput();
        Assert.Contains($"Delete file {path}", output, StringComparison.Ordinal);
        Assert.Contains($"Deleted file {path} completed!!!!", output, StringComparison.Ordinal);

        Dispose();
    }

    [Fact]
    public void Execute_WhenNotConnected_StillCallsDeleteFile()
    {
        using var consoleOutput = new ConsoleOutput();
        _mock = new MockFileSystemFacade { IsConnected = false };
        var command = new FileDeleteCommand("file.txt", _mock);

        command.Execute();

        Assert.Equal(1, _mock.DeleteFileCalledCount);
        Assert.Equal("file.txt", _mock.LastDeleteFilePath);

        Dispose();
    }

    [Fact]
    public void Execute_MultipleTimes_TracksAllCalls()
    {
        using var consoleOutput = new ConsoleOutput();
        _mock = new MockFileSystemFacade { IsConnected = true };

        var command1 = new FileDeleteCommand("file1.txt", _mock);
        var command2 = new FileDeleteCommand("file2.txt", _mock);
        var command3 = new FileDeleteCommand("file3.txt", _mock);

        command1.Execute();
        command2.Execute();
        command3.Execute();

        Assert.Equal(3, _mock.DeleteFileCalledCount);
        Assert.Equal("file3.txt", _mock.LastDeleteFilePath);

        Dispose();
    }

    public void Dispose()
    {
        _mock = null;
    }
}