using Itmo.ObjectOrientedProgramming.Lab2.Interfaces.InterfacesModels;
using Itmo.ObjectOrientedProgramming.Lab2.Interfaces.InterfacesServices;

namespace Itmo.ObjectOrientedProgramming.Lab2.Tests.Mock;

public class MockArchiver : IArchiver
{
    public IList<IMessage> ArchivedMessages { get; } = new List<IMessage>();

    public int ArchiveCallCount { get; private set; }

    public void Archive(IMessage message)
    {
        ArchivedMessages.Add(message);
        ArchiveCallCount++;
    }
}