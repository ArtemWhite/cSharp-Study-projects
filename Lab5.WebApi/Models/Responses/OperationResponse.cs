namespace Lab5.WebApi.Models.Responses;

public class OperationResponse
{
    public Guid OperationId { get; set; }

    public string AccountNumber { get; set; } = string.Empty;

    public string OperationType { get; set; } = string.Empty;

    public decimal Amount { get; set; }

    public DateTime Timestamp { get; set; }

    public decimal BalanceAfter { get; set; }
}