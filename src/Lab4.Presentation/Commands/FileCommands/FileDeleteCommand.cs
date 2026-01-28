using Itmo.ObjectOrientedProgramming.Lab4.Core.Models;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.Commands.FileCommands;

public class FileDeleteCommand : ICommand
{
    private string Path { get; }

    private IFileSystemFacade FileSystemFacade { get; }

    public FileDeleteCommand(string path, IFileSystemFacade fileSystemFacade)
    {
        Path = path;
        FileSystemFacade = fileSystemFacade;
    }

    public void Execute()
    {
        Console.WriteLine($"Delete file {Path}");
        FileSystemFacade.DeleteFile(Path);
        Console.WriteLine($"Deleted file {Path} completed!!!!");
    }
}