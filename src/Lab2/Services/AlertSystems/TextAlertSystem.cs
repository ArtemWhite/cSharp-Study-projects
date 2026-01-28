namespace Itmo.ObjectOrientedProgramming.Lab2.Services.AlertSystems;

public class TextAlertSystem : AlertSystem
{
    public override void Alert()
    {
        Console.WriteLine("Warning, massage got!!!");
    }
}