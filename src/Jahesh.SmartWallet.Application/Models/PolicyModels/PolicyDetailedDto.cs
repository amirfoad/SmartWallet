using Jahesh.SmartWallet.Domain.PolicyAggregate;

namespace Jahesh.SmartWallet.Application.Models.PolicyModels;

public record PolicyDetailedDto(string Name, string Description, Guid Id, List<PolicyItemDto> Items)
{
    public static implicit operator PolicyDetailedDto(Policy policy) =>
        new(policy.PolicyName, policy.PolicyDescription, policy.Id, policy.PolicyItems.Select(x => (PolicyItemDto)x).ToList());
};