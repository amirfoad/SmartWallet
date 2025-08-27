using Jahesh.SmartWallet.Domain.WalletAggregateRoot;

namespace Jahesh.SmartWallet.Domain.Contracts.Repositories;

public interface IWalletRepository
: IRepository<Wallet>
{
    Task<bool> IsUserUnique(string userUniqueId, string ownerId, string currencyCode,
        CancellationToken cancellationToken);

    Task<Wallet?> GetByUserUniqueId(string uniqueId, CancellationToken cancellationToken);
}