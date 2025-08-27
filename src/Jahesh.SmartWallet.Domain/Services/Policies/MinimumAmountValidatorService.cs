using System.Text.Json;
using ErrorOr;
using Jahesh.SmartWallet.Domain.Contracts;
using Jahesh.SmartWallet.Domain.PolicyAggregate;
using Microsoft.Extensions.Logging;

namespace Jahesh.SmartWallet.Domain.Services;

public class MinimumAmountValidatorService(ILogger<MinimumAmountValidatorService> logger) : IPolicyRule
{
    public List<string> PolicyTypes =>
    [
        PolicyType.DepositMinAmount,
        PolicyType.WithdrawMinAmount,
        PolicyType.TransferInMinAmount,
        PolicyType.TransferOutMinAmount,
        PolicyType.PurchaseInMinAmount,
        PolicyType.PurchaseMinAmount,
        PolicyType.SettlementMinAmount
    ];

    public Type PolicyValueType => typeof(ObjectPermissionModel);

    public async Task<ErrorOr<Success>> ValidateAsync(PolicyValidationContext policyContext,
        PolicyItem policyItem, CancellationToken cancellationToken)
    {
        if (string.IsNullOrEmpty(policyItem.PolicyValueJson))
            return ErrorOr<Success>.From([Error.Failure(code: PolicyErrors.InvalidPolicy)]);
        try
        {
            //Validate parent policy
            var parentPolicy = PolicyType.GetParentPolicy(policyItem.PolicyType);
            if (!policyContext.AllPolicyItems.Any(x =>
                    x.PolicyItem.PolicyType.Equals(parentPolicy) && x.IsValid))
                return Error.Failure(code: PolicyErrors.DisAllowedTransactionType);

            var policyValue = JsonSerializer.Deserialize<ObjectPermissionModel>(policyItem.PolicyValueJson);
            return policyValue.Amount <= policyContext.Amount ? new Success() : Error.Failure(code: PolicyErrors.DisAllowedTransactionType);
        }
        catch (Exception e)
        {
            logger.LogError(e, e.Message);
            return ErrorOr<Success>.From([Error.Failure(code: PolicyErrors.InvalidPolicy)]);
        }
    }

    public readonly struct ObjectPermissionModel(decimal amount)
    {
        public decimal Amount { get; init; } = amount;
    };
}