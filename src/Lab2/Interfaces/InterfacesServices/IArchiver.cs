using Itmo.ObjectOrientedProgramming.Lab2.Interfaces.InterfacesModels;

namespace Itmo.ObjectOrientedProgramming.Lab2.Interfaces.InterfacesServices;

public interface IArchiver
{
    void Archive(IMessage message);
}