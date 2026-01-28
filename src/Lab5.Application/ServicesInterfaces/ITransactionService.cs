using Lab5.Application.DTOs;
using Lab5.Domain.Entities;
using Lab5.Domain.ValueObjects;
using Lab5.Domain.ValueObjects.EnumTypes;

namespace Lab5.Application.ServicesInterfaces;

public interface ITransactionService
{
    Task<OperationResult<TransactionDto>> GetTransactionByIdAsync(
        Guid transactionId,
        Guid? sessionAccountId = null,
        CancellationToken cancellationToken = default);

    Task<OperationResult<IEnumerable<TransactionDto>>> GetAccountTransactionHistoryAsync(
        Guid accountId,
        CancellationToken cancellationToken = default);

    Task<OperationResult<IEnumerable<TransactionDto>>> GetAccountTransactionHistoryAsync(
        Guid accountId,
        DateTime fromDate,
        DateTime toDate,
        CancellationToken cancellationToken = default);

    Task<OperationResult<IEnumerable<TransactionDto>>> GetTransactionsByTypeAsync(
        Guid accountId,
        TransactionType type,
        CancellationToken cancellationToken = default);

    Task<OperationResult<int>> GetTransactionCountAsync(
        Guid accountId,
        CancellationToken cancellationToken = default);

    Task<OperationResult<IEnumerable<TransactionDto>>> SearchTransactionsAsync(
        Guid accountId,
        string searchTerm,
        CancellationToken cancellationToken = default);

    Task<Transaction> CreateTransactionAsync(
        Guid accountId,
        TransactionType type,
        Money amount,
        Money balanceAfter,
        string? customDescription = null,
        CancellationToken cancellationToken = default);
}