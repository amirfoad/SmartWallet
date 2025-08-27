using Jahesh.SmartWallet.Application.Models.Chains;
using Jahesh.SmartWallet.Application.Models.WalletModels;
using Jahesh.SmartWallet.Domain.Contracts;
using Jahesh.SmartWallet.Domain.Contracts.Repositories;

namespace Jahesh.SmartWallet.Application.Handlers;

public class TransferDestinationPolicyHandler
    : BasePolicyHandler
{
    public TransferDestinationPolicyHandler(IPolicyValidatorService policyValidatorService,
        IPolicyRepository policyRepository)
        : base(policyValidatorService, policyRepository)
    {
    }

    protected override Task ProcessAsync(object context, CancellationToken ct)
    {
        var contextObject = context as TransferChainContext;
        var transactionalCommand = contextObject!.Command as WalletTransferCommand;
        if (transactionalCommand == null)
            throw new ArgumentNullException(nameof(transactionalCommand));

        return ProcessAsync(transactionalCommand.DestinationWallet!,
            transactionalCommand.DestinationPocketId,
            contextObject.DestinationTransactionType,
            transactionalCommand.Amount,
            contextObject,
            ct);
    }
}