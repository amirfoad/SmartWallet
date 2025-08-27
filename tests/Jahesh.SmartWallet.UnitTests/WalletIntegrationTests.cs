namespace Jahesh.SmartWallet.UnitTests;

public class WalletIntegrationTests
{
    //[Fact]
    //public void WalletWithdraw_WhenSourceDoesntHaveWithdrawPermission_ShouldFail()
    //{
    //    //Arrange
    //    var wallet = WalletFactory.CreateWallet();
    //    var money = Money.Create(1000, Currency.IRR).Value;

    //    //Act
    //    var withdrawResult = wallet.Withdraw(money,
    //        StaticValues.WalletStatic.ReferenceId,
    //        StaticValues.WalletStatic.Description,
    //        StaticValues.WalletStatic.TrackingId);

    //    //Assert
    //    withdrawResult.IsError.Should().BeTrue();
    //    withdrawResult.FirstError.Code.Should().Be(WalletErrors.WithdrawNotAllowed);
    //}

    //[Fact]
    //public void WalletDeposit_WhenDestinationDoesntHaveDepositPermission_ShouldFail()
    //{
    //    //Arrange
    //    var wallet = WalletFactory.CreateWallet();
    //    var money = Money.Create(1000, Currency.IRR).Value;

    //    //Act
    //    var depositResult = wallet.Deposit(money,
    //        StaticValues.WalletStatic.ReferenceId,
    //        StaticValues.WalletStatic.Description,
    //        StaticValues.WalletStatic.TrackingId);

    //    //Assert
    //    depositResult.IsError.Should().BeTrue();
    //    depositResult.FirstError.Code.Should().Be(WalletErrors.DepositNotAllowed);
    //}
    //[Fact]
    //public void WalletTransferIn_WhenDestinationDoesntHaveTransferInPermission_ShouldFail()
    //{
    //    //Arrange
    //    var wallet = WalletFactory.CreateWallet();
    //    var money = Money.Create(1000, Currency.IRR).Value;

    //    //Act
    //    var transferInResult = wallet.TransferIn(money,
    //        StaticValues.WalletStatic.ReferenceId,
    //        StaticValues.WalletStatic.Description,
    //        StaticValues.WalletStatic.TrackingId);

    //    //Assert
    //    transferInResult.IsError.Should().BeTrue();
    //    transferInResult.FirstError.Code.Should().Be(WalletErrors.TransferInNotAllowed);
    //}
    //[Fact]
    //public void WalletTransferOut_WhenSourceDoesntHaveTransferOutPermission_ShouldFail()
    //{
    //    //Arrange
    //    var wallet = WalletFactory.CreateWallet();
    //    var money = Money.Create(1000, Currency.IRR).Value;

    //    //Act
    //    var transferOutResult = wallet.Deposit(money,
    //        StaticValues.WalletStatic.ReferenceId,
    //        StaticValues.WalletStatic.Description,
    //        StaticValues.WalletStatic.TrackingId);

    //    //Assert
    //    transferOutResult.IsError.Should().BeTrue();
    //    transferOutResult.FirstError.Code.Should().Be(WalletErrors.TransferOutNotAllowed);
    //}

    //Todo: after any withdraw or deposit a transaction should be created
    //Todo: test for transaction creation
    //Todo: after any withdraw or deposit UpdateAt should be updated
    //Todo: test CreatedAt and UpdatedAt for wallet and pocket
}