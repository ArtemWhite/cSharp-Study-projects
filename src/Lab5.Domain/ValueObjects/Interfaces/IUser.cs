using Lab5.Domain.Entities;

namespace Lab5.Domain.ValueObjects.Interfaces;

public interface IUser
{
    Guid Id { get; }

    string FirstName { get; }

    string LastName { get; }

    string Email { get; }

    IReadOnlyList<Account> Accounts { get; }

    void AddAccount(Account account);
}