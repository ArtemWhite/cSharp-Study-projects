using Itmo.ObjectOrientedProgramming.Lab4.Core.Models;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.Commands.FileCommands;

public class FileCopyCommand : ICommand
{
    private string SourcePath { get; }

    private string DestinationPath { get; }

    private IFileSystemFacade FileSystemFacade { get; }

    public FileCopyCommand(string sourcePath, string destinationPath, IFileSystemFacade fileSystemFacade)
    {
        SourcePath = sourcePath;
        DestinationPath = destinationPath;
        FileSystemFacade = fileSystemFacade;
    }

    public void Execute()
    {
        Console.WriteLine($"Start copying file {SourcePath} to {DestinationPath}");
        FileSystemFacade.CopyFile(SourcePath, DestinationPath);
    }
}