using Itmo.ObjectOrientedProgramming.Lab4.Core.Models;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.Commands.FileCommands;

public class FileShowCommand : ICommand
{
    private string Path { get; }

    private string Mode { get; }

    private IFileSystemFacade FileSystemFacade { get; }

    public FileShowCommand(string path, string mode, IFileSystemFacade fileSystemFacade)
    {
        Path = path;
        Mode = mode;
        FileSystemFacade = fileSystemFacade;
    }

    public void Execute()
    {
        if (Mode != "console")
        {
            Console.WriteLine($"Error: unsupported mode: {Mode}");
        }

        Console.WriteLine($"Start reading file {Path} with mode {Mode}");

        try
        {
            string output = FileSystemFacade.ReadFile(Path);
            Console.WriteLine(output);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}