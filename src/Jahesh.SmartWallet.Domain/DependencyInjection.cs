using Jahesh.SmartWallet.Domain.Contracts;
using Jahesh.SmartWallet.Domain.DomainEvents;
using Jahesh.SmartWallet.Domain.Services;
using Jahesh.SmartWallet.Domain.Services.EventHandlers;
using Microsoft.Extensions.DependencyInjection;

namespace Jahesh.SmartWallet.Domain;

public static class DependencyInjection
{
    public static IServiceCollection AddDomainServices(this IServiceCollection services)
    {
        services.AddScoped<IDomainEventHandler<WalletTransactionEvent>, WalletTransactionEventHandler>();

        //Services
        services.AddScoped<IPolicyRule, GroupPermissionValidatorService>();
        services.AddScoped<IPolicyRule, MinimumAmountValidatorService>();
        services.AddScoped<IPolicyRule, MaximumAmountValidatorService>();
        services.AddScoped<IPolicyValidatorService, PolicyValidatorService>();
        services.AddScoped<IPolicyValidatorStrategy, PolicyValidatorStrategy>();

        return services;
    }
}