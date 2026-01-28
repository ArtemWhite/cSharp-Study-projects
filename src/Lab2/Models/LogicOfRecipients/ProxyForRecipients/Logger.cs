using Itmo.ObjectOrientedProgramming.Lab2.Interfaces.InterfacesServices;

namespace Itmo.ObjectOrientedProgramming.Lab2.Models.LogicOfRecipients.ProxyForRecipients;

public class Logger : ILogger
{
    public IList<string> LogMessages { get; }

    public Logger()
    {
        LogMessages = new List<string>();
    }

    public void Log(string message)
    {
        LogMessages.Add(message);
    }
}