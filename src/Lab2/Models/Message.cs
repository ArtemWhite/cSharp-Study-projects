using Itmo.ObjectOrientedProgramming.Lab2.Interfaces.InterfacesModels;

namespace Itmo.ObjectOrientedProgramming.Lab2.Models;

public class Message : IMessage
{
    public string Head { get; }

    public string Body { get; }

    public PriorityLevel Priority { get; }

    public Guid Id { get; }

    public Message(string head, string body, PriorityLevel priority)
    {
        Head = head ?? throw new ArgumentNullException(nameof(head));
        Body = body ?? throw new ArgumentNullException(nameof(body));
        Priority = priority;
        Id = Guid.NewGuid();
    }
}