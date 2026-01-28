using Lab5.Domain.Entities;
using Lab5.Domain.ValueObjects.Interfaces;

namespace Lab5.Domain.ValueObjects;

public class User : IUser
{
    public Guid Id { get; private set; }

    public string FirstName { get; private set; }

    public string LastName { get; private set; }

    public string? Patronymic { get; private set; }

    public string Email { get; private set; }

    public string PhoneNumber { get; private set; }

    public DateTime DateOfBirth { get; private set; }

    public DateTime CreatedAt { get; private set; }

    public IReadOnlyList<Account> Accounts => AccountsList.AsReadOnly();

    private List<Account> AccountsList { get; }

    public User(string firstName, string lastName, string email, string phoneNumber)
    {
        Id = Guid.NewGuid();
        FirstName = firstName;
        LastName = lastName;
        Email = email;
        PhoneNumber = phoneNumber;
        CreatedAt = DateTime.UtcNow;
        AccountsList = new List<Account>();
    }

    public static User Create(string firstName, string lastName, string email, string phoneNumber)
    {
        if (string.IsNullOrWhiteSpace(firstName))
            throw new ArgumentException("First name is required", nameof(firstName));
        if (string.IsNullOrWhiteSpace(lastName))
            throw new ArgumentException("Last name is required", nameof(lastName));
        if (string.IsNullOrWhiteSpace(email))
            throw new ArgumentException("Email is required", nameof(email));

        return new User(firstName, lastName, email, phoneNumber);
    }

    public void AddAccount(Account account)
    {
        AccountsList.Add(account);
    }
}