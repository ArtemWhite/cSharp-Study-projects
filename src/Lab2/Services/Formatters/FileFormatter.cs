using Itmo.ObjectOrientedProgramming.Lab2.Interfaces.InterfacesModels;

namespace Itmo.ObjectOrientedProgramming.Lab2.Services.Formatters;

public class FileFormatter : Formatter
{
    public override string Format(IMessage message)
    {
        return $"{FormatHeader(message.Head)}" +
               $"{FormatBody(message.Body)}" +
               $"{FormatPriority(message.Priority)}" +
               $"\n\n--- Message ID: {message.Id}  ---";
    }
}