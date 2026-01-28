using Lab5.Domain.Abstractions.Strategies;

namespace Lab5.Application.Strategies;

public class BasicPinValidationStrategy : IPinValidationStrategy
{
    private const int MinLength = 4;
    private const int MaxLength = 8;

    public ValidationResult Validate(string pin)
    {
        if (string.IsNullOrWhiteSpace(pin))
            return new ValidationResult(false, "PIN cannot be null or empty");

        if (pin.Length < MinLength || pin.Length > MaxLength)
            return new ValidationResult(false, $"PIN must be between {MinLength} and {MaxLength} characters");

        if (!pin.All(char.IsDigit))
            return new ValidationResult(false, "PIN must contain only digits");

        return new ValidationResult(true);
    }
}