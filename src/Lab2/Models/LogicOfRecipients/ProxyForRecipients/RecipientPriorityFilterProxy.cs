using Itmo.ObjectOrientedProgramming.Lab2.Interfaces.InterfacesModels;

namespace Itmo.ObjectOrientedProgramming.Lab2.Models.LogicOfRecipients.ProxyForRecipients;

public class RecipientPriorityFilterProxy : IRecipient
{
    public IRecipient Recipient { get; }

    public PriorityLevel MinPriority { get; }

    public RecipientPriorityFilterProxy(PriorityLevel minPriority, IRecipient recipient)
    {
        MinPriority = minPriority;
        Recipient = recipient;
    }

    public void Receive(IMessage message)
    {
        if (message.Priority >= MinPriority)
        {
            Recipient.Receive(message);
        }
    }
}