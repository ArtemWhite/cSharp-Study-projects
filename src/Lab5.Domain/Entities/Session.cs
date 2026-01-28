using Lab5.Domain.ValueObjects.EnumTypes;

namespace Lab5.Domain.Entities;

public class Session
{
    public Guid Id { get; }

    public Guid AccountId { get; }

    public SessionType Type { get; }

    public DateTime CreatedAt { get; }

    public DateTime ExpiresAt { get; }

    public bool IsActive { get; }

    public string? AdminToken { get; }

    private Session(
        Guid id,
        Guid accountId,
        SessionType type,
        DateTime createdAt,
        DateTime expiresAt,
        bool isActive,
        string? adminToken = null)
    {
        Id = id;
        AccountId = accountId;
        Type = type;
        CreatedAt = createdAt;
        ExpiresAt = expiresAt;
        IsActive = isActive;
        AdminToken = adminToken;
    }

    public static Session CreateUserSession(Guid accountId, TimeSpan duration)
    {
        return new Session(
            id: Guid.NewGuid(),
            accountId: accountId,
            type: SessionType.User,
            createdAt: DateTime.UtcNow,
            expiresAt: DateTime.UtcNow.Add(duration),
            isActive: true,
            adminToken: null);
    }

    public static Session CreateAdminSession(string adminToken, TimeSpan duration)
    {
        return new Session(
            id: Guid.NewGuid(),
            accountId: Guid.Empty,
            type: SessionType.Admin,
            createdAt: DateTime.UtcNow,
            expiresAt: DateTime.UtcNow.Add(duration),
            isActive: true,
            adminToken: adminToken);
    }

    public static Session FromPersistence(
        Guid id,
        Guid accountId,
        SessionType type,
        DateTime createdAt,
        DateTime expiresAt,
        bool isActive,
        string? adminToken = null)
    {
        return new Session(id, accountId, type, createdAt, expiresAt, isActive, adminToken);
    }

    public bool IsValid()
    {
        return IsActive && DateTime.UtcNow < ExpiresAt;
    }

    public Session Terminate()
    {
        return new Session(Id, AccountId, Type, CreatedAt, ExpiresAt, false, AdminToken);
    }

    public Session Extend(TimeSpan duration)
    {
        return new Session(Id, AccountId, Type, CreatedAt, DateTime.UtcNow.Add(duration), IsActive, AdminToken);
    }

    public override string ToString()
    {
        return Type switch
        {
            SessionType.User => $"User Session | Account: {AccountId} | Expires: {ExpiresAt:HH:mm:ss}",
            SessionType.Admin => $"Admin Session | Expires: {ExpiresAt:HH:mm:ss}",
            _ => $"Unknown Session Type: {Type}",
        };
    }
}