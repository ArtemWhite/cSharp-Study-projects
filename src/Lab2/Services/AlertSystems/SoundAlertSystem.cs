namespace Itmo.ObjectOrientedProgramming.Lab2.Services.AlertSystems;

public class SoundAlertSystem : AlertSystem
{
    public override void Alert()
    {
        Console.Beep();
    }
}