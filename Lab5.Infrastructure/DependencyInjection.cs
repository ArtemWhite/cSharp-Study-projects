using Itmo.ObjectOrientedProgramming.Lab5.Abstractions.Strategies;
using Itmo.ObjectOrientedProgramming.Lab5.ValueObjects.Interfaces;
using Lab5.Application.Interfaces;
using Lab5.Application.Services;
using Lab5.Application.ServicesInterfaces;
using Lab5.Application.Strategies;
using Lab5.Infrastructure.Persistence.Repositories.MemoryDataBase;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Lab5.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddSingleton<IAccountRepository, InMemoryAccountRepository>();
        services.AddSingleton<ITransactionRepository, InMemoryTransactionRepository>();
        services.AddSingleton<ISessionRepository, InMemorySessionRepository>();

        services.AddScoped<IAccountService, AccountService>();
        services.AddScoped<ITransactionService, TransactionService>();

        services.AddScoped<IPinValidationStrategy, BasicPinValidationStrategy>();
        services.AddScoped<IPinHasher, PinHasher>();

        var sessionDurationMinutes = configuration.GetValue("SessionSettings:DurationMinutes", 30);
        var adminPassword = configuration.GetValue<string>("SessionSettings:AdminPassword", "admin123");

        services.AddScoped<ISessionService>(provider =>
        {
            var sessionRepo = provider.GetRequiredService<ISessionRepository>();
            var accountRepo = provider.GetRequiredService<IAccountRepository>();
            var transactionService = provider.GetRequiredService<ITransactionService>();
            var pinHasher = provider.GetRequiredService<IPinHasher>();

            return new SessionService(
                sessionRepo,
                accountRepo,
                transactionService,
                pinHasher,
                TimeSpan.FromMinutes((long)sessionDurationMinutes),
                adminPassword);
        });

        return services;
    }
}