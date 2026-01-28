using Itmo.ObjectOrientedProgramming.Lab4.Core.Models;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.Commands.AboutConnections;

public class ConnectCommand : ICommand
{
    private string? Path { get; }

    private string? Mode { get; }

    private IFileSystemFacade ConnectionManager { get; }

    public ConnectCommand(string path, IFileSystemFacade connectionManager, string? mode = null)
    {
        Path = path;
        Mode = mode ?? "local";
        ConnectionManager = connectionManager ?? throw new ArgumentNullException(nameof(connectionManager));
    }

    public void Execute()
    {
        if (string.IsNullOrEmpty(Path))
        {
            Console.WriteLine("Error: Path is empty");
            return;
        }

        Console.WriteLine($"Connecting to {Path} with mode {Mode}");

        ConnectionManager.Connect(Path, Mode);

        Console.WriteLine($"Connecting succeed to {Path}");
    }
}