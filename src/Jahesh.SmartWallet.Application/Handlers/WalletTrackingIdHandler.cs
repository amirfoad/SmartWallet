using ErrorOr;
using Jahesh.SmartWallet.Application.Contracts.Services;
using Jahesh.SmartWallet.Application.Models.Chains;
using Jahesh.SmartWallet.Application.Models.Common;
using Jahesh.SmartWallet.Application.Models.WalletModels;
using Jahesh.SmartWallet.Application.Services.ChainHandlers;
using Jahesh.SmartWallet.Domain.WalletAggregateRoot;

namespace Jahesh.SmartWallet.Application.Handlers;

public class WalletTrackingIdHandler(ITransactionService transactionService)
    : ChainHandlerBase
{
    protected override async Task ProcessAsync(object context, CancellationToken ct)
    {
        var contextObject = context as BaseChainContext;
        var transactionalCommand = contextObject!.Command as BaseTransactionalCommand;
        if (transactionalCommand == null)
            throw new ArgumentNullException(nameof(transactionalCommand));

        var isTrackingIdValid = await transactionService.IsTrackingIdValid(transactionalCommand.TrackingId, ct);
        if (!isTrackingIdValid)
        {
            contextObject.Response = ServiceCommandResult.Failure(contextObject.TransactionReferenceId!,
                Error.Validation(code: WalletErrors.TrackingIdInvalid,
                    description: "Tracking ID is invalid or already exists"));
            contextObject.IsValid = false;
        }
    }
}