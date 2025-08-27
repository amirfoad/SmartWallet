using Jahesh.SmartWallet.Application.Contracts.Services;
using Jahesh.SmartWallet.Application.Handlers;
using Jahesh.SmartWallet.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace Jahesh.SmartWallet.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<ITransactionService, TransactionService>();
        services.AddScoped<IPolicyItemValueValidator, PolicyItemValueValidator>();

        services.AddMediator(options =>
        {
            options.ServiceLifetime = ServiceLifetime.Scoped;
            options.Namespace = "Jahesh.SmartWallet.Application";
        });

        //Config chain
        services.AddScoped<DestinationWalletExistsChainHandler>();
        services.AddScoped<PurchaseInWalletExistsChainHandler>();
        services.AddScoped<PolicyHandler>();
        services.AddScoped<TransferDestinationPolicyHandler>();
        services.AddScoped<SourceWalletExistsChainHandler>();
        services.AddScoped<TransactionHandler>();
        services.AddScoped<TransactionIdChainHandler>();
        services.AddScoped<WalletTrackingIdHandler>();
        return services;
    }
}