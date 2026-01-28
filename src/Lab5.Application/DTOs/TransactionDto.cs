using Lab5.Domain.Entities;
using Lab5.Domain.ValueObjects.EnumTypes;

namespace Lab5.Application.DTOs;

public class TransactionDto
{
    public Guid Id { get; set; }

    public Guid AccountId { get; set; }

    public TransactionType Type { get; set; }

    public decimal Amount { get; set; }

    public string Currency { get; set; } = string.Empty;

    public decimal BalanceAfter { get; set; }

    public string Description { get; set; } = string.Empty;

    public DateTime Timestamp { get; set; }

    public static TransactionDto FromEntity(Transaction transaction)
    {
        return new TransactionDto
        {
            Id = transaction.Id,
            AccountId = transaction.AccountId,
            Type = transaction.Type,
            Amount = transaction.Amount.Amount,
            Currency = transaction.Amount.Currency,
            BalanceAfter = transaction.BalanceAfter.Amount,
            Description = transaction.Description,
            Timestamp = transaction.Timestamp,
        };
    }
}