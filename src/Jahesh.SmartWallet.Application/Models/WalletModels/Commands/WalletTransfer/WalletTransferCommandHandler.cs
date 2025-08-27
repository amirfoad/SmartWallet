using ErrorOr;
using Jahesh.SmartWallet.Application.Models.Common;
using Jahesh.SmartWallet.Domain.Common;
using Jahesh.SmartWallet.Domain.Contracts.Repositories;
using Jahesh.SmartWallet.Domain.WalletAggregateRoot;
using Mediator;

namespace Jahesh.SmartWallet.Application.Models.WalletModels;

public class WalletTransferCommandHandler
(IWalletRepository walletRepository)
    : IRequestHandler<WalletTransferCommand, ServiceCommandResult<WalletTransferResponseDto?>>
{
    public async ValueTask<ServiceCommandResult<WalletTransferResponseDto?>> Handle(WalletTransferCommand request, CancellationToken cancellationToken)
    {
        var sourceWallet = request.SourceWallet!;
        var destinationWallet = request.DestinationWallet!;
        var transactionReferenceId = request.TransactionReferenceId!;

        if (sourceWallet == destinationWallet)
            return ServiceCommandResult<WalletTransferResponseDto?>.Failure(transactionReferenceId,
                Error.Validation(code: WalletErrors.SameSourceAndDestinationWallet,
                    description: "Source wallet and destination wallet are the same"));

        var moneyResult = Money.Create(request.Amount, request.CurrencyCode ?? Currency.IRR);
        if (moneyResult.IsError)
            return ServiceCommandResult<WalletTransferResponseDto?>.Failure(transactionReferenceId,
                moneyResult.Errors);

        var result = Transfer(sourceWallet,
            request.SourcePocketId,
            destinationWallet,
            request.DestinationPocketId,
            moneyResult.Value,
            request.TrackingId,
            request.Description,
            transactionReferenceId);

        walletRepository.Update(sourceWallet);
        walletRepository.Update(destinationWallet);

        return ServiceCommandResult<WalletTransferResponseDto?>.Success(transactionReferenceId, result.Value);
    }

    private ErrorOr<WalletTransferResponseDto?> Transfer(Wallet sourceWallet,
        Guid? sourcePocketId,
        Wallet destinationWallet,
        Guid? destinationPocketId,
        Money money,
        string trackingId,
        string description,
        string referenceId)
    {
        var sourceWalletTransferResult = sourceWallet.TransferOut(money, referenceId, description, trackingId, sourcePocketId);
        if (sourceWalletTransferResult.IsError)
            return sourceWalletTransferResult.Errors;

        var destinationWalletTransferResult = destinationWallet.TransferIn(money, referenceId, description, trackingId, destinationPocketId);
        if (destinationWalletTransferResult.IsError)
        {
            var sourceWalletRevertResult = sourceWallet.RevertTransferOut(money, referenceId, description, trackingId, sourcePocketId);
            if (sourceWalletRevertResult.IsError)
            {
                //Todo: log conflict error
                return sourceWalletRevertResult.Errors;
            }
            return destinationWalletTransferResult.Errors;
        }

        return new WalletTransferResponseDto(sourceWallet.Id,
            destinationWallet.Id,
            sourcePocketId,
            destinationPocketId,
            money.CurrencyCode,
            money.Amount,
            description,
            referenceId,
            trackingId);
    }
}