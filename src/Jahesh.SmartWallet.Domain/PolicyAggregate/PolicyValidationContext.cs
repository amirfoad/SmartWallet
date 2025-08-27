using Jahesh.SmartWallet.Domain.Dto;
using Jahesh.SmartWallet.Domain.Transaction;

namespace Jahesh.SmartWallet.Domain.PolicyAggregate;

public struct PolicyValidationContext
{
    public PolicyValidationContext(decimal amount,
        Guid walletId,
        Guid pocketId,
        TransactionType transactionType,
        List<PolicyItemValidateModel> allPolicyItems)
    {
        Amount = amount;
        WalletId = walletId;
        PocketId = pocketId;
        TransactionType = transactionType;
        AllPolicyItems = allPolicyItems;
    }

    public decimal Amount { get; init; }
    public Guid WalletId { get; init; }
    public Guid PocketId { get; init; }
    public List<PolicyItemValidateModel> AllPolicyItems { get; }
    public TransactionType TransactionType { get; init; }
}