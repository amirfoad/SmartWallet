using Jahesh.SmartWallet.Application.Models.Chains;
using Jahesh.SmartWallet.Application.Models.WalletModels;
using Jahesh.SmartWallet.Domain.Contracts;
using Jahesh.SmartWallet.Domain.Contracts.Repositories;

namespace Jahesh.SmartWallet.Application.Handlers;

public class PolicyHandler
    : BasePolicyHandler
{
    public PolicyHandler(IPolicyValidatorService policyValidatorService,
        IPolicyRepository policyRepository)
        : base(policyValidatorService, policyRepository)
    {
    }

    protected override Task ProcessAsync(object context, CancellationToken ct)
    {
        var contextObject = context as BaseChainContext;
        var transactionalCommand = contextObject!.Command as BaseTransactionalCommand;
        if (transactionalCommand == null)
            throw new ArgumentNullException(nameof(transactionalCommand));

        return ProcessAsync(transactionalCommand.SourceWallet!,
            transactionalCommand.SourcePocketId,
            contextObject.SourceTransactionType,
            transactionalCommand.Amount,
            contextObject,
            ct);
    }
}