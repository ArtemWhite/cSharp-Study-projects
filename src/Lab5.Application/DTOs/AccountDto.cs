using Lab5.Domain.Entities;

namespace Lab5.Application.DTOs;

public class AccountDto
{
    public Guid Id { get; set; }

    public string AccountNumber { get; set; } = string.Empty;

    public decimal Balance { get; set; }

    public string Currency { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public static AccountDto FromEntity(Account account)
    {
        return new AccountDto
        {
            Id = account.Id,
            AccountNumber = account.Number.Value,
            Balance = account.Balance.Amount,
            Currency = account.Balance.Currency,
            CreatedAt = account.CreatedAt,
        };
    }
}