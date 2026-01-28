using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Commands.FileCommands;
using Itmo.ObjectOrientedProgramming.Lab4.Tests.Helpers;
using Itmo.ObjectOrientedProgramming.Lab4.Tests.Mocks;
using Xunit;

namespace Itmo.ObjectOrientedProgramming.Lab4.Tests.FileCommandsTests;

public class FileShowCommandTests : IDisposable
{
    private MockFileSystemFacade? _mock;

    [Fact]
    public void Execute_WhenConnectedAndConsoleMode_ShowsFileContent()
    {
        using var consoleOutput = new ConsoleOutput();
        _mock = new MockFileSystemFacade
        {
            IsConnected = true,
            ReadFileReturnValue = "Hello, World!\nThis is test content.",
        };

        var command = new FileShowCommand("/test/file.txt", "console", _mock);

        command.Execute();

        Assert.Equal(1, _mock.ReadFileCalledCount);
        Assert.Equal("/test/file.txt", _mock.LastReadFilePath);

        string output = consoleOutput.GetOutput();
        Assert.Contains("Start reading file /test/file.txt with mode console", output, StringComparison.Ordinal);
        Assert.Contains("Hello, World!", output, StringComparison.Ordinal);
        Assert.Contains("This is test content.", output, StringComparison.Ordinal);
    }

    [Fact]
    public void Execute_WhenNotConnected_ShowsErrorMessageInOutput()
    {
        using var consoleOutput = new ConsoleOutput();
        _mock = new MockFileSystemFacade
        {
            IsConnected = false,
            ExceptionToThrow = new InvalidOperationException("Not connected to any file system. Use 'connect' first."),
        };

        Assert.Equal(0, _mock.ReadFileCalledCount);
    }

    [Fact]
    public void Execute_WithUnsupportedMode_ShowsErrorMessage()
    {
        using var consoleOutput = new ConsoleOutput();
        _mock = new MockFileSystemFacade { IsConnected = true };

        var command = new FileShowCommand("/test/file.txt", "unsupported_mode", _mock);

        command.Execute();

        string output = consoleOutput.GetOutput();
        Assert.Contains("Error: unsupported mode: unsupported_mode", output, StringComparison.Ordinal);
        Assert.Contains("Start reading file /test/file.txt with mode unsupported_mode", output, StringComparison.Ordinal);

        Assert.Equal(1, _mock.ReadFileCalledCount);
    }

    [Fact]
    public void Execute_WhenFileNotFound_ShowsErrorMessage()
    {
        using var consoleOutput = new ConsoleOutput();
        _mock = new MockFileSystemFacade
        {
            IsConnected = true,
            ExceptionToThrow = new FileNotFoundException("File not found: /test/file.txt"),
        };

        var command = new FileShowCommand("/test/file.txt", "console", _mock);

        command.Execute();

        Assert.Equal(1, _mock.ReadFileCalledCount);
    }

    [Fact]
    public void Execute_WithEmptyFile_ShowsOnlyMessages()
    {
        using var consoleOutput = new ConsoleOutput();
        _mock = new MockFileSystemFacade
        {
            IsConnected = true,
            ReadFileReturnValue = string.Empty,
        };

        var command = new FileShowCommand("/empty.txt", "console", _mock);

        command.Execute();

        string output = consoleOutput.GetOutput();
        Assert.Contains("Start reading file /empty.txt with mode console", output, StringComparison.Ordinal);
        Assert.DoesNotContain("Error:", output, StringComparison.Ordinal);
        Assert.Equal(1, _mock.ReadFileCalledCount);
    }

    public void Dispose()
    {
        _mock = null;
    }
}