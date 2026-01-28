using Lab5.Domain.Entities;
using Lab5.Domain.ValueObjects.EnumTypes;

namespace Lab5.Application.DTOs;

public class SessionDto
{
    public Guid Id { get; set; }

    public Guid AccountId { get; set; }

    public SessionType Type { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime ExpiresAt { get; set; }

    public bool IsActive { get; set; }

    public static SessionDto FromEntity(Session session)
    {
        return new SessionDto
        {
            Id = session.Id,
            AccountId = session.AccountId,
            Type = session.Type,
            CreatedAt = session.CreatedAt,
            ExpiresAt = session.ExpiresAt,
            IsActive = session.IsActive,
        };
    }
}