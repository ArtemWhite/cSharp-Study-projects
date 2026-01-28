using Lab5.Domain.ValueObjects.Interfaces;

namespace Lab5.Domain.ValueObjects;

public record Money : IMoney
{
    public decimal Amount { get; }

    public string Currency { get; }

    public Money(decimal amount, string currency)
    {
        if (amount < 0)
            throw new ArgumentException("Amount cannot be negative", nameof(amount));
        if (string.IsNullOrWhiteSpace(currency))
            throw new ArgumentException("Currency cannot be null or empty", nameof(currency));

        Amount = amount;
        Currency = currency;
    }

    public Money Add(Money other)
    {
        ValidateSameCurrency(other);
        return new Money(Amount + other.Amount, Currency);
    }

    public Money Subtract(Money other)
    {
        ValidateSameCurrency(other);
        return new Money(Amount - other.Amount, Currency);
    }

    public bool IsLessThan(Money other)
    {
        ValidateSameCurrency(other);
        return Amount < other.Amount;
    }

    public bool IsGreaterThan(Money other)
    {
        ValidateSameCurrency(other);
        return Amount > other.Amount;
    }

    IMoney IMoney.Add(IMoney other)
    {
        return Add((Money)other);
    }

    IMoney IMoney.Subtract(IMoney other)
    {
        return Subtract((Money)other);
    }

    bool IMoney.IsLessThan(IMoney other)
    {
        return IsLessThan((Money)other);
    }

    bool IMoney.IsGreaterThan(IMoney other)
    {
        return IsGreaterThan((Money)other);
    }

    private void ValidateSameCurrency(Money other)
    {
        if (Currency != other.Currency)
            throw new InvalidOperationException($"Currencies don't match: {Currency} != {other.Currency}");
    }

    public override string ToString()
    {
        return $"{Amount:N2} {Currency}";
    }
}