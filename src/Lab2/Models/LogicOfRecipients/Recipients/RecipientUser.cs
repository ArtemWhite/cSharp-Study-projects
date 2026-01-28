using Itmo.ObjectOrientedProgramming.Lab2.Interfaces.InterfacesModels;

namespace Itmo.ObjectOrientedProgramming.Lab2.Models.LogicOfRecipients.Recipients;

public sealed class RecipientUser : IRecipient
{
    private readonly User _user;

    public RecipientUser(User user)
    {
        _user = user;
    }

    public void Receive(IMessage message)
    {
        _user.ReceiveMessage(message);
    }
}