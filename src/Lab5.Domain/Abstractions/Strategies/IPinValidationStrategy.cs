namespace Lab5.Domain.Abstractions.Strategies;

public interface IPinValidationStrategy
{
    ValidationResult Validate(string pin);
}

public record ValidationResult(bool IsValid, string? ErrorMessage = null);