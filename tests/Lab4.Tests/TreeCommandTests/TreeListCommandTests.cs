using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Commands.TreeCommands;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Services.OutPutModels;
using Itmo.ObjectOrientedProgramming.Lab4.Tests.Helpers;
using Itmo.ObjectOrientedProgramming.Lab4.Tests.Mocks;
using Xunit;

namespace Itmo.ObjectOrientedProgramming.Lab4.Tests.TreeCommandTests;

public class TreeListCommandTests : IDisposable
{
    private MockFileSystemFacade? _mock;

    [Fact]
    public void Execute_WhenConnectedAndValidDepth_CallsGetTree()
    {
        using var consoleOutput = new ConsoleOutput();
        _mock = new MockFileSystemFacade { IsConnected = true };
        var renderer = new TreeRenderer();
        var command = new TreeListCommand(2, _mock, renderer);

        command.Execute();

        Assert.Equal(1, _mock.GetTreeCalledCount);
        Assert.Equal(2, _mock.LastGetTreeDepth);

        Dispose();
    }

    [Fact]
    public void Execute_WithDepthOne_RendersTree()
    {
        using var consoleOutput = new ConsoleOutput();
        _mock = new MockFileSystemFacade
        {
            IsConnected = true,
        };
        var renderer = new TreeRenderer();
        var command = new TreeListCommand(1, _mock, renderer);

        command.Execute();

        Assert.Equal(1, _mock.GetTreeCalledCount);
        Assert.Equal(1, _mock.LastGetTreeDepth);

        string output = consoleOutput.GetOutput();
        Assert.Contains("📁", output, StringComparison.Ordinal);

        Dispose();
    }

    public void Dispose()
    {
        _mock = null;
    }
}