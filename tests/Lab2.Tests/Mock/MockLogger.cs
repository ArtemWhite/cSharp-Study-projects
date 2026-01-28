using Itmo.ObjectOrientedProgramming.Lab2.Interfaces.InterfacesServices;

namespace Itmo.ObjectOrientedProgramming.Lab2.Tests.Mock;

public class MockLogger : ILogger
{
    public IList<string> LogMessages { get; } = new List<string>();

    public int LogCallCount { get; private set; }

    public void Log(string message)
    {
        LogMessages.Add(message);
        LogCallCount++;
    }
}