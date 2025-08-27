using ErrorOr;
using Jahesh.SmartWallet.Application.Models;
using Jahesh.SmartWallet.Application.Models.WalletModels;
using Jahesh.SmartWallet.Domain.Common;
using Jahesh.SmartWallet.Domain.WalletAggregateRoot;
using Jahesh.SmartWallet.Persistence;

namespace Jahesh.SmartWallet.UnitTests.Helper
{
    public class WalletServiceFactory
    {
        private SmartWalletDbContext DbContext { get; }

        public WalletServiceFactory(SmartWalletDbContext dbContext)
        {
            DbContext = dbContext;
        }

        public ErrorOr<CreateWalletResponseDto> CreateWallet(string currencyCode = Currency.IRR)
        {
            var createWalletResponse =
            Wallet.Create(StaticValues.UserStatic.UserUniqueId, StaticValues.UserStatic.OwnerId, StaticValues.PolicyStatic.PersonalWalletPolicyId, currencyCode: currencyCode);
            if (createWalletResponse.IsError || createWalletResponse.Value is null)
                return createWalletResponse.Errors;

            DbContext.Wallets.Add(createWalletResponse.Value);
            DbContext.SaveChanges();

            return new CreateWalletResponseDto(createWalletResponse.Value.Id);
        }

        public ErrorOr<WalletDepositResponseDto> Deposit(Guid walletId
            , decimal amount
            , string trackingId
            , string referenceId
            , string currencyCode = Currency.IRR)
        {
            var wallet = DbContext.Wallets.Find(walletId);
            if (wallet is null)
                throw new Exception("Wallet not found");

            var description = StaticValues.WalletStatic.Description;

            var depositWalletResponse =
                wallet.Deposit(Money.Create(amount, currencyCode).Value, referenceId, description, trackingId);

            if (depositWalletResponse.IsError)
                return depositWalletResponse.Errors;

            DbContext.Wallets.Update(wallet);
            DbContext.SaveChanges();

            return new WalletDepositResponseDto(walletId, null, currencyCode, amount, description, trackingId, referenceId);
        }
    }
}