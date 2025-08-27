using Jahesh.SmartWallet.Domain.Common;
using Jahesh.SmartWallet.Domain.WalletAggregateRoot;
using Jahesh.SmartWallet.UnitTests.Helper;

namespace Jahesh.SmartWallet.UnitTests;

public class PurchaseTests
{
    //Purchase_SourcePocketMustHavePurchaseOutPermission

    [Fact]
    public void Purchase_WhenSourcePocketDoesntHaveEnoughBalance_ShouldFail()
    {
        //Arrange
        var wallet = WalletFactory.CreateWallet();
        WalletFactory.Deposit(wallet, 100);
        var purchaseMoney = Money.Create(200, Currency.IRR).Value;

        //Act
        var purchaseResult = wallet.PurchaseOut(purchaseMoney,
            StaticValues.WalletStatic.ReferenceId,
            StaticValues.WalletStatic.Description,
            StaticValues.WalletStatic.TrackingId);

        //Assert
        purchaseResult.IsError.Should().BeTrue();
        purchaseResult.FirstError.Code.Should().Be(PocketErrors.InsufficientFunds);
    }

    //Todo: purchase out is not available from business wallets
    //Todo: purchase in is not available for personal wallets
    //Todo: validate purchase policies on wallet
    //Todo: Purchase_WhenSourcePocketDoesntHavePermission_ShouldFail
    //Todo: Purchase_WhenTargetPocketDoesntHavePermission_ShouldFail
}