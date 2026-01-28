using Itmo.ObjectOrientedProgramming.Lab4.Core.Models;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Services.ConnectionServices;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Services.DirectoryNavigations;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Services.FileOperations;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Commands;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parser;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation;

public class Program
{
    public static void Main()
    {
        var connectionManager = new ConnectionManager();
        var directoryNavigation = new DirectoryNavigation(connectionManager);
        var fileOperation = new FileOperation(connectionManager, directoryNavigation);

        IFileSystemFacade fileSystem = new FileSystem(
            connectionManager,
            directoryNavigation,
            fileOperation);

        var commandParser = new CommandParser(fileSystem);

        Console.WriteLine("FS is ready. Type 'exit' to exit.");

        while (true)
        {
            Console.WriteLine("|:>");
            string input = Console.ReadLine() ?? throw new Exception("Type smth!");

            if (string.IsNullOrEmpty(input) || input == "exit")
                break;
            try
            {
                ICommand? command = commandParser.Parse(input);

                command?.Execute();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        Console.WriteLine("Program is killed...");
    }
}