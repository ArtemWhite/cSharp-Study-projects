using Itmo.ObjectOrientedProgramming.Lab2.Interfaces.InterfacesModels;
using Itmo.ObjectOrientedProgramming.Lab2.Interfaces.InterfacesServices;

namespace Itmo.ObjectOrientedProgramming.Lab2.Models.LogicOfRecipients.ProxyForRecipients;

public class RecipientLoggingProxy : IRecipient
{
    public IRecipient Recipient { get; }

    public ILogger LoggerMassage { get; }

    public RecipientLoggingProxy(IRecipient recipient, ILogger loggerMassage)
    {
        Recipient = recipient;
        LoggerMassage = loggerMassage;
    }

    public void Receive(IMessage message)
    {
        LoggerMassage.Log(message.Head);
        Recipient.Receive(message);
    }
}