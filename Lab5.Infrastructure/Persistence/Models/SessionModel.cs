namespace Lab5.Infrastructure.Persistence.Models;

public class SessionModel
{
    public Guid Id { get; set; }

    public Guid AccountId { get; set; }

    public int Type { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime ExpiresAt { get; set; }

    public bool IsActive { get; set; }
}