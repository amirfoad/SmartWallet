using Jahesh.SmartWallet.Domain.Contracts;
using Jahesh.SmartWallet.Domain.Contracts.Repositories;
using Jahesh.SmartWallet.Persistence.Repositories;
using Jahesh.SmartWallet.Persistence.Services.EventHandlers;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Jahesh.SmartWallet.Persistence
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddPersistence(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddDbContext<SmartWalletDbContext>(options =>
                options.UseSqlServer(configuration.GetConnectionString("SqlConnection")));
            services.AddScoped<IDomainEventDispatcher, DomainEventDispatcher>();
            services.AddScoped<IWalletRepository, WalletRepository>();
            services.AddScoped<ITransactionRepository, TransactionRepository>();
            services.AddScoped<IPolicyRepository, PolicyRepository>();

            // Register as IPipelineBehavior<,> in either case
            //services.AddScoped(typeof(IPipelineBehavior<,>), typeof(DbContextBehavior<,>));
            return services;
        }
    }
}