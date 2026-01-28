using Itmo.ObjectOrientedProgramming.Lab2.Interfaces.InterfacesModels;

namespace Itmo.ObjectOrientedProgramming.Lab2.Models;

public class Topic : IRecipient
{
    public string Name { get; }

    public IList<IRecipient> Recipients { get; }

    public Topic(string name, string departments)
    {
        Name = name;
        Recipients = new List<IRecipient>();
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