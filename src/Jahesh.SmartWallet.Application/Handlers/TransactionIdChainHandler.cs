using Jahesh.SmartWallet.Application.Models.Chains;
using Jahesh.SmartWallet.Application.Models.WalletModels;
using Jahesh.SmartWallet.Application.Services;
using Jahesh.SmartWallet.Application.Services.ChainHandlers;

namespace Jahesh.SmartWallet.Application.Handlers;

public class TransactionIdChainHandler
: ChainHandlerBase
{
    protected override Task ProcessAsync(object context, CancellationToken ct)
    {
        var transactionContext = context as BaseChainContext;
        transactionContext!.TransactionReferenceId = TransactionReferenceHelper.GenerateTransactionReferenceId(
                transactionContext.SourceWalletId,
                transactionContext.SourcePocketId);

        var command = transactionContext.Command as BaseTransactionalCommand;
        command!.TransactionReferenceId = transactionContext.TransactionReferenceId;
        return Task.CompletedTask;
    }
}