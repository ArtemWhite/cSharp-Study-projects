using Lab5.Domain.Entities;
using Lab5.Domain.ValueObjects;

namespace Lab5.Domain.Abstractions.Strategies;

public interface ITransactionStrategy
{
    Task<Transaction> ExecuteAsync(
        Account account,
        Money amount,
        CancellationToken cancellationToken = default);
}