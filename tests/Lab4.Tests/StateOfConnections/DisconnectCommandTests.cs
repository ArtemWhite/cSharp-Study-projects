using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Commands.AboutConnections;
using Itmo.ObjectOrientedProgramming.Lab4.Tests.Helpers;
using Itmo.ObjectOrientedProgramming.Lab4.Tests.Mocks;
using Xunit;

namespace Itmo.ObjectOrientedProgramming.Lab4.Tests.StateOfConnections;

public class DisconnectCommandTests
{
    [Fact]
    public void Execute_WhenConnected_CallsFacadeDisconnect()
    {
        var mockFacade = new MockFileSystemFacade
        {
            IsConnected = true,
            CurrentPath = "C:/test",
        };
        var command = new DisconnectCommand(mockFacade);

        command.Execute();

        Assert.Equal(1, mockFacade.DisconnectCalledCount);
        Assert.False(mockFacade.IsConnected);
        Assert.Null(mockFacade.CurrentPath);
    }

    [Fact]
    public void Execute_WhenNotConnected_ShowsError()
    {
        using var consoleOutput = new ConsoleOutput();
        var mockFacade = new MockFileSystemFacade
        {
            IsConnected = false,
        };
        var command = new DisconnectCommand(mockFacade);

        command.Execute();

        Assert.Equal(0, mockFacade.DisconnectCalledCount);
    }
}