using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Commands.AboutConnections;
using Itmo.ObjectOrientedProgramming.Lab4.Tests.Helpers;
using Itmo.ObjectOrientedProgramming.Lab4.Tests.Mocks;
using Xunit;

namespace Itmo.ObjectOrientedProgramming.Lab4.Tests.StateOfConnections;

public class ConnectCommandTests : IDisposable
{
    private MockFileSystemFacade? _mock;

    [Fact]
    public void Execute_WhenValidPath_CallsFacadeConnect()
    {
        _mock = new MockFileSystemFacade();
        var command = new ConnectCommand("C:/test", _mock, "local");

        command.Execute();

        Assert.Equal(1, _mock.ConnectCalledCount);
        Assert.Equal("C:/test", _mock.LastConnectPath);
        Assert.Equal("local", _mock.LastConnectMode);
        Assert.True(_mock.IsConnected);

        Dispose();
    }

    [Fact]
    public void Execute_WhenEmptyPath_ShowsError()
    {
        using var consoleOutput = new ConsoleOutput();
        _mock = new MockFileSystemFacade();
        var command = new ConnectCommand(string.Empty, _mock, "local");

        command.Execute();

        string output = consoleOutput.GetOutput();

        Assert.Contains("Error: Path is empty", output, StringComparison.Ordinal);

        Assert.Equal(0, _mock.ConnectCalledCount);
        Assert.False(_mock.IsConnected);

        Dispose();
    }

    [Fact]
    public void Execute_WhenValidPath_CallsConnect()
    {
        using var consoleOutput = new ConsoleOutput();
        _mock = new MockFileSystemFacade();
        var command = new ConnectCommand("C:/test", _mock, "local");

        command.Execute();

        string output = consoleOutput.GetOutput();

        Assert.Contains("Connecting to C:/test with mode local", output, StringComparison.Ordinal);
        Assert.Equal(1, _mock.ConnectCalledCount);
        Assert.Equal("C:/test", _mock.LastConnectPath);
        Assert.Equal("local", _mock.LastConnectMode);
        Assert.True(_mock.IsConnected);

        Dispose();
    }

    public void Dispose()
    {
        _mock = null;
    }
}