using Itmo.ObjectOrientedProgramming.Lab2.Interfaces.InterfacesModels;
using Itmo.ObjectOrientedProgramming.Lab2.Interfaces.InterfacesServices;

namespace Itmo.ObjectOrientedProgramming.Lab2.Models.LogicOfRecipients.Recipients;

public sealed class RecipientArchiver : IRecipient
{
    public IArchiver Archiver { get; }

    public RecipientArchiver(IArchiver archiver, IFormatter formatter)
    {
        Archiver = archiver;
    }

    public void Receive(IMessage message)
    {
        Archiver.Archive(message);
    }
}