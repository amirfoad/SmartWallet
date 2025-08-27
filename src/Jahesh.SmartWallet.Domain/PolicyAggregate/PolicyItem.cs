using System.Text.Json;
using ErrorOr;
using Jahesh.SmartWallet.Domain.Common;

namespace Jahesh.SmartWallet.Domain.PolicyAggregate;

public class PolicyItem : ValueObject
{
    private PolicyItem()
    {
        //EF
    }

    private PolicyItem(string policyType, object policyValue, int priority)
    {
        if (policyValue is null)
            throw new ArgumentNullException(nameof(policyValue));

        PolicyType = policyType;
        Priority = priority;
        PolicyValueJson = JsonSerializer.Serialize(policyValue);
    }

    public static ErrorOr<PolicyItem> Create(string policyType, object policyValue, int? priority = 1)
    {
        if (PolicyAggregate.PolicyType.IsValidPolicyType(policyType) == false)
        {
            return Error.Validation(
                PolicyItemErrors.InvalidType,
                $"Policy item type {policyType} is not valid.");
        }
        return new PolicyItem(policyType, policyValue, priority ?? 1);
    }

    public Guid PolicyId { get; set; }
    public string PolicyType { get; set; }
    public string PolicyValueJson { get; set; }
    public int Priority { get; set; }

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return PolicyId;
        yield return PolicyType;
        yield return PolicyValueJson;
    }
}