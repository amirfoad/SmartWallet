using ErrorOr;
using Jahesh.SmartWallet.Application.Models.Common;
using Jahesh.SmartWallet.Application.Models.WalletModels.Purchase;
using Jahesh.SmartWallet.Domain.Common;
using Jahesh.SmartWallet.Domain.Contracts.Repositories;
using Jahesh.SmartWallet.Domain.WalletAggregateRoot;
using Mediator;

namespace Jahesh.SmartWallet.Application.Models.WalletModels.Commands.WalletPurchase
{
    public class WalletPurchaseCommandHandler
(IWalletRepository walletRepository)
    : IRequestHandler<WalletPurchaseCommand, ServiceCommandResult<WalletPurchaseResponseDto?>>
    {
        public async ValueTask<ServiceCommandResult<WalletPurchaseResponseDto?>> Handle(WalletPurchaseCommand request, CancellationToken cancellationToken)
        {
            var sourceWallet = request.SourceWallet!;
            var destinationWallet = request.DestinationWallet!;
            var transactionReferenceId = request.TransactionReferenceId!;

            if (sourceWallet.Id == destinationWallet.Id)
                return ServiceCommandResult<WalletPurchaseResponseDto?>.Failure(transactionReferenceId,
                    Error.Validation(code: WalletErrors.SameSourceAndDestinationWallet,
                        description: "Source wallet and destination wallet are the same"));

            var moneyResult = Money.Create(request.Amount, request.CurrencyCode ?? Currency.IRR);
            if (moneyResult.IsError)
                return ServiceCommandResult<WalletPurchaseResponseDto?>.Failure(transactionReferenceId
                    , moneyResult.Errors);

            var result = Purchase(sourceWallet,
                request.SourcePocketId,
                destinationWallet,
                request.DestinationPocketId,
                moneyResult.Value,
                request.TrackingId,
                request.Description,
                transactionReferenceId);

            walletRepository.Update(sourceWallet);
            walletRepository.Update(destinationWallet);

            return ServiceCommandResult<WalletPurchaseResponseDto?>.Success(transactionReferenceId, result.Value);
        }

        private ErrorOr<WalletPurchaseResponseDto?> Purchase(Wallet sourceWallet,
            Guid? sourcePocketId,
            Wallet destinationWallet,
            Guid? destinationPocketId,
            Money money,
            string trackingId,
            string description,
            string referenceId)
        {
            var sourceWalletPurchaseResult = sourceWallet.PurchaseOut(money, referenceId, description, trackingId, sourcePocketId);
            if (sourceWalletPurchaseResult.IsError)
                return sourceWalletPurchaseResult.Errors;

            var destinationWalletPurchaseResult = destinationWallet.PurchaseIn(money, referenceId, description, trackingId, destinationPocketId);
            if (destinationWalletPurchaseResult.IsError)
            {
                var sourceWalletRevertResult = sourceWallet.RevertPurchaseOut(money, referenceId, description, trackingId, sourcePocketId);
                if (sourceWalletRevertResult.IsError)
                {
                    //Todo: log conflict error
                    return sourceWalletRevertResult.Errors;
                }
                return destinationWalletPurchaseResult.Errors;
            }

            return new WalletPurchaseResponseDto(sourceWallet.UserUniqueId,
                sourcePocketId,
                destinationWallet.Id,
                destinationPocketId,
                money.CurrencyCode,
                money.Amount,
                description,
                referenceId,
                trackingId);
        }
    }
}