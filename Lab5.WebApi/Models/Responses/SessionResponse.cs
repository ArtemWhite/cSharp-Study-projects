namespace Lab5.WebApi.Models.Responses;

public class SessionResponse
{
    public Guid SessionId { get; set; }

    public DateTime CreatedAt { get; set; }

    public bool IsAdmin { get; set; }

    public string? AccountNumber { get; set; }
}