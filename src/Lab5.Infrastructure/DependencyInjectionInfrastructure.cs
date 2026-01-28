using Lab5.Application.Interfaces;
using Lab5.Application.Services;
using Lab5.Application.ServicesInterfaces;
using Lab5.Application.Settings;
using Lab5.Domain.ValueObjects.Interfaces;
using Lab5.Infrastructure.Persistence.Repositories.MemoryDataBase;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Lab5.Infrastructure;

public static class DependencyInjectionInfrastructure
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddSingleton<IAccountRepository, InMemoryAccountRepository>();
        services.AddSingleton<ITransactionRepository, InMemoryTransactionRepository>();
        services.AddSingleton<ISessionRepository, InMemorySessionRepository>();

        services.AddScoped<IAccountService, AccountService>();
        services.AddScoped<ISessionService>(provider =>
        {
            ISessionRepository sessionRepo = provider.GetRequiredService<ISessionRepository>();
            IAccountRepository accountRepo = provider.GetRequiredService<IAccountRepository>();
            ITransactionService transactionService = provider.GetRequiredService<ITransactionService>();
            IPinHasher pinHasher = provider.GetRequiredService<IPinHasher>();
            SessionSettings settings = provider.GetRequiredService<SessionSettings>();

            return new SessionService(
                sessionRepo,
                accountRepo,
                transactionService,
                pinHasher,
                TimeSpan.FromMinutes(settings.DurationMinutes),
                settings.AdminPassword);
        });

        return services;
    }
}