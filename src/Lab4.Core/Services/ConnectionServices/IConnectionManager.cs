namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Services.ConnectionServices;

public interface IConnectionManager
{
    bool IsConnected { get; }

    string? CurrentPath { get; }

    void Connect(string absolutePath, string? mode = "local");

    void Disconnect();
}