using Lab5.Domain.ValueObjects;
using Lab5.Domain.ValueObjects.EnumTypes;

namespace Lab5.Domain.Entities;

public class Transaction
{
    public Guid Id { get; }

    public Guid AccountId { get; }

    public TransactionType Type { get; }

    public Money Amount { get; }

    public Money BalanceAfter { get; }

    public string Description { get; }

    public DateTime Timestamp { get; }

    private Transaction(
        Guid id,
        Guid accountId,
        TransactionType type,
        Money amount,
        Money balanceAfter,
        string description,
        DateTime timestamp)
    {
        Id = id;
        AccountId = accountId;
        Type = type;
        Amount = amount ?? throw new ArgumentNullException(nameof(amount));
        BalanceAfter = balanceAfter ?? throw new ArgumentNullException(nameof(balanceAfter));
        Description = description ?? throw new ArgumentNullException(nameof(description));
        Timestamp = timestamp;
    }

    public static Transaction CreateDeposit(Guid accountId, Money amount, Money balanceAfter)
    {
        return new Transaction(
            id: Guid.NewGuid(),
            accountId: accountId,
            type: TransactionType.Deposit,
            amount: amount,
            balanceAfter: balanceAfter,
            description: $"Deposit: {amount}",
            timestamp: DateTime.UtcNow);
    }

    public static Transaction CreateWithdrawal(Guid accountId, Money amount, Money balanceAfter)
    {
        return new Transaction(
            id: Guid.NewGuid(),
            accountId: accountId,
            type: TransactionType.Withdrawal,
            amount: amount,
            balanceAfter: balanceAfter,
            description: $"Withdrawal: {amount}",
            timestamp: DateTime.UtcNow);
    }

    public static Transaction CreateBalanceCheck(Guid accountId, Money currentBalance)
    {
        return new Transaction(
            id: Guid.NewGuid(),
            accountId: accountId,
            type: TransactionType.BalanceCheck,
            amount: new Money(0, currentBalance.Currency),
            balanceAfter: currentBalance,
            description: "Balance check",
            timestamp: DateTime.UtcNow);
    }

    public static Transaction CreateAccountCreation(Guid accountId, Money balanceAfter)
    {
        return new Transaction(
            id: Guid.NewGuid(),
            accountId: accountId,
            type: TransactionType.AccountCreation,
            amount: new Money(0, balanceAfter.Currency),
            balanceAfter: balanceAfter,
            description: "Account created",
            timestamp: DateTime.UtcNow);
    }

    public static Transaction CreatePinChange(Guid accountId, Money balanceAfter)
    {
        return new Transaction(
            id: Guid.NewGuid(),
            accountId: accountId,
            type: TransactionType.PinChange,
            amount: new Money(0, balanceAfter.Currency),
            balanceAfter: balanceAfter,
            description: "PIN changed",
            timestamp: DateTime.UtcNow);
    }

    public static Transaction CreatePinVerification(Guid accountId, Money balanceAfter)
    {
        return new Transaction(
            id: Guid.NewGuid(),
            accountId: accountId,
            type: TransactionType.PinVerification,
            amount: new Money(0, balanceAfter.Currency),
            balanceAfter: balanceAfter,
            description: "PIN verification",
            timestamp: DateTime.UtcNow);
    }

    public static Transaction CreateSessionCreated(Guid accountId, Money balanceAfter)
    {
        return new Transaction(
            id: Guid.NewGuid(),
            accountId: accountId,
            type: TransactionType.SessionCreated,
            amount: new Money(0, balanceAfter.Currency),
            balanceAfter: balanceAfter,
            description: "Session created",
            timestamp: DateTime.UtcNow);
    }

    public static Transaction CreateAdminSessionCreated(Guid accountId, Money balanceAfter)
    {
        return new Transaction(
            id: Guid.NewGuid(),
            accountId: accountId,
            type: TransactionType.AdminSessionCreated,
            amount: new Money(0, balanceAfter.Currency),
            balanceAfter: balanceAfter,
            description: "Admin session created",
            timestamp: DateTime.UtcNow);
    }

    public static Transaction CreateSessionTerminated(Guid accountId, Money balanceAfter)
    {
        return new Transaction(
            id: Guid.NewGuid(),
            accountId: accountId,
            type: TransactionType.SessionTerminated,
            amount: new Money(0, balanceAfter.Currency),
            balanceAfter: balanceAfter,
            description: "Session terminated",
            timestamp: DateTime.UtcNow);
    }

    public static Transaction FromPersistence(
        Guid id,
        Guid accountId,
        TransactionType type,
        Money amount,
        Money balanceAfter,
        string description,
        DateTime timestamp)
    {
        return new Transaction(id, accountId, type, amount, balanceAfter, description, timestamp);
    }

    public string GetFormattedTransaction()
    {
        string time = Timestamp.ToString("yyyy-MM-dd HH:mm:ss");
        string amountSign = Type switch
        {
            TransactionType.Deposit => "+",
            TransactionType.Withdrawal => "-",
            TransactionType.BalanceCheck => throw new NotImplementedException(),
            TransactionType.TransferIn => throw new NotImplementedException(),
            TransactionType.TransferOut => throw new NotImplementedException(),
            TransactionType.AccountCreation => throw new NotImplementedException(),
            TransactionType.PinChange => throw new NotImplementedException(),
            TransactionType.PinVerification => throw new NotImplementedException(),
            TransactionType.SessionCreated => throw new NotImplementedException(),
            TransactionType.AdminSessionCreated => throw new NotImplementedException(),
            TransactionType.SessionTerminated => throw new NotImplementedException(),
            _ => string.Empty,
        };

        return $"{time} | {Type,-20} | {amountSign}{Amount,-10} | Balance: {BalanceAfter} | {Description}";
    }

    public override string ToString()
    {
        return $"{Type} | {Amount} | {Timestamp:yyyy-MM-dd HH:mm:ss} | {Description}";
    }
}