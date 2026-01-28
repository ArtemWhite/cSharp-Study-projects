namespace Lab5.Domain.ValueObjects.Interfaces;

public interface IMoney
{
    decimal Amount { get; }

    string Currency { get; }

    IMoney Add(IMoney other);

    IMoney Subtract(IMoney other);

    bool IsLessThan(IMoney other);

    bool IsGreaterThan(IMoney other);
}