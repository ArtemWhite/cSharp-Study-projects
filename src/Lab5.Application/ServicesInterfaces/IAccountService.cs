using Lab5.Application.DTOs;
using Lab5.Domain.ValueObjects;

namespace Lab5.Application.ServicesInterfaces;

public interface IAccountService
{
    Task<OperationResult<AccountDto>> CreateAccountAsync(
        string accountNumber,
        string pin,
        Guid? userId = null,
        CancellationToken cancellationToken = default);

    Task<OperationResult<AccountDto>> DepositAsync(
        Guid accountId,
        Money amount,
        CancellationToken cancellationToken = default);

    Task<OperationResult<AccountDto>> WithdrawAsync(
        Guid accountId,
        Money amount,
        CancellationToken cancellationToken = default);

    Task<OperationResult<BalanceDto>> GetBalanceAsync(
        Guid accountId,
        CancellationToken cancellationToken = default);

    Task<OperationResult<AccountDto>> ChangePinAsync(
        Guid accountId,
        string oldPin,
        string newPin,
        CancellationToken cancellationToken = default);

    Task<OperationResult<bool>> VerifyPinAsync(
        Guid accountId,
        string pin,
        CancellationToken cancellationToken = default);
}

public record OperationResult<T>(bool IsSuccess, T? Data, string? ErrorMessage)
{
    public static OperationResult<T> Success(T data)
    {
        return new OperationResult<T>(true, data, null);
    }

    public static OperationResult<T> Failure(string errorMessage)
    {
        return new OperationResult<T>(false, default, errorMessage);
    }
}