using Jahesh.SmartWallet.Domain.PolicyAggregate;

namespace Jahesh.SmartWallet.Domain.Dto;

public class PolicyItemValidateModel
{
    public PolicyItemValidateModel(PolicyItem policyItem, bool isValid)
    {
        PolicyItem = policyItem;
        IsValid = isValid;
    }

    public PolicyItem PolicyItem { get; init; }
    public bool IsValid { get; set; }
}