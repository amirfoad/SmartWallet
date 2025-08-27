using ErrorOr;
using Jahesh.SmartWallet.Application.Models.Chains;
using Jahesh.SmartWallet.Application.Models.Common;
using Jahesh.SmartWallet.Application.Models.WalletModels;
using Jahesh.SmartWallet.Application.Services.ChainHandlers;
using Jahesh.SmartWallet.Domain.Contracts.Repositories;
using Jahesh.SmartWallet.Domain.WalletAggregateRoot;

namespace Jahesh.SmartWallet.Application.Handlers;

public class DestinationWalletExistsChainHandler
(IWalletRepository walletRepository)
: ChainHandlerBase
{
    protected override async Task ProcessAsync(object context, CancellationToken ct)
    {
        var transactionContext = context as TransferChainContext;
        if (transactionContext!.DestinationWallet is not null)
            return;

        var destinationWallet = await walletRepository.FindByIdAsync(transactionContext.DestinationWalletId, ct);
        if (destinationWallet is null)
        {
            transactionContext.IsValid = false;
            transactionContext.Response = ServiceCommandResult
                .Failure(
                    transactionContext.TransactionReferenceId!,
                    Error.NotFound(code: WalletErrors.WalletNotFound,
                        description: "Wallet not found"));
            return;
        }
        transactionContext.DestinationWallet = destinationWallet;
        var command = transactionContext.Command as WalletTransferCommand;
        command!.DestinationWallet = destinationWallet;
    }
}