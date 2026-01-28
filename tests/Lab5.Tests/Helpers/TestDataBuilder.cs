using Lab5.Domain.Entities;
using Lab5.Domain.ValueObjects;
using NSubstitute;

namespace Itmo.ObjectOrientedProgramming.Lab5.Tests.Helpers;

public static class TestDataBuilder
{
    public static Account CreateAccount(
        Guid? id = null,
        string accountNumber = "12345678",
        decimal balance = 1000m,
        string pin = "1234")
    {
        global::Lab5.Domain.ValueObjects.Interfaces.IPinHasher pinHasher = Substitute.For<global::Lab5.Domain.ValueObjects.Interfaces.IPinHasher>();
        pinHasher.Hash(pin).Returns($"hashed_{pin}");

        return Account.Create(
            id ?? Guid.NewGuid(),
            AccountNumber.Create(accountNumber),
            $"hashed_{pin}",
            new Money(balance, "RUB"));
    }

    public static Session CreateUserSession(Guid accountId, bool isActive = true)
    {
        var session = Session.CreateUserSession(accountId, TimeSpan.FromMinutes(30));

        if (!isActive)
        {
            session = Session.FromPersistence(
                session.Id,
                session.AccountId,
                session.Type,
                session.CreatedAt,
                session.ExpiresAt,
                isActive: false);
        }

        return session;
    }

    public static Session CreateAdminSession(bool isActive = true)
    {
        var session = Session.CreateAdminSession("admin123", TimeSpan.FromMinutes(30));

        if (!isActive)
        {
            session = Session.FromPersistence(
                session.Id,
                session.AccountId,
                session.Type,
                session.CreatedAt,
                session.ExpiresAt,
                isActive: false);
        }

        return session;
    }
}