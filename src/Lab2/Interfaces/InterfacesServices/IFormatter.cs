using Itmo.ObjectOrientedProgramming.Lab2.Interfaces.InterfacesModels;

namespace Itmo.ObjectOrientedProgramming.Lab2.Interfaces.InterfacesServices;

public interface IFormatter
{
    string Format(IMessage message);
}