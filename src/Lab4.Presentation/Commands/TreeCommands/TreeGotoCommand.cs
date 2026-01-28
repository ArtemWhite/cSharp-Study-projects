using Itmo.ObjectOrientedProgramming.Lab4.Core.Models;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.Commands.TreeCommands;

public class TreeGotoCommand : ICommand
{
    private string Path { get; }

    private IFileSystemFacade Navigator { get; }

    public TreeGotoCommand(string path, IFileSystemFacade navigator)
    {
        Path = path ?? throw new ArgumentNullException(nameof(path));
        Navigator = navigator ?? throw new ArgumentNullException(nameof(navigator));
    }

    public void Execute()
    {
        Navigator.ChangeDirectory(Path);
        Console.WriteLine($"Moved to: {Navigator.CurrentLocalPath}");
    }
}