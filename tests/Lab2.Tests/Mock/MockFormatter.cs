using Itmo.ObjectOrientedProgramming.Lab2.Interfaces.InterfacesModels;
using Itmo.ObjectOrientedProgramming.Lab2.Interfaces.InterfacesServices;

namespace Itmo.ObjectOrientedProgramming.Lab2.Tests.Mock;

public class MockFormatter : IFormatter
{
    public IList<IMessage> FormattedMessages { get; } = new List<IMessage>();

    public int FormattedMessageCount { get; private set; }

    public string FormatResult { get; set; } = "Formatted message";

    public string Format(IMessage message)
    {
        FormattedMessages.Add(message);
        FormattedMessageCount++;
        return FormatResult;
    }
}