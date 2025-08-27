using Jahesh.SmartWallet.Application.Models.Common;
using Jahesh.SmartWallet.Domain.Contracts.Repositories;
using Mediator;

namespace Jahesh.SmartWallet.Application.Models.PolicyModels;

public class GetAllPoliciesQueryHandler
(IPolicyRepository policyRepository)
    : IRequestHandler<GetAllPoliciesQuery, ServiceQueryResult<List<PolicyModel>>>
{
    public async ValueTask<ServiceQueryResult<List<PolicyModel>>> Handle(GetAllPoliciesQuery request, CancellationToken cancellationToken)
    {
        var all = await policyRepository.ListAllAsync(cancellationToken);
        return all.Select(x => new PolicyModel(x.PolicyName, x.PolicyDescription, x.Id)).ToList();
    }
}