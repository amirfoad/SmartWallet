using Jahesh.SmartWallet.Application.Models.Common;
using Jahesh.SmartWallet.Domain.Common;
using Jahesh.SmartWallet.Domain.Contracts.Repositories;
using Mediator;

namespace Jahesh.SmartWallet.Application.Models.WalletModels;

public class WalletWithdrawHandler
    (IWalletRepository walletRepository)
    : IRequestHandler<WalletWithdrawCommand, ServiceCommandResult<WalletWithdrawResponseDto?>>
{
    public async ValueTask<ServiceCommandResult<WalletWithdrawResponseDto?>> Handle(WalletWithdrawCommand request, CancellationToken cancellationToken)
    {
        var wallet = request.SourceWallet;
        var transactionReferenceId = request.TransactionReferenceId!;

        var moneyResult = Money.Create(request.Amount, request.CurrencyCode ?? Currency.IRR);
        if (moneyResult.IsError)
            return ServiceCommandResult<WalletWithdrawResponseDto?>.Failure("", moneyResult.Errors);

        var check = false;
        var withdrawResult = wallet!.Withdraw(moneyResult.Value, transactionReferenceId, request.Description, request.TrackingId, request.SourcePocketId);
        if (!withdrawResult.IsError)
            check = true;

        walletRepository.Update(wallet);
        if (check)
            return ServiceCommandResult<WalletWithdrawResponseDto?>.Success(transactionReferenceId,
                new WalletWithdrawResponseDto(wallet.Id,
                    request.SourcePocketId,
                    moneyResult.Value.CurrencyCode,
                    moneyResult.Value.Amount,
                    request.Description,
                    transactionReferenceId,
                    request.TrackingId));

        return ServiceCommandResult<WalletWithdrawResponseDto?>.Failure(transactionReferenceId, withdrawResult.Errors);
    }
}