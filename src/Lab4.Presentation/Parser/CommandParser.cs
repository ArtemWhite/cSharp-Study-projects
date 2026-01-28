using Itmo.ObjectOrientedProgramming.Lab4.Core.Models;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Commands;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Commands.AboutConnections;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Commands.FileCommands;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Commands.TreeCommands;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Services;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Services.OutPutModels;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parser;

public class CommandParser
{
    private IFileSystemFacade FileSystemFacade { get; }

    public CommandParser(IFileSystemFacade fileSystemFacade)
    {
        FileSystemFacade = fileSystemFacade;
    }

    public ICommand Parse(string input)
    {
        string[] parts = ArgumentParser.SplitArguments(input);

        if (parts.Length == 0)
            throw new ArgumentException("Empty command");

        string firstWord = parts[0].ToLowerInvariant();

        string fullCommand = parts.Length > 1
            ? $"{firstWord} {parts[1].ToLowerInvariant()}"
            : firstWord;

        return CreateCommand(fullCommand, parts);
    }

    protected virtual ICommand CreateCommand(string commandType, string[] parts)
    {
        return commandType switch
        {
            "connect" => ParseConnectCommand(parts),
            "disconnect" => new DisconnectCommand(FileSystemFacade),
            "tree goto" => ParseTreeGotoCommand(parts),
            "tree list" => ParseTreeListCommand(parts),
            "file show" => ParseFileShowCommand(parts),
            "file copy" => ParseFileCopyCommand(parts),
            "file move" => ParseFileMoveCommand(parts),
            "file delete" => ParseFileDeleteCommand(parts),
            "file rename" => ParseFileRenameCommand(parts),
            _ => throw new ArgumentException($"Unknown command type: '{commandType}'"),
        };
    }

    private FileRenameCommand ParseFileRenameCommand(string[] parts)
    {
        if (parts.Length < 3)
            throw new ArgumentException("Invalid rename command");

        string path = parts[2];
        string name = parts[3];

        return new FileRenameCommand(path, name, FileSystemFacade);
    }

    private FileDeleteCommand ParseFileDeleteCommand(string[] parts)
    {
        if (parts.Length < 3)
            throw new ArgumentException("Invalid command parameters");

        string path = parts[2];

        return new FileDeleteCommand(path, FileSystemFacade);
    }

    private FileMoveCommand ParseFileMoveCommand(string[] parts)
    {
        if (parts.Length < 4)
            throw new ArgumentException("Invalid command parameters");

        string sourcePath = parts[2];
        string destinationPath = parts[3];

        return new FileMoveCommand(sourcePath, destinationPath, FileSystemFacade);
    }

    private FileCopyCommand ParseFileCopyCommand(string[] parts)
    {
        if (parts.Length < 4)
            throw new ArgumentException($"Invalid command parameters: '{string.Join(", ", parts)}'");

        string pathSource = parts[2];
        string pathDestination = parts[3];

        return new FileCopyCommand(pathSource, pathDestination, FileSystemFacade);
    }

    private FileShowCommand ParseFileShowCommand(string[] parts)
    {
        if (parts.Length < 3)
            throw new ArgumentException($"Command 'file show' should have a path.");

        string path = parts[2];
        string mode = "console";

        for (int i = 3; i < parts.Length; i++)
        {
            if (parts[i].Equals("-m", StringComparison.InvariantCultureIgnoreCase) && i + 1 < parts.Length)
            {
                mode = parts[i + 1];
                break;
            }
        }

        return new FileShowCommand(path, mode, FileSystemFacade);
    }

    private TreeListCommand ParseTreeListCommand(string[] parts)
    {
        ParserFlags flags = FlagExtract.Extract(parts, 2);

        int depth = flags.GetIntFlag("-d", 1);

        if (depth < 1)
            throw new ArgumentException("Depth must be positive integer");

        return new TreeListCommand(depth, FileSystemFacade, new TreeRenderer());
    }

    private TreeGotoCommand ParseTreeGotoCommand(string[] parts)
    {
        if (parts.Length < 3)
        {
            throw new ArgumentException("Command 'tree goto' requires a path. Usage: tree goto [path]");
        }

        string path = parts[2];

        return new TreeGotoCommand(path, FileSystemFacade);
    }

    private ConnectCommand ParseConnectCommand(string[] parts)
    {
        ParserFlags flags = FlagExtract.Extract(parts, 1);

        if (flags.PositionalCount < 1)
            throw new ArgumentException("Connect command requires a path.");

        string path = flags.GetPositional(0);
        string? mode = flags.HasFlag("-m") ? flags.GetFlagValue("-m") : null;

        return new ConnectCommand(path, FileSystemFacade, mode);
    }
}