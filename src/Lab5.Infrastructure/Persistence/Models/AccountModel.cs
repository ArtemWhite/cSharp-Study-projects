namespace Lab5.Infrastructure.Persistence.Models;

public class AccountModel
{
    public Guid Id { get; set; }

    public string AccountNumber { get; set; } = string.Empty;

    public string PinHash { get; set; } = string.Empty;

    public decimal BalanceAmount { get; set; }

    public string BalanceCurrency { get; set; } = string.Empty;

    public Guid? UserId { get; set; }

    public DateTime CreatedAt { get; set; }
}