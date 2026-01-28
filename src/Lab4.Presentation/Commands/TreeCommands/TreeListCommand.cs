using Itmo.ObjectOrientedProgramming.Lab4.Core.Models;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Services.DirectoryNavigations;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Services.OutPutModels;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.Commands.TreeCommands;

public class TreeListCommand : ICommand
{
    private int Depth { get; }

    private IFileSystemFacade Navigator { get; }

    private TreeRenderer Renderer { get; }

    public TreeListCommand(int depth, IFileSystemFacade navigator, TreeRenderer renderer)
    {
        Depth = depth;
        Navigator = navigator;
        Renderer = renderer;
    }

    public void Execute()
    {
        FileSystemNode tree = Navigator.GetTree(Depth);
        string output = Renderer.RenderTree(tree, Depth);
        Console.WriteLine(output);
    }
}