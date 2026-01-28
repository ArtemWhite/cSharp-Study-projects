using Lab5.Domain.Entities;

namespace Lab5.Application.Interfaces;

public interface ISessionRepository
{
    Task<Session?> GetByIdAsync(Guid sessionId, CancellationToken cancellationToken = default);

    Task AddAsync(Session session, CancellationToken cancellationToken = default);

    Task UpdateAsync(Session session, CancellationToken cancellationToken = default);

    Task DeleteAsync(Guid sessionId, CancellationToken cancellationToken = default);

    Task<IEnumerable<Session>> GetExpiredSessionsAsync(CancellationToken cancellationToken = default);
}