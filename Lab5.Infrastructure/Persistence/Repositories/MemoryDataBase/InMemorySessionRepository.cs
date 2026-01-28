using Itmo.ObjectOrientedProgramming.Lab5.ValueObjects.EnumTypes;
using Lab5.Application.Interfaces;
using Lab5.Domain.Entities;
using Lab5.Infrastructure.Persistence.Models;
using System.Diagnostics;

namespace Lab5.Infrastructure.Persistence.Repositories.MemoryDataBase;

public class InMemorySessionRepository : ISessionRepository
{
    private readonly InMemoryDatabase _db = InMemoryDatabase.Instance;

    public Task<Session?> GetByIdAsync(Guid sessionId, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        if (_db.Sessions.TryGetValue(sessionId, out SessionModel? model))
        {
            return Task.FromResult<Session?>(ToDomain(model));
        }

        return Task.FromResult<Session?>(null);
    }

    public Task AddAsync(Session session, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        SessionModel model = ToModel(session);

        if (!_db.Sessions.TryAdd(session.Id, model))
        {
            throw new InvalidOperationException($"Session with id {session.Id} already exists");
        }

        if (session.Type == SessionType.User)
        {
            if (!_db.AccountSessions.TryGetValue(session.AccountId, out List<Guid>? list))
            {
                list = new List<Guid>();
                _db.AccountSessions[session.AccountId] = list;
            }

            list.Add(session.Id);
        }

        return Task.CompletedTask;
    }

    public Task UpdateAsync(Session session, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        SessionModel model = ToModel(session);

        if (!_db.Sessions.ContainsKey(session.Id))
        {
            throw new InvalidOperationException($"Session with id {session.Id} not found");
        }

        _db.Sessions[session.Id] = model;
        return Task.CompletedTask;
    }

    public Task DeleteAsync(Guid sessionId, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        if (_db.Sessions.TryRemove(sessionId, out SessionModel? session))
        {
            if (session.Type == (int)SessionType.User &&
                _db.AccountSessions.TryGetValue(session.AccountId, out List<Guid>? list))
            {
                list.Remove(sessionId);
            }
        }

        return Task.CompletedTask;
    }

    public Task<IEnumerable<Session>> GetExpiredSessionsAsync(CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var expiredSessions = _db.Sessions.Values
            .Where(s => !s.IsActive || s.ExpiresAt < DateTime.UtcNow)
            .Select(ToDomain)
            .ToList();

        return Task.FromResult<IEnumerable<Session>>(expiredSessions);
    }

    public Task<IEnumerable<Session>> GetSessionsByAccountIdAsync(
        Guid accountId,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        if (!_db.AccountSessions.TryGetValue(accountId, out List<Guid>? sessionIds))
        {
            return Task.FromResult(Enumerable.Empty<Session>());
        }

        IOrderedEnumerable<Session> sessions = sessionIds
            .Select(id => _db.Sessions.TryGetValue(id, out SessionModel? s) ? s : null)
            .Where(s => s != null)
            .Select(ToDomain)
            .OrderByDescending(s => s.CreatedAt);

        return Task.FromResult<IEnumerable<Session>>(sessions);
    }

    public Task ClearAllAsync(CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        _db.Sessions.Clear();
        _db.AccountSessions.Clear();
        return Task.CompletedTask;
    }

    private static SessionModel ToModel(Session session)
    {
        return new SessionModel
        {
            Id = session.Id,
            AccountId = session.AccountId,
            Type = (int)session.Type,
            CreatedAt = session.CreatedAt,
            ExpiresAt = session.ExpiresAt,
            IsActive = session.IsActive,
        };
    }

    private static Session ToDomain(SessionModel? model)
    {
        Debug.Assert(model != null, nameof(model) + " != null");
        return Session.FromPersistence(
            model.Id,
            model.AccountId,
            (SessionType)model.Type,
            model.CreatedAt,
            model.ExpiresAt,
            model.IsActive);
    }
}