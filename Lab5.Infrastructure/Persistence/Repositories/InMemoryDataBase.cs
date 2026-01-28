using Lab5.Infrastructure.Persistence.Models;
using System.Collections.Concurrent;

namespace Lab5.Infrastructure.Persistence.Repositories;

public class InMemoryDatabase
{
    public ConcurrentDictionary<Guid, AccountModel> Accounts { get; } = new();

    public ConcurrentDictionary<string, Guid> AccountNumberIndex { get; } = new();

    public ConcurrentDictionary<Guid, TransactionModel> Transactions { get; } = new();

    public ConcurrentDictionary<Guid, List<Guid>> AccountTransactions { get; } = new();

    public ConcurrentDictionary<Guid, SessionModel> Sessions { get; } = new();

    public ConcurrentDictionary<Guid, List<Guid>> AccountSessions { get; } = new();

    public Guid SystemAccountId { get; } = Guid.Parse("00000000-0000-0000-0000-000000000000");

    private static readonly Lazy<InMemoryDatabase> _instance =
        new(() => new InMemoryDatabase());

    public static InMemoryDatabase Instance => _instance.Value;

    public void ClearAllData()
    {
        Accounts.Clear();
        AccountNumberIndex.Clear();
        Transactions.Clear();
        AccountTransactions.Clear();
        Sessions.Clear();
        AccountSessions.Clear();

        InitializeSystemData();
    }

    public void ClearTestData()
    {
        var accountsToRemove = Accounts.Where(x => x.Key != SystemAccountId).Select(x => x.Key).ToList();
        foreach (Guid accountId in accountsToRemove)
        {
            Accounts.TryRemove(accountId, out _);
        }

        AccountNumberIndex.Clear();
        AccountNumberIndex.TryAdd("SYSTEM", SystemAccountId);

        Transactions.Clear();
        AccountTransactions.Clear();
        Sessions.Clear();
        AccountSessions.Clear();
    }

    public Dictionary<string, object> GetStatistics()
    {
        DateTime now = DateTime.UtcNow;

        return new Dictionary<string, object>
        {
            ["TotalAccounts"] = Accounts.Count,
            ["TotalTransactions"] = Transactions.Count,
            ["TotalSessions"] = Sessions.Count,
            ["ActiveSessions"] = Sessions.Values.Count(s => s.IsActive),
            ["ExpiredSessions"] = Sessions.Values.Count(s => !s.IsActive || s.ExpiresAt < now),
            ["ActiveUserSessions"] = Sessions.Values.Count(s => s.IsActive && s.Type == 0), // User = 0
            ["ActiveAdminSessions"] = Sessions.Values.Count(s => s.IsActive && s.Type == 1), // Admin = 1
        };
    }

    private InMemoryDatabase()
    {
        InitializeSystemData();
    }

    private void InitializeSystemData()
    {
        var systemAccount = new AccountModel
        {
            Id = SystemAccountId,
            AccountNumber = "SYSTEM",
            PinHash = string.Empty,
            BalanceAmount = 0,
            BalanceCurrency = "RUB",
            UserId = null,
            CreatedAt = DateTime.UtcNow,
        };

        Accounts.TryAdd(SystemAccountId, systemAccount);
        AccountNumberIndex.TryAdd("SYSTEM", SystemAccountId);
    }
}