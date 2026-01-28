using Lab5.Application.DTOs;
using Lab5.Application.Interfaces;
using Lab5.Application.ServicesInterfaces;
using Lab5.Domain.Entities;
using Lab5.Domain.ValueObjects;
using Lab5.Domain.ValueObjects.EnumTypes;
using Lab5.Domain.ValueObjects.Interfaces;

namespace Lab5.Application.Services;

public class SessionService : ISessionService
{
    private readonly ISessionRepository _sessionRepository;
    private readonly IAccountRepository _accountRepository;
    private readonly ITransactionService _transactionService;
    private readonly IPinHasher _pinHasher;
    private readonly TimeSpan _sessionDuration;
    private readonly string _adminPassword;

    public SessionService(
        ISessionRepository sessionRepository,
        IAccountRepository accountRepository,
        ITransactionService transactionService,
        IPinHasher pinHasher,
        TimeSpan sessionDuration,
        string adminPassword)
    {
        _sessionRepository = sessionRepository ?? throw new ArgumentNullException(nameof(sessionRepository));
        _accountRepository = accountRepository ?? throw new ArgumentNullException(nameof(accountRepository));
        _transactionService = transactionService ?? throw new ArgumentNullException(nameof(transactionService));
        _pinHasher = pinHasher ?? throw new ArgumentNullException(nameof(pinHasher));
        _sessionDuration = sessionDuration;
        _adminPassword = adminPassword ?? throw new ArgumentNullException(nameof(adminPassword));
    }

    public async Task<OperationResult<SessionDto>> CreateUserSessionAsync(
        string accountNumber,
        string pin,
        CancellationToken cancellationToken = default)
    {
        Account? account = await _accountRepository.GetByAccountNumberAsync(accountNumber, cancellationToken);
        if (account == null)
        {
            return OperationResult<SessionDto>.Failure("Account not found");
        }

        bool isValidPin = _pinHasher.Verify(pin, account.PinHash);
        if (!isValidPin)
        {
            return OperationResult<SessionDto>.Failure("Invalid PIN");
        }

        var session = Session.CreateUserSession(account.Id, _sessionDuration);
        await _sessionRepository.AddAsync(session, cancellationToken);

        await _transactionService.CreateTransactionAsync(
            account.Id,
            TransactionType.SessionCreated,
            new Money(0, account.Balance.Currency),
            account.Balance,
            "User session created",
            cancellationToken);

        var sessionDto = SessionDto.FromEntity(session);
        return OperationResult<SessionDto>.Success(sessionDto);
    }

    public async Task<OperationResult<SessionDto>> CreateAdminSessionAsync(
        string adminToken,
        CancellationToken cancellationToken = default)
    {
        if (adminToken != _adminPassword)
        {
            return OperationResult<SessionDto>.Failure("Invalid admin token");
        }

        var session = Session.CreateAdminSession(adminToken, _sessionDuration);
        await _sessionRepository.AddAsync(session, cancellationToken);

        await _transactionService.CreateTransactionAsync(
            Guid.Parse("00000000-0000-0000-0000-000000000000"),
            TransactionType.AdminSessionCreated,
            new Money(0, "RUB"),
            new Money(0, "RUB"),
            "Admin session created",
            cancellationToken);

        var sessionDto = SessionDto.FromEntity(session);
        return OperationResult<SessionDto>.Success(sessionDto);
    }

    public async Task<OperationResult<SessionDto>> ValidateSessionAsync(
        Guid sessionId,
        CancellationToken cancellationToken = default)
    {
        Session? session = await _sessionRepository.GetByIdAsync(sessionId, cancellationToken);
        if (session == null)
        {
            return OperationResult<SessionDto>.Failure("Session not found");
        }

        if (!session.IsValid())
        {
            return OperationResult<SessionDto>.Failure("Session expired");
        }

        var sessionDto = SessionDto.FromEntity(session);
        return OperationResult<SessionDto>.Success(sessionDto);
    }

    public async Task<OperationResult> TerminateSessionAsync(
        Guid sessionId,
        CancellationToken cancellationToken = default)
    {
        Session? session = await _sessionRepository.GetByIdAsync(sessionId, cancellationToken);
        if (session == null)
        {
            return OperationResult.Failure("Session not found");
        }

        Session terminatedSession = session.Terminate();
        await _sessionRepository.UpdateAsync(terminatedSession, cancellationToken);

        if (session.Type == SessionType.User)
        {
            await _transactionService.CreateTransactionAsync(
                session.AccountId,
                TransactionType.SessionTerminated,
                new Money(0, "RUB"),
                new Money(0, "RUB"),
                "Session terminated",
                cancellationToken);
        }

        return OperationResult.Success();
    }

    public async Task CleanupExpiredSessionsAsync(CancellationToken cancellationToken = default)
    {
        IEnumerable<Session> expiredSessions = await _sessionRepository.GetExpiredSessionsAsync(cancellationToken);

        foreach (Session session in expiredSessions)
        {
            await _sessionRepository.DeleteAsync(session.Id, cancellationToken);
        }
    }
}