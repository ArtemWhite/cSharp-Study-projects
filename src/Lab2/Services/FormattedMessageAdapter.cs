using Itmo.ObjectOrientedProgramming.Lab2.Interfaces.InterfacesModels;
using Itmo.ObjectOrientedProgramming.Lab2.Models;

namespace Itmo.ObjectOrientedProgramming.Lab2.Services;

public class FormattedMessageAdapter : IMessage
{
    public IMessage Original { get; }

    public FormattedMessageAdapter(IMessage original, string formattedContent)
    {
        Original = original;
        Body = formattedContent;
    }

    public string Head => Original.Head;

    public string Body { get; }

    public PriorityLevel Priority => Original.Priority;

    public Guid Id => Original.Id;
}