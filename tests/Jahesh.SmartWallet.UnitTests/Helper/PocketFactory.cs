using Jahesh.SmartWallet.Domain.Common;
using Jahesh.SmartWallet.Domain.WalletAggregateRoot;

namespace Jahesh.SmartWallet.UnitTests.Helper;

public static class PocketFactory
{
    public static Pocket CreatePocket(Guid? id = null, Money? initialBalance = null) => Pocket.Create("Default", StaticValues.PolicyStatic.PersonalWalletPolicyId, false, initialBalance, id).Value;
}