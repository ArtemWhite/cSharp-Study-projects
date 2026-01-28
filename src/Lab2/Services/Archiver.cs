using Itmo.ObjectOrientedProgramming.Lab2.Interfaces.InterfacesModels;
using Itmo.ObjectOrientedProgramming.Lab2.Interfaces.InterfacesServices;

namespace Itmo.ObjectOrientedProgramming.Lab2.Services;

public abstract class Archiver : IArchiver
{
    public abstract void Archive(IMessage message);

    protected bool IsContentValid(string massage)
    {
        return !string.IsNullOrWhiteSpace(massage);
    }
}