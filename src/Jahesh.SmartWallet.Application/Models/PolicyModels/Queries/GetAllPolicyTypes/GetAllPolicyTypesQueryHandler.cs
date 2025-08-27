using Jahesh.SmartWallet.Application.Models.Common;
using Jahesh.SmartWallet.Domain.Contracts;
using Jahesh.SmartWallet.Domain.PolicyAggregate;
using Mediator;

namespace Jahesh.SmartWallet.Application.Models.PolicyModels;

public class GetAllPolicyTypesQueryHandler
    (IPolicyValidatorStrategy policyValidatorStrategy)
: IRequestHandler<GetAllPolicyTypesQuery, ServiceQueryResult<AllPolicyTypeResponse>>
{
    public async ValueTask<ServiceQueryResult<AllPolicyTypeResponse>> Handle(GetAllPolicyTypesQuery request, CancellationToken cancellationToken)
    {
        var policyTypes = PolicyType.GetAllPolicyTypes();
        var policyTypeDtos = policyTypes.Select(pt => new PolicyTypeDto(
            Type: pt,
            Description: PolicyType.Describe(pt),
            ValueTemplate: GetValueTemplate(pt)
        )).ToList();
        var response = new AllPolicyTypeResponse(PolicyTypes: policyTypeDtos);
        return ServiceQueryResult<AllPolicyTypeResponse>.Success(response);
    }

    private object? GetValueTemplate(string policyType)
    {
        var policyRule = policyValidatorStrategy.GetPolicyRule(policyType);
        if (policyRule == null)
        {
            return null; // or throw an exception if appropriate
        }
        var type = policyRule.PolicyValueType;
        var instance = Activator.CreateInstance(type);
        return instance;
    }
}