using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Commands.TreeCommands;
using Itmo.ObjectOrientedProgramming.Lab4.Tests.Helpers;
using Itmo.ObjectOrientedProgramming.Lab4.Tests.Mocks;
using Xunit;

namespace Itmo.ObjectOrientedProgramming.Lab4.Tests.TreeCommandTests;

public class TreeGotoCommandTests
{
    [Fact]
    public void Execute_WhenConnectedAndValidPath_CallsChangeDirectory()
    {
        using var consoleOutput = new ConsoleOutput();
        var mockFacade = new MockFileSystemFacade { IsConnected = true };
        var command = new TreeGotoCommand("/test/folder", mockFacade);

        command.Execute();

        Assert.Equal(1, mockFacade.ChangeDirectoryCalledCount);
        Assert.Equal("/test/folder", mockFacade.LastChangeDirectoryPath);

        string output = consoleOutput.GetOutput();
        Assert.Contains($"Moved to: {mockFacade.CurrentLocalPath}", output, StringComparison.Ordinal);
    }

    [Fact]
    public void Execute_WithRelativePath_ChangesDirectory()
    {
        using var consoleOutput = new ConsoleOutput();
        var mockFacade = new MockFileSystemFacade
        {
            IsConnected = true,
            CurrentLocalPath = "/current",
        };
        var command = new TreeGotoCommand("subfolder", mockFacade);

        command.Execute();

        Assert.Equal(1, mockFacade.ChangeDirectoryCalledCount);
        Assert.Equal("subfolder", mockFacade.LastChangeDirectoryPath);

        string output = consoleOutput.GetOutput();
        Assert.Contains($"Moved to: {mockFacade.CurrentLocalPath}", output, StringComparison.Ordinal);
    }
}