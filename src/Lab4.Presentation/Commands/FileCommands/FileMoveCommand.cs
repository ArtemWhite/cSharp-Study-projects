using Itmo.ObjectOrientedProgramming.Lab4.Core.Models;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.Commands.FileCommands;

public class FileMoveCommand : ICommand
{
    private string Source { get; }

    private string Destination { get; }

    private IFileSystemFacade FileSystemFacade { get; }

    public FileMoveCommand(string source, string destination, IFileSystemFacade fileSystemFacade)
    {
        Source = source;
        Destination = destination;
        FileSystemFacade = fileSystemFacade;
    }

    public void Execute()
    {
        Console.WriteLine($"Moving {Source} to {Destination}");
        FileSystemFacade.MoveFile(Source, Destination);
        Console.WriteLine($"Moving completed");
    }
}