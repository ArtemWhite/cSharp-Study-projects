namespace Lab5.WebApi.Models.Requests;

public class CreateSessionRequest
{
    public string? AccountNumber { get; set; }

    public string? PinCode { get; set; }

    public string? AdminPassword { get; set; }

    public bool IsAdmin { get; set; }
}