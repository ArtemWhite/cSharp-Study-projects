using Itmo.ObjectOrientedProgramming.Lab5.ValueObjects;
using Itmo.ObjectOrientedProgramming.Lab5.ValueObjects.EnumTypes;
using Lab5.Application.Interfaces;
using Lab5.Domain.Entities;
using Lab5.Infrastructure.Persistence.Models;
using System.Diagnostics;

namespace Lab5.Infrastructure.Persistence.Repositories.MemoryDataBase;

public class InMemoryTransactionRepository : ITransactionRepository
{
    private readonly InMemoryDatabase _db = InMemoryDatabase.Instance;

    public Task<Transaction?> GetByIdAsync(Guid transactionId, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        if (_db.Transactions.TryGetValue(transactionId, out TransactionModel? model))
        {
            return Task.FromResult<Transaction?>(ToDomain(model));
        }

        return Task.FromResult<Transaction?>(null);
    }

    public Task<IEnumerable<Transaction>> GetByAccountIdAsync(
        Guid accountId,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        if (!_db.AccountTransactions.TryGetValue(accountId, out List<Guid>? transactionIds))
        {
            return Task.FromResult(Enumerable.Empty<Transaction>());
        }

        Debug.Assert(transactionIds != null, nameof(transactionIds) + " != null");
        IOrderedEnumerable<Transaction> transactions = transactionIds
            .Select(id => _db.Transactions.TryGetValue(id, out TransactionModel? t) ? t : null)
            .Where(t => t != null)
            .Select(ToDomain)
            .OrderByDescending(t => t.Timestamp);

        return Task.FromResult<IEnumerable<Transaction>>(transactions);
    }

    public Task<IEnumerable<Transaction>> GetByAccountIdAsync(
        Guid accountId,
        DateTime fromDate,
        DateTime toDate,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        if (!_db.AccountTransactions.TryGetValue(accountId, out List<Guid>? transactionIds))
        {
            return Task.FromResult(Enumerable.Empty<Transaction>());
        }

        Debug.Assert(transactionIds != null, nameof(transactionIds) + " != null");
        IOrderedEnumerable<Transaction> transactions = transactionIds
            .Select(id => _db.Transactions.TryGetValue(id, out TransactionModel? t) ? t : null)
            .Where(t => t != null && t.Timestamp >= fromDate && t.Timestamp <= toDate)
            .Select(ToDomain)
            .OrderByDescending(t => t.Timestamp);

        return Task.FromResult<IEnumerable<Transaction>>(transactions);
    }

    public Task<IEnumerable<Transaction>> GetByAccountIdAndTypeAsync(
        Guid accountId,
        TransactionType type,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        if (!_db.AccountTransactions.TryGetValue(accountId, out List<Guid>? transactionIds))
        {
            return Task.FromResult(Enumerable.Empty<Transaction>());
        }

        Debug.Assert(transactionIds != null, nameof(transactionIds) + " != null");
        IOrderedEnumerable<Transaction> transactions = transactionIds
            .Select(id => _db.Transactions.TryGetValue(id, out TransactionModel? t) ? t : null)
            .Where(t => t != null && t.Type == (int)type)
            .Select(ToDomain)
            .OrderByDescending(t => t.Timestamp);

        return Task.FromResult<IEnumerable<Transaction>>(transactions);
    }

    public Task AddAsync(Transaction transaction, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        TransactionModel model = ToModel(transaction);

        if (!_db.Transactions.TryAdd(transaction.Id, model))
        {
            throw new InvalidOperationException($"Transaction with id {transaction.Id} already exists");
        }

        if (!_db.AccountTransactions.TryGetValue(transaction.AccountId, out List<Guid>? list))
        {
            list = new List<Guid>();
            _db.AccountTransactions[transaction.AccountId] = list;
        }

        list.Add(transaction.Id);
        return Task.CompletedTask;
    }

    public Task AddRangeAsync(IEnumerable<Transaction> transactions, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        foreach (Transaction transaction in transactions)
        {
            AddAsync(transaction, cancellationToken).Wait(cancellationToken);
        }

        return Task.CompletedTask;
    }

    public Task<int> GetCountByAccountIdAsync(Guid accountId, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        if (_db.AccountTransactions.TryGetValue(accountId, out List<Guid>? transactionIds))
        {
            return Task.FromResult(transactionIds.Count);
        }

        return Task.FromResult(0);
    }

    public Task<IEnumerable<Transaction>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var transactions = _db.Transactions.Values
            .Select(ToDomain)
            .OrderByDescending(t => t.Timestamp)
            .ToList();

        return Task.FromResult<IEnumerable<Transaction>>(transactions);
    }

    private static TransactionModel ToModel(Transaction transaction)
    {
        return new TransactionModel
        {
            Id = transaction.Id,
            AccountId = transaction.AccountId,
            Type = (int)transaction.Type,
            AmountAmount = transaction.Amount.Amount,
            AmountCurrency = transaction.Amount.Currency,
            BalanceAfterAmount = transaction.BalanceAfter.Amount,
            BalanceAfterCurrency = transaction.BalanceAfter.Currency,
            Description = transaction.Description,
            Timestamp = transaction.Timestamp,
        };
    }

    private static Transaction ToDomain(TransactionModel? model)
    {
        Debug.Assert(model != null, nameof(model) + " != null");
        var amount = new Money(model.AmountAmount, model.AmountCurrency);
        var balanceAfter = new Money(model.BalanceAfterAmount, model.BalanceAfterCurrency);

        return Transaction.FromPersistence(
            model.Id,
            model.AccountId,
            (TransactionType)model.Type,
            amount,
            balanceAfter,
            model.Description,
            model.Timestamp);
    }
}