using Itmo.ObjectOrientedProgramming.Lab2.Interfaces.InterfacesModels;

namespace Itmo.ObjectOrientedProgramming.Lab2.Tests.Mock;

public class MockRecipient : IRecipient
{
    public IList<IMessage> ReceivedMessages { get; } = new List<IMessage>();

    public int ReceiveCallCount { get; private set; }

    public void Receive(IMessage message)
    {
        ReceivedMessages.Add(message);
        ReceiveCallCount++;
    }
}