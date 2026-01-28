using Itmo.ObjectOrientedProgramming.Lab4.Core.Models;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.Commands.FileCommands;

public class FileRenameCommand : ICommand
{
    private string Name { get; }

    private string Path { get; }

    private IFileSystemFacade FileSystemFacade { get; }

    public FileRenameCommand(string name, string path, IFileSystemFacade fileSystemFacade)
    {
        Name = name;
        Path = path;
        FileSystemFacade = fileSystemFacade;
    }

    public void Execute()
    {
        Console.WriteLine($"Start rename file in {Path} on {Name}");
        FileSystemFacade.RenameFile(Path, Name);
        Console.WriteLine("Rename completed");
    }
}