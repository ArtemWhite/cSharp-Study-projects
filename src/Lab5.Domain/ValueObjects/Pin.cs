using Lab5.Domain.ValueObjects.Interfaces;

namespace Lab5.Domain.ValueObjects;

public sealed record Pin
{
    private const int MinLength = 4;

    private const int MaxLength = 8;

    public string HashedValue { get; }

    private string MaskedValue => "****";

    private Pin(string hashedValue)
    {
        HashedValue = hashedValue ?? throw new ArgumentNullException(nameof(hashedValue));
    }

    public static Pin Create(string plainPin, IPinHasher pinHasher)
    {
        Validate(plainPin);
        string hashedValue = pinHasher.Hash(plainPin);
        return new Pin(hashedValue);
    }

    public static Pin FromHash(string hashedPin)
    {
        if (string.IsNullOrWhiteSpace(hashedPin))
            throw new ArgumentException("Hashed PIN cannot be null or empty", nameof(hashedPin));

        return new Pin(hashedPin);
    }

    public bool Verify(string plainPin, IPinHasher pinHasher)
    {
        try
        {
            Validate(plainPin);
            return pinHasher.Verify(plainPin, HashedValue);
        }
        catch
        {
            return false;
        }
    }

    public override string ToString() => MaskedValue;

    private static void Validate(string pin)
    {
        if (string.IsNullOrWhiteSpace(pin))
            throw new ArgumentException("PIN cannot be null or empty", nameof(pin));

        if (pin.Length < MinLength || pin.Length > MaxLength)
            throw new ArgumentException($"PIN must be between {MinLength} and {MaxLength} characters", nameof(pin));
    }
}