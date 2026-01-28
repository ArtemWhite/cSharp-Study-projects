using Itmo.ObjectOrientedProgramming.Lab2.Interfaces.InterfacesModels;

namespace Itmo.ObjectOrientedProgramming.Lab2.Models.LogicOfRecipients.Recipients;

public sealed class RecipientGroup : IRecipient
{
    public IList<IRecipient> Recipients { get; }

    public RecipientGroup(IEnumerable<IRecipient> recipients)
    {
        Recipients = recipients.ToList() ?? new List<IRecipient>();
    }

    public void Receive(IMessage message)
    {
        foreach (IRecipient recipient in Recipients)
        {
            recipient.Receive(message);
        }
    }

    public void AddRecipient(IRecipient recipient)
    {
        Recipients.Add(recipient);
    }
}