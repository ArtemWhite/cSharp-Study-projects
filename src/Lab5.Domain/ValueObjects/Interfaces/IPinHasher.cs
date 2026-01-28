namespace Lab5.Domain.ValueObjects.Interfaces;

public interface IPinHasher
{
    string Hash(string plainPin);

    bool Verify(string plainPin, string hashedPin);
}