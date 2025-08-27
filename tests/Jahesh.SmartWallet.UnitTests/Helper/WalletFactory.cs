using Jahesh.SmartWallet.Domain.Common;
using Jahesh.SmartWallet.Domain.WalletAggregateRoot;

namespace Jahesh.SmartWallet.UnitTests.Helper;

public static class WalletFactory
{
    public static Wallet CreateWallet(Guid? id = null,
        Guid? defaultPocketId = null)
    {
        var wallet = Wallet.Create(
            StaticValues.UserStatic.UserUniqueId,
            StaticValues.UserStatic.OwnerId,
            StaticValues.PolicyStatic.PersonalWalletPolicyId,
            StaticValues.CurrencyStatic.IRR,
            id,
            defaultPocketId);
        if (wallet.IsError)
            throw new Exception(wallet.FirstError.Description);
        return wallet.Value;
    }

    public static void Deposit(Wallet wallet, decimal amount, Guid? pocketId = null)
    {
        var deposit = wallet.Deposit(
            money: Money.Create(amount, Currency.IRR).Value,
            referenceId: StaticValues.WalletStatic.ReferenceId,
            description: StaticValues.WalletStatic.Description,
            trackingId: StaticValues.WalletStatic.TrackingId,
            pocketId
        );
        if (deposit.IsError)
            throw new Exception(deposit.FirstError.Description);
    }
}