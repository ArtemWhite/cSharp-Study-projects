using Itmo.ObjectOrientedProgramming.Lab2.Interfaces.InterfacesModels;
using Itmo.ObjectOrientedProgramming.Lab2.Interfaces.InterfacesServices;
using Itmo.ObjectOrientedProgramming.Lab2.Models;

namespace Itmo.ObjectOrientedProgramming.Lab2.Services;

public abstract class Formatter : IFormatter
{
    public abstract string Format(IMessage message);

    protected string FormatHeader(string header)
    {
        return $"# {header}";
    }

    protected string FormatBody(string body)
    {
        return $"\n\n{body}";
    }

    protected string FormatPriority(PriorityLevel priority)
    {
        return $"\n\n*Priority:  {priority}*";
    }
}