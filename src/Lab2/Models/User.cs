using Itmo.ObjectOrientedProgramming.Lab2.Interfaces.InterfacesModels;

namespace Itmo.ObjectOrientedProgramming.Lab2.Models;

public class User
{
    public string Login { get; }

    public Dictionary<Guid, UserMessageStatus> MessageStatuses { get; }

    public User(string login)
    {
        Login = login;
        MessageStatuses = new();
    }

    public void ReceiveMessage(IMessage message)
    {
        MessageStatuses[message.Id] = UserMessageStatus.Unread;
    }

    public void MarkAsRead(Guid messageId)
    {
        if (!MessageStatuses.ContainsKey(messageId))
            throw new AggregateException("Message is not found");

        if (MessageStatuses[messageId] == UserMessageStatus.Read)
            throw new AggregateException("Message is already in read");

        MessageStatuses[messageId] = UserMessageStatus.Read;
    }

    public UserMessageStatus GetMessageStatus(Guid messageId)
    {
        return MessageStatuses.TryGetValue(messageId, out UserMessageStatus status)
            ? status
            : UserMessageStatus.NotFound;
    }
}