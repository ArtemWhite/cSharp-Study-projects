using Lab5.Domain.ValueObjects;

namespace Lab5.Domain.Entities;

public class Account
{
    public Guid Id { get; }

    public AccountNumber Number { get; }

    public string PinHash { get; }

    public Money Balance { get; }

    public Guid? UserId { get; }

    public DateTime CreatedAt { get; }

    private Account(
        Guid id,
        AccountNumber number,
        string pinHash,
        Money balance,
        Guid? userId,
        DateTime createdAt)
    {
        Id = id;
        Number = number;
        PinHash = pinHash;
        Balance = balance;
        UserId = userId;
        CreatedAt = createdAt;
    }

    public static Account Create(
        Guid id,
        AccountNumber number,
        string pinHash,
        Money balance,
        Guid? userId = null)
    {
        return new Account(
            id,
            number,
            pinHash,
            balance,
            userId,
            DateTime.UtcNow);
    }

    public static Account FromPersistence(
        Guid id,
        AccountNumber number,
        string pinHash,
        Money balance,
        Guid? userId,
        DateTime createdAt)
    {
        return new Account(id, number, pinHash, balance, userId, createdAt);
    }

    public Account WithBalance(Money newBalance)
    {
        return new Account(Id, Number, PinHash, newBalance, UserId, CreatedAt);
    }

    public Account WithPinHash(string newPinHash)
    {
        return new Account(Id, Number, newPinHash, Balance, UserId, CreatedAt);
    }
}