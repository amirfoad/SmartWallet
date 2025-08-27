using ErrorOr;
using Jahesh.SmartWallet.Application.Models.Common;
using Jahesh.SmartWallet.Domain.Common;
using Jahesh.SmartWallet.Domain.Contracts.Repositories;
using Mediator;

namespace Jahesh.SmartWallet.Application.Models.WalletModels;

public class WalletDepositHandler
    (IWalletRepository walletRepository)
    : IRequestHandler<WalletDepositCommand, ServiceCommandResult<WalletDepositResponseDto?>>
{
    public async ValueTask<ServiceCommandResult<WalletDepositResponseDto?>> Handle(WalletDepositCommand request, CancellationToken cancellationToken)
    {
        var moneyResult = Money.Create(request.Amount, request.CurrencyCode ?? Currency.IRR);
        var transactionReferenceId = request.TransactionReferenceId!;
        if (moneyResult.IsError)
            return ServiceCommandResult<WalletDepositResponseDto?>.Failure(transactionReferenceId, moneyResult.Errors);
        var wallet = request.SourceWallet;
        if (wallet is null)
            return ServiceCommandResult<WalletDepositResponseDto?>.Failure(transactionReferenceId, [Error.Validation("Wallet not found")]);

        var check = false;
        var depositResult = wallet.Deposit(moneyResult.Value, transactionReferenceId, request.Description, request.TrackingId, request.SourcePocketId);
        if (!depositResult.IsError)
            check = true;

        walletRepository.Update(wallet);

        if (check)
            return ServiceCommandResult<WalletDepositResponseDto?>.Success(transactionReferenceId,
                new WalletDepositResponseDto(wallet.Id,
                    request.SourcePocketId,
                    moneyResult.Value.CurrencyCode,
                    moneyResult.Value.Amount,
                    request.Description,
                    request.TrackingId,
                    transactionReferenceId
                ));

        return ServiceCommandResult<WalletDepositResponseDto?>.Failure(transactionReferenceId, depositResult.Errors);
    }
}