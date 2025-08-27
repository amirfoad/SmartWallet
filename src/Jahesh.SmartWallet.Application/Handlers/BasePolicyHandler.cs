using ErrorOr;
using Jahesh.SmartWallet.Application.Models.Chains;
using Jahesh.SmartWallet.Application.Models.Common;
using Jahesh.SmartWallet.Application.Services.ChainHandlers;
using Jahesh.SmartWallet.Domain.Contracts;
using Jahesh.SmartWallet.Domain.Contracts.Repositories;
using Jahesh.SmartWallet.Domain.Dto;
using Jahesh.SmartWallet.Domain.PolicyAggregate;
using Jahesh.SmartWallet.Domain.Transaction;
using Jahesh.SmartWallet.Domain.WalletAggregateRoot;

namespace Jahesh.SmartWallet.Application.Handlers;

public abstract class BasePolicyHandler
: ChainHandlerBase
{
    protected BasePolicyHandler(IPolicyValidatorService policyValidatorService,
        IPolicyRepository policyRepository)
    {
        _policyValidatorService = policyValidatorService;
        _policyRepository = policyRepository;
    }

    private readonly IPolicyRepository _policyRepository;
    private readonly IPolicyValidatorService _policyValidatorService;

    protected async Task ProcessAsync(Wallet wallet,
            Guid? pocketId,
            TransactionType transactionType,
            decimal amount,
            BaseChainContext contextObject,
            CancellationToken ct)
    {
        var pocket = wallet.GetPocket(pocketId);
        if (pocket is null)
        {
            contextObject.Response = ServiceCommandResult
                .Failure(contextObject.TransactionReferenceId!, Error.Failure(WalletErrors.PocketNotFound, "Pocket not found"));
            contextObject.IsValid = false;
            return;
        }

        var policy = await _policyRepository.FindByIdAsync(pocket.PolicyId, ct);
        if (policy is null)
        {
            contextObject.Response = ServiceCommandResult
                .Failure(contextObject.TransactionReferenceId!,
                Error.NotFound(code: PolicyErrors.PolicyNotFound, description: "Relevant policy not found"));
            contextObject.IsValid = false;
            return;
        }

        var relevantPolicyItems = policy.GetRelevantPolicyItems(transactionType);
        if (!relevantPolicyItems.Any())
        {
            contextObject.Response = ServiceCommandResult.Failure(contextObject.TransactionReferenceId!,
                Error.NotFound(code: PocketErrors.DisAllowedTransactionType, description: "This transaction is not allowed"));
            contextObject.IsValid = false;
            return;
        }

        var policyContext = new PolicyValidationContext(
            amount,
            wallet.Id,
            pocket.Id,
            transactionType,
            relevantPolicyItems.Select(x => new PolicyItemValidateModel(x, false)).ToList());

        var validateResult = await _policyValidatorService.ValidateAsync(policyContext,
            ct);

        if (validateResult.IsError)
        {
            contextObject.Response = ServiceCommandResult.Failure(contextObject.TransactionReferenceId!,
                validateResult.Errors);
            contextObject.IsValid = false;
            return;
        }
        contextObject.IsValid = true;
    }
}