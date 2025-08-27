using ErrorOr;
using Jahesh.SmartWallet.Application.Models.Chains;
using Jahesh.SmartWallet.Application.Models.Common;
using Jahesh.SmartWallet.Application.Models.WalletModels;
using Jahesh.SmartWallet.Application.Services.ChainHandlers;
using Jahesh.SmartWallet.Domain.Contracts.Repositories;
using Jahesh.SmartWallet.Domain.WalletAggregateRoot;

namespace Jahesh.SmartWallet.Application.Handlers;

public class SourceWalletExistsChainHandler
(IWalletRepository walletRepository)
: ChainHandlerBase
{
    protected override async Task ProcessAsync(object context, CancellationToken ct)
    {
        var transactionContext = context as BaseChainContext;
        if (transactionContext!.SourceWallet is not null)
            return;

        var sourceWallet = await walletRepository.FindByIdAsync(transactionContext.SourceWalletId, ct);
        if (sourceWallet is null)
        {
            transactionContext.IsValid = false;
            transactionContext.Response = ServiceCommandResult
                .Failure(
                    transactionContext.TransactionReferenceId!,
                    Error.NotFound(code: WalletErrors.WalletNotFound,
                        description: "Wallet not found"));
            return;
        }
        transactionContext.SourceWallet = sourceWallet;
        var command = transactionContext.Command as BaseTransactionalCommand;
        command!.SourceWallet = sourceWallet;
    }
}