using Itmo.ObjectOrientedProgramming.Lab5.ValueObjects;
using Lab5.Application.Interfaces;
using Lab5.Domain.Entities;
using Lab5.Domain.ValueObjects;
using Lab5.Infrastructure.Persistence.Models;

namespace Lab5.Infrastructure.Persistence.Repositories.MemoryDataBase;

public class InMemoryAccountRepository : IAccountRepository
{
    private readonly InMemoryDatabase _db = InMemoryDatabase.Instance;

    public Task<Account?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        if (_db.Accounts.TryGetValue(id, out AccountModel? model))
        {
            return Task.FromResult<Account?>(ToDomain(model));
        }

        return Task.FromResult<Account?>(null);
    }

    public Task<Account?> GetByAccountNumberAsync(string accountNumber, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        if (_db.AccountNumberIndex.TryGetValue(accountNumber, out Guid accountId) &&
            _db.Accounts.TryGetValue(accountId, out AccountModel? model))
        {
            return Task.FromResult<Account?>(ToDomain(model));
        }

        return Task.FromResult<Account?>(null);
    }

    public Task<IEnumerable<Account>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var accounts = _db.Accounts.Values
            .Select(ToDomain)
            .ToList();

        return Task.FromResult<IEnumerable<Account>>(accounts);
    }

    public Task AddAsync(Account account, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        AccountModel model = ToModel(account);

        if (!_db.Accounts.TryAdd(account.Id, model))
        {
            throw new InvalidOperationException($"Account with id {account.Id} already exists");
        }

        _db.AccountNumberIndex[account.Number.ToString()] = account.Id;
        return Task.CompletedTask;
    }

    public Task UpdateAsync(Account account, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        AccountModel model = ToModel(account);

        if (!_db.Accounts.ContainsKey(account.Id))
        {
            throw new InvalidOperationException($"Account with id {account.Id} not found");
        }

        _db.Accounts[account.Id] = model;
        return Task.CompletedTask;
    }

    public Task<bool> ExistsAsync(Guid accountNumber, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return Task.FromResult(_db.Accounts.ContainsKey(accountNumber));
    }

    public Task<bool> DeleteAsync(Guid accountId, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        bool deleted = _db.Accounts.TryRemove(accountId, out AccountModel? account);
        if (deleted && account != null)
        {
            _db.AccountNumberIndex.TryRemove(account.AccountNumber, out _);
        }

        return Task.FromResult(deleted);
    }

    private static AccountModel ToModel(Account account)
    {
        return new AccountModel
        {
            Id = account.Id,
            AccountNumber = account.Number.ToString(),
            PinHash = account.PinHash,
            BalanceAmount = account.Balance.Amount,
            BalanceCurrency = account.Balance.Currency,
            UserId = account.UserId,
            CreatedAt = account.CreatedAt,
        };
    }

    private static Account ToDomain(AccountModel model)
    {
        var accountNumber = AccountNumber.Create(model.AccountNumber);
        var balance = new Money(model.BalanceAmount, model.BalanceCurrency);

        return Account.FromPersistence(
            model.Id,
            accountNumber,
            model.PinHash,
            balance,
            model.UserId,
            model.CreatedAt);
    }
}