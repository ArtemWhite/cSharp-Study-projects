namespace Lab5.WebApi.Models.Responses;

public class AccountResponse
{
    public string? AccountNumber { get; set; } = string.Empty;

    public decimal Balance { get; set; }

    public DateTime CreatedAt { get; set; }
}