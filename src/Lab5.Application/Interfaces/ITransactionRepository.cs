using Lab5.Domain.Entities;
using Lab5.Domain.ValueObjects.EnumTypes;

namespace Lab5.Application.Interfaces;

public interface ITransactionRepository
{
    Task<Transaction?> GetByIdAsync(Guid transactionId, CancellationToken cancellationToken = default);

    Task<IEnumerable<Transaction>> GetByAccountIdAsync(Guid accountId, CancellationToken cancellationToken = default);

    Task<IEnumerable<Transaction>> GetByAccountIdAsync(
        Guid accountId,
        DateTime fromDate,
        DateTime toDate,
        CancellationToken cancellationToken = default);

    Task<IEnumerable<Transaction>> GetByAccountIdAndTypeAsync(
        Guid accountId,
        TransactionType type,
        CancellationToken cancellationToken = default);

    Task AddAsync(Transaction transaction, CancellationToken cancellationToken = default);

    Task AddRangeAsync(IEnumerable<Transaction> transactions, CancellationToken cancellationToken = default);

    Task<int> GetCountByAccountIdAsync(Guid accountId, CancellationToken cancellationToken = default);
}