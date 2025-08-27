using Jahesh.SmartWallet.Domain.Contracts.Repositories;
using Jahesh.SmartWallet.Domain.PolicyAggregate;

namespace Jahesh.SmartWallet.Persistence.Repositories;

public class PolicyRepository :
    Repository<Policy>, IPolicyRepository
{
    public PolicyRepository(SmartWalletDbContext dbContext) : base(dbContext)
    {
    }
}