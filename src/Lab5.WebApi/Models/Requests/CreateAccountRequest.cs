namespace Lab5.WebApi.Models.Requests;

public class CreateAccountRequest
{
    public string PinCode { get; set; } = string.Empty;

    public decimal InitialBalance { get; set; }
}