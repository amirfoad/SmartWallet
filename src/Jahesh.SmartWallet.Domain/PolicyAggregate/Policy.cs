using ErrorOr;
using Jahesh.SmartWallet.Domain.Common;
using Jahesh.SmartWallet.Domain.Transaction;

namespace Jahesh.SmartWallet.Domain.PolicyAggregate;

public class Policy : AggregateRoot
{
    public string PolicyName { get; set; }
    public string PolicyDescription { get; set; }
    public List<PolicyItem> PolicyItems { get; } = new();

    private Policy()
    : base(Guid.NewGuid())
    {
        //ef
    }

    private Policy(string policyName,
        string policyDescription,
        List<PolicyItem> policyItems,
        Guid? id = null) : base(id)
    {
        PolicyName = policyName;
        PolicyDescription = policyDescription;
        PolicyItems = policyItems;
    }

    public static ErrorOr<Policy> Create(string policyName,
        string policyDescription,
        List<PolicyItem> policyItems)
    {
        if (string.IsNullOrEmpty(policyName))
        {
            return Error.Validation(
                PolicyErrors.InvalidPolicyName,
                "Policy name cannot be null or empty.");
        }
        if (string.IsNullOrEmpty(policyDescription))
        {
            return Error.Validation(
                PolicyErrors.InvalidPolicyDescription,
                "Policy description cannot be null or empty.");
        }
        if (policyItems == null || policyItems.Count == 0)
        {
            return Error.Validation(
                PolicyErrors.NoPolicyItems,
                "Policy must have at least one policy item.");
        }
        var result = ValidatePolicyItems(new(), policyItems);
        if (result.IsError)
        {
            return result.Errors;
        }
        return new Policy(policyName, policyDescription, policyItems);
    }

    public ErrorOr<Success> Update(string? policyName,
        string? policyDescription,
        List<PolicyItem> policyItems)
    {
        if (!string.IsNullOrEmpty(policyName))
        {
            PolicyName = policyName;
        }
        if (!string.IsNullOrEmpty(policyDescription))
        {
            PolicyDescription = policyDescription;
        }
        var result = ValidatePolicyItems(new(), policyItems);
        if (result.IsError)
        {
            return result.Errors;
        }
        PolicyItems.Clear();
        PolicyItems.AddRange(policyItems);
        return new Success();
    }

    public List<PolicyItem> GetRelevantPolicyItems(TransactionType transactionType)
    {
        var relevantPolicyTypes = PolicyType.GetRelevantPolicyTypes(transactionType);
        return PolicyItems
            .OrderBy(x => x.Priority)
            .Where(x => relevantPolicyTypes.Contains(x.PolicyType))
            .ToList();
    }

    private static ErrorOr<Success> ValidatePolicyItems(List<PolicyItem> existsItems, List<PolicyItem> policyItems)
    {
        var errors = new List<Error>();
        foreach (var item in policyItems)
        {
            var result = ValidatePolicyItem(existsItems, item);
            if (result.IsError)
            {
                errors.AddRange(result.Errors);
            }
        }
        return errors.Count > 0 ? ErrorOr<Success>.From(errors) : new Success();
    }

    private static ErrorOr<Success> ValidatePolicyItem(List<PolicyItem> existsItems, PolicyItem policyItem)
    {
        if (existsItems.Any(x => x.PolicyType == policyItem.PolicyType))
        {
            return Error.Conflict(
                PolicyErrors.DuplicatePolicyItemTypes,
                $"Policy item with type {policyItem.PolicyType} already exists in this policy.");
        }
        if (string.IsNullOrEmpty(policyItem.PolicyType))
        {
            return Error.Validation(
                PolicyItemErrors.InvalidType,
                "Policy item type cannot be null or empty.");
        }
        if (policyItem.PolicyValueJson == null)
        {
            return Error.Validation(
                PolicyItemErrors.InvalidType,
                "Policy item value cannot be null.");
        }
        var parentPolicy = PolicyType.GetParentPolicy(policyItem.PolicyType);
        if (existsItems.All(x => x.PolicyType != parentPolicy) && parentPolicy != policyItem.PolicyType)
        {
            return Error.Validation(
                PolicyErrors.ParentPolicyNotFound,
                $"Invalid policy type: {policyItem.PolicyType}. The should be defined after {parentPolicy} policy.");
        }
        existsItems.Add(policyItem);
        return new Success();
    }
}