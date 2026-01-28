using Itmo.ObjectOrientedProgramming.Lab2.Interfaces.InterfacesServices;

namespace Itmo.ObjectOrientedProgramming.Lab2.Services;

public abstract class AlertSystem : IAlertSystem
{
    public abstract void Alert();
}