namespace Lab5.Domain.ValueObjects;

public sealed record AccountNumber
{
    public string Value { get; }

    private AccountNumber(string value)
    {
        Value = value ?? throw new ArgumentNullException(nameof(value));
    }

    public static AccountNumber Create(string accountNumber)
    {
        if (string.IsNullOrEmpty(accountNumber))
            throw new ArgumentException("Value cannot be null or empty.", nameof(accountNumber));

        return new AccountNumber(accountNumber);
    }

    public override string ToString()
    {
        return Value;
    }
}