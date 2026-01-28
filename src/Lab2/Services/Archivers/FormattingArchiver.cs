using Itmo.ObjectOrientedProgramming.Lab2.Interfaces.InterfacesModels;
using Itmo.ObjectOrientedProgramming.Lab2.Interfaces.InterfacesServices;

namespace Itmo.ObjectOrientedProgramming.Lab2.Services.Archivers;

public class FormattingArchiver : Archiver
{
    public IArchiver Archiver { get; }

    public IFormatter Formatter { get; }

    public FormattingArchiver(IArchiver archiver, IFormatter formatter)
    {
        Archiver = archiver;
        Formatter = formatter;
    }

    public override void Archive(IMessage message)
    {
        string formatContent = Formatter.Format(message);

        IMessage formattedMessage = new FormattedMessageAdapter(message, formatContent);
        Archiver.Archive(formattedMessage);
    }
}