using System.Text.Json;
using ErrorOr;
using Jahesh.SmartWallet.Domain.Contracts;
using Jahesh.SmartWallet.Domain.Contracts.Repositories;
using Jahesh.SmartWallet.Domain.PolicyAggregate;
using Microsoft.Extensions.Logging;

namespace Jahesh.SmartWallet.Domain.Services;

public class MaximumAmountValidatorService(ILogger<MaximumAmountValidatorService> logger,
    ITransactionRepository transactionRepository) : IPolicyRule
{
    public List<string> PolicyTypes =>
    [
        PolicyType.DepositMaxAmount,
        PolicyType.WithdrawMaxAmount,
        PolicyType.TransferInMaxAmount,
        PolicyType.TransferOutMaxAmount,
        PolicyType.PurchaseInMaxAmount,
        PolicyType.PurchaseMaxAmount,
        PolicyType.SettlementMaxAmount
    ];

    public async Task<ErrorOr<Success>> ValidateAsync(PolicyValidationContext policyContext, PolicyItem policyItem, CancellationToken cancellationToken)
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
            var transactionsAmount = await GetRelatedTransactionsAmount(policyContext, policyValue, cancellationToken);

            return policyValue.Amount > transactionsAmount + policyContext.Amount
                ? new Success() :
                Error.Failure(code: PolicyErrors.DisAllowedTransactionType);
        }
        catch (Exception e)
        {
            logger.LogError(e, e.Message);
            return ErrorOr<Success>.From([Error.Failure(code: PolicyErrors.InvalidPolicy)]);
        }
    }

    public Type PolicyValueType => typeof(ObjectPermissionModel);

    private async Task<decimal> GetRelatedTransactionsAmount(PolicyValidationContext policyContext,
        ObjectPermissionModel policyValue,
        CancellationToken cancellationToken)
    {
        var startTime = DateTime.UtcNow;
        var endTime = DateTime.UtcNow;
        switch (policyValue.PeriodLimit)
        {
            case PolicyPeriodLimit.Daily:
                startTime = startTime.AddDays(-1);
                break;

            case PolicyPeriodLimit.Weakly:
                startTime = startTime.AddDays(-7);
                break;

            case PolicyPeriodLimit.Monthly:
                startTime = startTime.AddDays(-30);
                break;

            case PolicyPeriodLimit.Hourly:
                startTime = startTime.AddHours(-1);
                break;

            case PolicyPeriodLimit.CurrentValue:
                return 0;
        }
        var transactionsAmount = await transactionRepository.GetTransactionsSumByPeriodAsync(
            walletId: policyContext.WalletId,
            pocketId: policyContext.PocketId,
            startTime: startTime,
            endTime: endTime,
            transactionType: policyContext.TransactionType,
            cancellationToken: cancellationToken);
        return transactionsAmount;
    }

    public readonly struct ObjectPermissionModel(decimal amount, PolicyPeriodLimit periodLimit)
    {
        public decimal Amount { get; init; } = amount;

        public PolicyPeriodLimit PeriodLimit { get; init; } = periodLimit;
    };
}