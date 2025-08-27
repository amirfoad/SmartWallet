using Jahesh.SmartWallet.Domain.Common;
using Jahesh.SmartWallet.Domain.Transaction;
using Jahesh.SmartWallet.Domain.WalletAggregateRoot;
using Jahesh.SmartWallet.UnitTests.Helper;

namespace Jahesh.SmartWallet.UnitTests;

public class WalletTest
{
    [Fact]
    public void Wallet_WhenCreate_ShouldHaveValidId()
    {
        //Arrange & Act
        var wallet = WalletFactory.CreateWallet();

        //Assert
        wallet.Id.Should().NotBeEmpty();
    }

    [Fact]
    public void Wallet_WhenCreate_ShouldHaveDefaultPocket()
    {
        // Arrange & Act
        var wallet = WalletFactory.CreateWallet();

        // Assert
        wallet.GetPockets().Should().NotBeEmpty();
        wallet.GetPockets().Count.Should().Be(1);
    }

    [Fact]
    public void Wallet_WhenDepositWithoutPocketId_ShouldDepositToDefaultPocket()
    {
        // Arrange
        var wallet = WalletFactory.CreateWallet(StaticValues.WalletStatic.WalletId,
            StaticValues.WalletStatic.DefaultPocketId);
        var defaultPocket = wallet.GetPocket(StaticValues.WalletStatic.DefaultPocketId);

        // Act
        var money = Money.Create(1000, defaultPocket!.Balance.CurrencyCode).Value;
        var result = wallet.Deposit(money,
            StaticValues.WalletStatic.ReferenceId,
            StaticValues.WalletStatic.Description,
            StaticValues.WalletStatic.TrackingId);

        // Assert
        result.IsError.Should().BeFalse();
        defaultPocket.Balance.Amount.Should().Be(1000);
    }

    [Fact]
    public void Wallet_WhenWithdrawWithoutPocketId_ShouldWithdrawFromDefaultPocket()
    {
        // Arrange
        var wallet = WalletFactory.CreateWallet(StaticValues.WalletStatic.WalletId);
        var defaultPocket = wallet.GetDefaultPocket();
        var money = Money.Create(500, defaultPocket!.Balance.CurrencyCode).Value;
        wallet.Deposit(money,
            StaticValues.WalletStatic.ReferenceId,
            StaticValues.WalletStatic.Description,
            StaticValues.WalletStatic.TrackingId);

        // Act
        var withdrawMoney = Money.Create(300, defaultPocket.Balance.CurrencyCode).Value;
        var result = wallet.Withdraw(withdrawMoney,
            StaticValues.WalletStatic.ReferenceId,
            StaticValues.WalletStatic.Description,
            StaticValues.WalletStatic.TrackingId);

        // Assert
        result.IsError.Should().BeFalse();
        defaultPocket.Balance.Amount.Should().Be(200);
    }

    /// <summary>
    /// Tests that transferring out money with different currencies fails.
    /// </summary>
    [Fact]
    public void Wallet_WhenTransferOutWithDifferentCurrencies_ShouldFail()
    {
        // Arrange
        var wallet = WalletFactory.CreateWallet();
        WalletFactory.Deposit(wallet, 500);

        // Act
        var transferMoney = Money.Create(200, "USD").Value; // Different currency on purpose
        var result = wallet.TransferOut(transferMoney,
            StaticValues.WalletStatic.ReferenceId,
            StaticValues.WalletStatic.Description,
            StaticValues.WalletStatic.TrackingId);

        // Assert
        result.IsError.Should().BeTrue();
        result.FirstError.Code.Should().Be(PocketErrors.CurrencyMismatch);
    }

    /// <summary>
    /// Tests that transferring in money with different currencies fails.
    /// </summary>
    [Fact]
    public void Wallet_WhenTransferInWithDifferentCurrencies_ShouldFail()
    {
        // Arrange
        var wallet = WalletFactory.CreateWallet();
        WalletFactory.Deposit(wallet, 500);

        // Act
        var transferMoney = Money.Create(200, "USD").Value; // Different currency on purpose
        var result = wallet.TransferIn(transferMoney,
            StaticValues.WalletStatic.ReferenceId,
            StaticValues.WalletStatic.Description,
            StaticValues.WalletStatic.TrackingId);

        // Assert
        result.IsError.Should().BeTrue();
        result.FirstError.Code.Should().Be(PocketErrors.CurrencyMismatch);
    }

    [Fact]
    public void Wallet_WhenTransferOut_ShouldReduceBalance()
    {
        // Arrange
        var senderWallet = WalletFactory.CreateWallet(StaticValues.WalletStatic.WalletId,
            StaticValues.WalletStatic.DefaultPocketId);
        var pocket = senderWallet.GetPocket(StaticValues.WalletStatic.DefaultPocketId);
        WalletFactory.Deposit(senderWallet, 1000, StaticValues.WalletStatic.DefaultPocketId);

        // Act
        var transferMoney = Money.Create(300, Currency.IRR).Value;
        var result = senderWallet.TransferOut(transferMoney,
            StaticValues.WalletStatic.ReferenceId,
            StaticValues.WalletStatic.Description,
            StaticValues.WalletStatic.TrackingId);

        // Assert
        result.IsError.Should().BeFalse();
        pocket!.Balance.Amount.Should().Be(700);
    }

    [Fact]
    public void Wallet_WhenTransferOutWithoutEnoughBalance_ShouldFail()
    {
        // Arrange
        var senderWallet = WalletFactory.CreateWallet();
        WalletFactory.Deposit(senderWallet, 200);

        // Act
        var transferMoney = Money.Create(500, Currency.IRR).Value;
        var result = senderWallet.TransferOut(transferMoney,
            StaticValues.WalletStatic.ReferenceId,
            StaticValues.WalletStatic.Description,
            StaticValues.WalletStatic.TrackingId);

        // Assert
        result.IsError.Should().BeTrue();
    }

    [Fact]
    public void Wallet_WhenTransferIn_ShouldIncreaseBalance()
    {
        // Arrange
        var receiverWallet = WalletFactory.CreateWallet(StaticValues.WalletStatic.WalletId,
                StaticValues.WalletStatic.DefaultPocketId);
        var pocket = receiverWallet.GetPocket(StaticValues.WalletStatic.DefaultPocketId);

        // Act
        var transferMoney = Money.Create(400, Currency.IRR).Value;
        var result = receiverWallet.TransferIn(transferMoney
            , StaticValues.WalletStatic.ReferenceId
            , StaticValues.WalletStatic.Description
            , StaticValues.WalletStatic.TrackingId
            , pocket!.Id);

        // Assert
        result.IsError.Should().BeFalse();
        pocket.Balance.Amount.Should().Be(400);
    }

    [Fact]
    public void Wallet_WhenTransferInWithDifferentCurrency_ShouldFail()
    {
        // Arrange
        var receiverWallet = WalletFactory.CreateWallet(StaticValues.WalletStatic.WalletId,
            StaticValues.WalletStatic.DefaultPocketId);
        var pocket = receiverWallet.GetPocket(StaticValues.WalletStatic.DefaultPocketId);

        // Act
        var transferMoney = Money.Create(300, "USD").Value; // Different currency on purpose
        var result = receiverWallet.TransferIn(transferMoney,
            StaticValues.WalletStatic.ReferenceId,
            StaticValues.WalletStatic.Description,
            StaticValues.WalletStatic.TrackingId,
            pocket!.Id);

        // Assert
        result.IsError.Should().BeTrue();
    }

    [Fact]
    public void Pocket_WhenCreated_ShouldHaveValidId()
    {
        //Arrange & Act
        var pocketResult = PocketFactory.CreatePocket();

        //Assert
        pocketResult.Id.Should().NotBe(Guid.Empty);
    }

    [Fact]
    public void Pocket_WhenCreated_ShouldHaveValidCurrency()
    {
        //Arrange & Act
        var pocketResult = PocketFactory.CreatePocket();

        //Assert
        Currency.ValidateCurrency(pocketResult.Balance.CurrencyCode).Should().BeTrue();
    }

    [Fact]
    public void Pocket_WhenCreated_ShouldHaveNonNegativeBalance()
    {
        //Arrange & Act
        var pocketResult = PocketFactory.CreatePocket();

        //Assert
        pocketResult.Balance.Amount.Should().BeGreaterThanOrEqualTo(0);
    }

    [Fact]
    public void Pocket_WhenDepositPositiveAmount_ShouldIncreaseBalance()
    {
        //Arrange
        var pocket = PocketFactory.CreatePocket();

        //Act
        var depositAmount = Money.Create(500, Currency.IRR).Value;
        var depositResult = pocket.Deposit(depositAmount);

        //Assert
        depositResult.IsError.Should().BeFalse();
        pocket.Balance.Should().Be(depositAmount);
    }

    [Fact]
    public void Wallet_WhenDeposit_ShouldAddEvent()
    {
        //Arrange
        var databaseFactory = new DatabaseFactory();
        var walletService = new WalletServiceFactory(databaseFactory.Context);
        var wallet = walletService.CreateWallet();
        var referenceId = StaticValues.WalletStatic.ReferenceId;

        //Act
        var depositResult = walletService.Deposit(wallet.Value.WalletId
             , 100
             , StaticValues.WalletServiceStatic.TrackingId
             , referenceId);

        var walletTransactionEvents = databaseFactory.WalletTransactionsEvents;

        //Assert
        depositResult.IsError.Should().BeFalse();
        walletTransactionEvents.Should().NotBeEmpty();
        walletTransactionEvents.First().Status.Should().Be(TransactionStatus.Completed);
    }

    [Fact]
    public void Wallet_WhenDeposit_EventTrackingIdMustMatchDepositTrackingId()
    {
        //Arrange
        var databaseFactory = new DatabaseFactory();
        var walletService = new WalletServiceFactory(databaseFactory.Context);
        var wallet = walletService.CreateWallet();
        var referenceId = StaticValues.WalletStatic.ReferenceId;

        //Act
        var result = walletService.Deposit(wallet.Value.WalletId
            , 100
            , StaticValues.WalletServiceStatic.TrackingId,
            referenceId);

        var walletTransactionEvents = databaseFactory.WalletTransactionsEvents;

        //Assert
        result.IsError.Should().BeFalse();
        walletTransactionEvents.First(x => x.Type == TransactionType.Deposit).Status.Should().Be(TransactionStatus.Completed);
        walletTransactionEvents.First(x => x.Type == TransactionType.Deposit).ReferenceId.Should().Be(result.Value.ReferenceId);
    }

    [Fact]
    public void Wallet_WhenDepositFailed_EventStatusShouldBeFailed()
    {
        //Arrange
        var databaseFactory = new DatabaseFactory();
        var walletService = new WalletServiceFactory(databaseFactory.Context);
        var wallet = walletService.CreateWallet(currencyCode: Currency.IRR);
        var referenceId = StaticValues.WalletStatic.ReferenceId;
        //Act
        var result = walletService.Deposit(wallet.Value.WalletId,
            100,
            StaticValues.WalletServiceStatic.TrackingId,
            referenceId,
            Currency.USD);
        var walletTransactionEvents = databaseFactory.WalletTransactionsEvents;
        var depositEvent = walletTransactionEvents
            .First(x => x.ReferenceId == referenceId && x.Type == TransactionType.Deposit);

        //Assert
        result.IsError.Should().BeTrue();
        depositEvent.Should().NotBeNull();
        depositEvent.Status.Should().Be(TransactionStatus.Failed);
    }

    [Fact]
    public void Wallet_WhenCreateWallet_MustHaveUserUniqueIdAndOwnerId()
    {
        // Arrange & Act
        var wallet = Wallet.Create(null!, null!, Guid.NewGuid());

        // Assert
        wallet.IsError.Should().BeTrue();
        wallet.Errors.First().Code.Should().Be(WalletErrors.InvalidUniqueIdOrOwnerId);
    }

    /// <summary>
    /// wallet must have a valid currency
    /// </summary>
    [Fact]
    public void Wallet_WhenCreateWithoutCurrency_ShouldHaveValidCurrency()
    {
        // Arrange & Act
        var wallet = Wallet.Create(
            StaticValues.UserStatic.UserUniqueId,
            StaticValues.UserStatic.OwnerId,
            StaticValues.PolicyStatic.PersonalWalletPolicyId
            );

        // Assert
        wallet.IsError.Should().BeFalse();
        Currency.ValidateCurrency(wallet.Value.CurrencyCode).Should().BeTrue();
    }

    /// <summary>
    /// wallet must have a valid currency
    /// </summary>
    [Fact]
    public void Wallet_WhenCreate_ShouldHaveValidCurrency()
    {
        // Arrange & Act
        var wallet = Wallet.Create(
            StaticValues.UserStatic.UserUniqueId,
            StaticValues.UserStatic.OwnerId,
            StaticValues.PolicyStatic.PersonalWalletPolicyId,
            currencyCode: "Invalid currency");

        // Assert
        wallet.IsError.Should().BeTrue();
        wallet.Errors.First().Code.Should().Be(WalletErrors.InvalidCurrency);
    }

    /// <summary>
    /// wallet pockets must have a default policy
    /// </summary>
    [Fact]
    public void Wallet_WhenCreatingWalletWithDefaultPocket_ShouldHaveDefaultPocketPolicy()
    {
        // Arrange & Act
        var wallet = Wallet.Create(
                StaticValues.UserStatic.UserUniqueId,
                StaticValues.UserStatic.OwnerId,
                StaticValues.PolicyStatic.PersonalWalletPolicyId)
            .Value;

        // Assert
        var defaultPocket = wallet.GetDefaultPocket();
        defaultPocket.Should().NotBeNull();
        defaultPocket!.PolicyId.Should().NotBeEmpty();
        defaultPocket!.PolicyId.Should().NotBe(Guid.Empty);
    }

    [Fact]
    public void Wallet_WhenDepositWithPocketId_ShouldDepositToSpecifiedPocket()
    {
        // Arrange
        var wallet = WalletFactory.CreateWallet(defaultPocketId: StaticValues.WalletStatic.DefaultPocketId);
        var pocket = wallet.GetPocket(StaticValues.WalletStatic.DefaultPocketId);
        var money = Money.Create(1000, pocket!.Balance.CurrencyCode).Value;

        // Act
        var result = wallet.Deposit(money,
               StaticValues.WalletStatic.ReferenceId,
               StaticValues.WalletStatic.Description,
               StaticValues.WalletStatic.TrackingId,
               pocket.Id);

        // Assert
        result.IsError.Should().BeFalse();
        var updatedPocket = wallet.GetPockets().First(x => x.Id == pocket.Id);
        updatedPocket.Balance.Amount.Should().Be(1000);
    }

    [Fact]
    public void Wallet_WhenWithdrawWithPocketId_ShouldWithdrawFromSpecifiedPocket()
    {
        // Arrange
        var wallet = WalletFactory.CreateWallet(defaultPocketId: StaticValues.WalletStatic.DefaultPocketId);
        var pocket = wallet.GetPocket(StaticValues.WalletStatic.DefaultPocketId);
        wallet.Deposit(Money.Create(500, pocket!.Balance.CurrencyCode).Value,
               StaticValues.WalletStatic.ReferenceId,
               StaticValues.WalletStatic.Description,
               StaticValues.WalletStatic.TrackingId,
               pocket.Id);

        var withdrawMoney = Money.Create(300, pocket.Balance.CurrencyCode).Value;

        // Act
        var result = wallet.Withdraw(withdrawMoney,
                 StaticValues.WalletStatic.ReferenceId,
                 StaticValues.WalletStatic.Description,
                 StaticValues.WalletStatic.TrackingId,
                 pocket.Id);

        // Assert
        result.IsError.Should().BeFalse();
        var updatedPocket = wallet.GetPockets().First(x => x.Id == pocket.Id);
        updatedPocket.Balance.Amount.Should().Be(200);
    }

    /// <summary>
    /// wallet cannot have two pockets with same policy
    /// </summary>
    [Fact]
    public void Wallet_WhenCreatePocketWithSamePolicy_ShouldFail()
    {
        // Arrange
        var wallet = WalletFactory.CreateWallet();
        var policyId = StaticValues.PolicyStatic.PersonalWalletPolicyId2;

        // Act
        var firstPocketResult = wallet.CreatePocket(policyId, "First Pocket");
        var secondPocketResult = wallet.CreatePocket(policyId, "Second Pocket");

        // Assert
        firstPocketResult.IsError.Should().BeFalse();
        secondPocketResult.IsError.Should().BeTrue();
        secondPocketResult.Errors.First().Code.Should().Be(PocketErrors.Duplicate);
    }

    /// <summary>
    /// wallet should be able to transfer money between pockets
    /// </summary>
    [Fact]
    public void Wallet_WhenTransfer_ShouldMoveMoneyBetweenPockets()
    {
        // Arrange
        var wallet = WalletFactory.CreateWallet();
        var policyId = StaticValues.PolicyStatic.PersonalWalletPolicyId3;
        var policyId2 = StaticValues.PolicyStatic.PersonalWalletPolicyId2;
        var firstPocketResult = wallet.CreatePocket(policyId, "First Pocket");
        var secondPocketResult = wallet.CreatePocket(policyId2, "Second Pocket");

        wallet.Deposit(Money.Create(1000, Currency.IRR).Value,
            StaticValues.WalletStatic.ReferenceId,
            StaticValues.WalletStatic.Description,
            StaticValues.WalletStatic.TrackingId,
            firstPocketResult.Value.Id);
        var transferMoney = Money.Create(400, Currency.IRR).Value;

        // Act
        var result = wallet.Transfer(transferMoney,
            StaticValues.WalletStatic.ReferenceId,
            StaticValues.WalletStatic.Description,
            StaticValues.WalletStatic.TrackingId,
            firstPocketResult.Value.Id,
            secondPocketResult.Value.Id);

        // Assert
        result.IsError.Should().BeFalse();
        firstPocketResult.Value.Balance.Amount.Should().Be(600);
        secondPocketResult.Value.Balance.Amount.Should().Be(400);
    }

    /// <summary>
    /// Tests that transferring money without enough balance in the source pocket fails.
    /// </summary>
    [Fact]
    public void Wallet_WhenTransferWithoutEnoughBalance_ShouldFail()
    {
        // Arrange
        var wallet = WalletFactory.CreateWallet();
        var policyId = StaticValues.PolicyStatic.PersonalWalletPolicyId3;
        var policyId2 = StaticValues.PolicyStatic.PersonalWalletPolicyId2;
        var firstPocketResult = wallet.CreatePocket(policyId, "First Pocket");
        var secondPocketResult = wallet.CreatePocket(policyId2, "Second Pocket");
        var fromPocket = firstPocketResult.Value;
        var toPocket = secondPocketResult.Value;

        wallet.Deposit(Money.Create(100, Currency.IRR).Value,
            StaticValues.WalletStatic.ReferenceId,
            StaticValues.WalletStatic.Description,
            StaticValues.WalletStatic.TrackingId,
            fromPocket.Id);
        var transferMoney = Money.Create(200, Currency.IRR).Value;

        // Act
        var result = wallet.Transfer(transferMoney,
            StaticValues.WalletStatic.ReferenceId,
            StaticValues.WalletStatic.Description,
            StaticValues.WalletStatic.TrackingId,
            fromPocket.Id,
            toPocket.Id);

        // Assert
        result.IsError.Should().BeTrue();
        result.FirstError.Code.Should().Be(PocketErrors.InsufficientFunds);
        fromPocket.Balance.Amount.Should().Be(100);
        toPocket.Balance.Amount.Should().Be(0);
    }

    /// <summary>
    /// Tests that transferring money with different currencies fails.
    /// </summary>
    [Fact]
    public void Wallet_WhenTransferWithDifferentCurrencies_ShouldFail()
    {
        // Arrange
        var wallet = WalletFactory.CreateWallet();
        var policyId = StaticValues.PolicyStatic.PersonalWalletPolicyId3;
        var policyId2 = StaticValues.PolicyStatic.PersonalWalletPolicyId2;
        var firstPocketResult = wallet.CreatePocket(policyId, "First Pocket");
        var secondPocketResult = wallet.CreatePocket(policyId2, "Second Pocket");
        var fromPocket = firstPocketResult.Value;
        var toPocket = secondPocketResult.Value;

        wallet.Deposit(Money.Create(500, Currency.IRR).Value,
            StaticValues.WalletStatic.ReferenceId,
            StaticValues.WalletStatic.Description,
            StaticValues.WalletStatic.TrackingId,
            fromPocket.Id);
        var transferMoney = Money.Create(200, "USD").Value; // Different currency on purpose

        // Act
        var result = wallet.Transfer(transferMoney,
            StaticValues.WalletStatic.ReferenceId,
            StaticValues.WalletStatic.Description,
            StaticValues.WalletStatic.TrackingId,
            fromPocket.Id,
            toPocket.Id);

        // Assert
        result.IsError.Should().BeTrue();
        result.FirstError.Code.Should().Be(PocketErrors.CurrencyMismatch);
        fromPocket.Balance.Amount.Should().Be(500);
        toPocket.Balance.Amount.Should().Be(0);
    }

    /// <summary>
    /// Tests that adding a pocket to a wallet works correctly.
    /// </summary>
    [Fact]
    public void AddPocket_ShouldAddPocketToWallet()
    {
        // Arrange
        var wallet = WalletFactory.CreateWallet();
        var policyId = StaticValues.PolicyStatic.PersonalWalletPolicyId2;
        var pocketName = "New Pocket";

        // Act
        var result = wallet.CreatePocket(policyId, pocketName);

        // Assert
        result.IsError.Should().BeFalse();
        var addedPocket = wallet.GetPocket(result.Value.Id);
        addedPocket.Should().NotBeNull();
        addedPocket!.Name.Should().Be(pocketName);
        addedPocket.PolicyId.Should().Be(policyId);
    }

    /// <summary>
    /// Tests that adding a pocket to a wallet with a specific ID works correctly.
    /// </summary>
    [Fact]
    public void AddPocket_ShouldAddPocketToWalletWithDefaultId()
    {
        // Arrange
        var wallet = WalletFactory.CreateWallet();
        var policyId = StaticValues.PolicyStatic.PersonalWalletPolicyId2;
        var pocketName = "New Pocket";
        var pocketId = Guid.NewGuid();

        // Act
        var result = wallet.CreatePocket(policyId, pocketName, null, pocketId);

        // Assert
        result.IsError.Should().BeFalse();
        result.Value.Id.Should().Be(pocketId);
        result.Value.Name.Should().Be(pocketName);
        result.Value.PolicyId.Should().Be(policyId);
    }

    /// <summary>
    /// Tests that getting a specific pocket by ID works correctly.
    /// </summary>
    [Fact]
    public void GetPocket_ShouldReturnSpecificPocket()
    {
        // Arrange
        var wallet = WalletFactory.CreateWallet();
        var policyId = StaticValues.PolicyStatic.PersonalWalletPolicyId2;
        var pocketName = "Test Pocket";
        var pocketResult = wallet.CreatePocket(policyId, pocketName);

        // Act
        var specificPocket = wallet.GetPocket(pocketResult.Value.Id);

        // Assert
        specificPocket.Should().NotBeNull();
        specificPocket!.Name.Should().Be(pocketName);
        specificPocket.PolicyId.Should().Be(policyId);
    }

    /// <summary>
    /// Tests that depositing money into a pocket increases its balance.
    /// </summary>
    [Fact]
    public void Wallet_WhenDepositOnPocket_ShouldValueBeIncreased()
    {
        // Arrange
        var wallet = WalletFactory.CreateWallet();
        var policyId = StaticValues.PolicyStatic.PersonalWalletPolicyId2;
        var pocketName = "Test Pocket";
        var pocketResult = wallet.CreatePocket(policyId, pocketName);
        var pocket = pocketResult.Value;
        var initialBalance = Money.Create(1000, Currency.IRR).Value;

        // Act
        var result = wallet.Deposit(initialBalance,
            StaticValues.WalletStatic.ReferenceId,
            StaticValues.WalletStatic.Description,
            StaticValues.WalletStatic.TrackingId,
            pocket.Id);
        // Assert
        result.IsError.Should().BeFalse();
        var updatedPocket = wallet.GetPocket(pocket.Id);
        updatedPocket.Should().NotBeNull();
        updatedPocket.Balance.Amount.Should().Be(initialBalance.Amount);
    }

    /// <summary>
    /// Tests that withdrawing money from a pocket decreases its balance.
    /// </summary>
    [Fact]
    public void Wallet_WhenWithdrawOnPocket_ShouldValueBeDecreased()
    {
        //Arrange
        var wallet = WalletFactory.CreateWallet();
        var policyId = StaticValues.PolicyStatic.PersonalWalletPolicyId2;
        var pocketName = "Test Pocket";
        var pocketResult = wallet.CreatePocket(policyId, pocketName);
        var pocket = pocketResult.Value;
        var initialBalance = Money.Create(1000, Currency.IRR).Value;
        var withdrawMoney = Money.Create(500, Currency.IRR).Value;

        // Act
        var result = wallet.Deposit(initialBalance,
            StaticValues.WalletStatic.ReferenceId,
            StaticValues.WalletStatic.Description,
            StaticValues.WalletStatic.TrackingId,
            pocket.Id);
        var withdrawResult = wallet.Withdraw(withdrawMoney,
            StaticValues.WalletStatic.ReferenceId,
            StaticValues.WalletStatic.Description,
            StaticValues.WalletStatic.TrackingId,
            pocket.Id);
        // Assert
        result.IsError.Should().BeFalse();
        withdrawResult.IsError.Should().BeFalse();
        var updatedPocket = wallet.GetPocket(pocket.Id);
        updatedPocket.Should().NotBeNull();
        updatedPocket.Balance.Amount.Should().Be(initialBalance.Amount - withdrawMoney.Amount);
    }

    /// <summary>
    /// Tests that creating a pocket with an invalid policy name fails.
    /// </summary>
    [Fact]
    private void Wallet_WhenCreatingPocketWithInvalidPolicyName_ShouldFail()
    {
        // Arrange
        var wallet = WalletFactory.CreateWallet();
        var policyId = StaticValues.PolicyStatic.BusinessWalletPolicyId;
        // Act
        var result = wallet.CreatePocket(policyId, null);

        // Assert
        result.IsError.Should().BeTrue();
        result.Errors.First().Code.Should().Be(PocketErrors.InvalidPocketName);
    }

    /// <summary>
    /// Tests that creating a pocket with an empty name fails.
    /// </summary>
    [Fact]
    private void Wallet_WhenCreatingPocketWithEmptyPolicyName_ShouldFail()
    {
        // Arrange
        var wallet = WalletFactory.CreateWallet();
        var policyId = StaticValues.PolicyStatic.BusinessWalletPolicyId;
        // Act
        var result = wallet.CreatePocket(policyId, "");

        // Assert
        result.IsError.Should().BeTrue();
        result.Errors.First().Code.Should().Be(PocketErrors.InvalidPocketName);
    }

    //Todo: CommercialWalletCanHaveOnlyOnePocket
    //[Fact]
    //public void CommercialWallet_CannotHaveMoreThanOnePocket()
    //{
    //    // Arrange
    //    var ownerId = "owner123";
    //    var userUniqueId = "user123";
    //    var commercialWallet = Wallet.Create(Guid.NewGuid(), "USD", userUniqueId, ownerId, WalletType.Commercial);
    //    var defaultPolicy = CreateDefaultCommercialPolicy();

    //    // Act
    //    commercialWallet.AddPocket("Default", defaultPolicy.Id);
    //    Action act = () => commercialWallet.AddPocket("Second", defaultPolicy.Id);

    //    // Assert
    //    act.Should().Throw<DomainException>()
    //        .WithMessage("*کیف پول تجاری فقط می‌تواند یک جیب داشته باشد*");
    //}

    //[Fact]
    //public void PersonalWallet_CannotHaveTwoPocketsWithSamePolicy()
    //{
    //    // Arrange
    //    var ownerId = "owner123";
    //    var userUniqueId = "user123";
    //    var personalWallet = Wallet.Create(Guid.NewGuid(), "USD", userUniqueId, ownerId, WalletType.Personal);
    //    var policy = CreateDefaultPersonalPolicy();

    //    // Act
    //    personalWallet.AddPocket("First", policy.Id);
    //    Action act = () => personalWallet.AddPocket("Second", policy.Id);

    //    // Assert
    //    act.Should().Throw<DomainException>()
    //        .WithMessage("*کیف پول شخصی نمی‌تواند دو جیب با یک Policy داشته باشد*");
    //}
}