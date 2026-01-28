using Lab5.Application.DTOs;

namespace Lab5.Application.ServicesInterfaces;

public interface IBankOperationsService
{
    Task<OperationResult<AccountDto>> CreateAccountViaSessionAsync(Guid sessionId, string pin, decimal initialBalance);

    Task<OperationResult<decimal>> GetBalanceViaSessionAsync(Guid sessionId);

    Task<TransactionResult> WithdrawViaSessionAsync(Guid sessionId, decimal amount);

    Task<TransactionResult> DepositViaSessionAsync(Guid sessionId, decimal amount);

    Task<OperationResult<IEnumerable<TransactionDto>>> GetHistoryViaSessionAsync(Guid sessionId);
}

public record TransactionResult(
    Guid OperationId,
    decimal NewBalance,
    DateTime Timestamp);