using Lab5.Domain.ValueObjects;

namespace Lab5.Application.DTOs;

public record BalanceDto
{
    public decimal Amount { get; init; }

    public string Currency { get; init; } = string.Empty;

    public static BalanceDto Create(decimal amount, string currency)
    {
        return new BalanceDto
        {
            Amount = amount,
            Currency = currency,
        };
    }

    public static BalanceDto FromMoney(Money money)
    {
        return new BalanceDto
        {
            Amount = money.Amount,
            Currency = money.Currency,
        };
    }

    public Money ToMoney()
    {
        return new Money(Amount, Currency);
    }

    public override string ToString()
    {
        return $"{Amount} {Currency}";
    }
}