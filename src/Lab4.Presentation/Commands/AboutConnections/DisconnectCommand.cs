using Itmo.ObjectOrientedProgramming.Lab4.Core.Models;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.Commands.AboutConnections;

public class DisconnectCommand : ICommand
{
    private IFileSystemFacade FileSystem { get; }

    public DisconnectCommand(IFileSystemFacade fileConnectionManager)
    {
        FileSystem = fileConnectionManager;
    }

    public void Execute()
    {
        if (!FileSystem.IsConnected)
        {
            Console.WriteLine("Error: Not connected");
            return;
        }

        FileSystem.Disconnect();
        Console.WriteLine("Disconnected successfully");
    }
}