using Itmo.ObjectOrientedProgramming.Lab2.Models;

namespace Itmo.ObjectOrientedProgramming.Lab2.Interfaces.InterfacesModels;

public interface IMessage
{
    string Head { get; }

    string Body { get; }

    PriorityLevel Priority { get; }

    Guid Id { get; }
}