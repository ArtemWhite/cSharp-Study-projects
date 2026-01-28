namespace Lab5.Infrastructure.Persistence.Configurations;

public class SessionSettings
{
    public int DurationMinutes { get; set; } = 30;

    public string AdminPassword { get; set; } = "admin123";
}