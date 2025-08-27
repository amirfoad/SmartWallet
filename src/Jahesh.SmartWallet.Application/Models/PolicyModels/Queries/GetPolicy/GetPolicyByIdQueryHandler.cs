using ErrorOr;
using Jahesh.SmartWallet.Application.Models.Common;
using Jahesh.SmartWallet.Domain.Contracts.Repositories;
using Jahesh.SmartWallet.Domain.PolicyAggregate;
using Mediator;

namespace Jahesh.SmartWallet.Application.Models.PolicyModels;

public class GetPolicyByIdQueryHandler
    (IPolicyRepository policyRepository)
    : IRequestHandler<GetPolicyByIdQuery, ServiceQueryResult<PolicyDetailedDto>>
{
    public async ValueTask<ServiceQueryResult<PolicyDetailedDto>> Handle(GetPolicyByIdQuery request, CancellationToken cancellationToken)
    {
        var policy = await policyRepository.FindByIdAsync(request.PolicyId, cancellationToken);
        if (policy is null)
        {
            return ServiceQueryResult<PolicyDetailedDto>.Failure(Error.NotFound(code: PolicyErrors.PolicyNotFound, description: "Policy not found."));
        }
        return ServiceQueryResult<PolicyDetailedDto>.Success((PolicyDetailedDto)policy);
    }
}