using Lab5.Domain.ValueObjects.Interfaces;
using System.Security.Cryptography;

namespace Lab5.Application.Services;

public class PinHasher : IPinHasher
{
    private const int Iterations = 100000;
    private const int HashSize = 32;

    public string Hash(string plainPin)
    {
        if (string.IsNullOrWhiteSpace(plainPin))
            throw new ArgumentException("PIN cannot be null or empty", nameof(plainPin));

        using var rfc2898 = new Rfc2898DeriveBytes(
            plainPin,
            saltSize: 16,
            iterations: Iterations,
            hashAlgorithm: HashAlgorithmName.SHA256);

        byte[] hash = rfc2898.GetBytes(HashSize);
        byte[] salt = rfc2898.Salt;

        return FormatHash(Iterations, salt, hash);
    }

    public bool Verify(string plainPin, string hashedPin)
    {
        if (string.IsNullOrWhiteSpace(plainPin) || string.IsNullOrWhiteSpace(hashedPin))
            return false;

        try
        {
            (int iterations, byte[] salt, byte[] expectedHash) = ParseHash(hashedPin);

            using var rfc2898 = new Rfc2898DeriveBytes(
                plainPin,
                salt,
                iterations,
                HashAlgorithmName.SHA256);

            byte[] actualHash = rfc2898.GetBytes(HashSize);

            return CryptographicOperations.FixedTimeEquals(actualHash, expectedHash);
        }
        catch
        {
            return false;
        }
    }

    private static string FormatHash(int iterations, byte[] salt, byte[] hash)
    {
        return $"{iterations}:{Convert.ToBase64String(salt)}:{Convert.ToBase64String(hash)}";
    }

    private static (int Iterations, byte[] Salt, byte[] Hash) ParseHash(string hashedPin)
    {
        string[] parts = hashedPin.Split(':');

        if (parts.Length != 3)
            throw new FormatException("Invalid hash format");

        if (!int.TryParse(parts[0], out int iterations))
            throw new FormatException("Invalid iteration count");

        byte[] salt = Convert.FromBase64String(parts[1]);
        byte[] hash = Convert.FromBase64String(parts[2]);

        return (iterations, salt, hash);
    }
}