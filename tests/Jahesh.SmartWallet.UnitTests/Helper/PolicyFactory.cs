using Jahesh.SmartWallet.Domain.PolicyAggregate;

namespace Jahesh.SmartWallet.UnitTests.Helper;

public static class PolicyFactory
{
    public static Policy CreatePolicy(
        List<PolicyItem>? policyItems = null,
        Guid? id = null)
    {
        policyItems ??= [PolicyItem.Create(PolicyType.Deposit, "100").Value];

        var policyResult = Policy.Create(
            StaticValues.PolicyStatic.Name,
            StaticValues.PolicyStatic.Description,
            policyItems);
        return policyResult.Value;
    }

    public static PolicyItem CreatePolicyItem(string? policyType = null, object? policyValue = null)
    {
        policyType ??= PolicyType.Deposit;
        policyValue ??= true;
        return PolicyItem.Create(policyType, policyValue).Value;
    }
}