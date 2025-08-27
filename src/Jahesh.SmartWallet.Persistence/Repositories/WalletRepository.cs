using Jahesh.SmartWallet.Domain.Contracts.Repositories;
using Jahesh.SmartWallet.Domain.WalletAggregateRoot;

namespace Jahesh.SmartWallet.Persistence.Repositories;

public class WalletRepository : Repository<Wallet>, IWalletRepository
{
    public WalletRepository(SmartWalletDbContext dbContext) : base(dbContext)
    {
    }

    public Task<Wallet?> GetByUserUniqueId(string userUniqueId, CancellationToken cancellationToken)
        => Entities.FirstOrDefaultAsync(w => w.UserUniqueId == userUniqueId, cancellationToken);

    public Task<bool> IsUserUnique(string userUniqueId, string ownerId, string currencyCode,
        CancellationToken cancellationToken)
        => TableNoTracking.AnyAsync(w => w.UserUniqueId == userUniqueId && w.OwnerId == ownerId && w.CurrencyCode == currencyCode,
            cancellationToken);
}