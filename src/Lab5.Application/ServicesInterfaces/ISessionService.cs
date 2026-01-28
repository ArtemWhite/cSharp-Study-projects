using Lab5.Application.DTOs;

namespace Lab5.Application.ServicesInterfaces;

public interface ISessionService
{
    Task<OperationResult<SessionDto>> CreateUserSessionAsync(
        string accountNumber,
        string pin,
        CancellationToken cancellationToken = default);

    Task<OperationResult<SessionDto>> CreateAdminSessionAsync(
        string adminToken,
        CancellationToken cancellationToken = default);

    Task<OperationResult<SessionDto>> ValidateSessionAsync(
        Guid sessionId,
        CancellationToken cancellationToken = default);

    Task<OperationResult> TerminateSessionAsync(
        Guid sessionId,
        CancellationToken cancellationToken = default);

    Task CleanupExpiredSessionsAsync(CancellationToken cancellationToken = default);
}

public record OperationResult(bool IsSuccess, string? ErrorMessage = null)
{
    public static OperationResult Success() => new(true);

    public static OperationResult Failure(string errorMessage) => new(false, errorMessage);
}