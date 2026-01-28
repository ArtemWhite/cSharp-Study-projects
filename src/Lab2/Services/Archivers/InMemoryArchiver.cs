using Itmo.ObjectOrientedProgramming.Lab2.Interfaces.InterfacesModels;

namespace Itmo.ObjectOrientedProgramming.Lab2.Services.Archivers;

public class InMemoryArchiver : Archiver
{
    public IList<IMessage> ArchiveMassage { get; }

    public InMemoryArchiver()
    {
        ArchiveMassage = new List<IMessage>();
    }

    public override void Archive(IMessage message)
    {
        if (IsContentValid(message.Body))
            ArchiveMassage.Add(message);
    }
}