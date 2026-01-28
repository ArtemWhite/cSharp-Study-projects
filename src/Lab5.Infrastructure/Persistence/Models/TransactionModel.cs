namespace Lab5.Infrastructure.Persistence.Models;

public class TransactionModel
{
    public Guid Id { get; set; }

    public Guid AccountId { get; set; }

    public int Type { get; set; }

    public decimal AmountAmount { get; set; }

    public string AmountCurrency { get; set; } = string.Empty;

    public decimal BalanceAfterAmount { get; set; }

    public string BalanceAfterCurrency { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public DateTime Timestamp { get; set; }
}