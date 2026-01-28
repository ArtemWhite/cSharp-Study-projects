using Lab5.Application.Services;
using Lab5.Application.ServicesInterfaces;
using Lab5.Application.Settings;
using Lab5.Domain.Abstractions.Strategies;
using Lab5.Domain.ValueObjects.Interfaces;
using Microsoft.Extensions.DependencyInjection;

namespace Lab5.Application;

public static class DependencyInjectionApplication
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<ITransactionService, TransactionService>();
        services.AddScoped<IBankOperationsService, BankOperationsService>();

        services.AddScoped<IPinValidationStrategy, Strategies.BasicPinValidationStrategy>();
        services.AddSingleton<IPinHasher, PinHasher>();

        services.AddSingleton(CreateSessionSettings);

        return services;
    }

    private static SessionSettings CreateSessionSettings(IServiceProvider provider)
    {
        Microsoft.Extensions.Configuration.IConfiguration configuration =
            provider.GetRequiredService<Microsoft.Extensions.Configuration.IConfiguration>();

        return new SessionSettings
        {
            AdminPassword = configuration["SessionSettings:AdminPassword"] ?? "admin123",
            DurationMinutes = int.TryParse(configuration["SessionSettings:DurationMinutes"], out int minutes)
                ? minutes
                : 30,
        };
    }
}