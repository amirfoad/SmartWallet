using Jahesh.SmartWallet.Application.Contracts.Services;
using Jahesh.SmartWallet.Application.Models.Common;
using Jahesh.SmartWallet.Domain.Contracts.Repositories;
using Jahesh.SmartWallet.Domain.PolicyAggregate;
using Mediator;

namespace Jahesh.SmartWallet.Application.Models.PolicyModels;

public class CreatePolicyCommandHandler
    (IPolicyRepository policyRepository,
    IPolicyItemValueValidator policyItemValueValidator)
 : IRequestHandler<CreatePolicyCommand, ServiceCommandResult<PolicyDetailedDto>>
{
    public async ValueTask<ServiceCommandResult<PolicyDetailedDto>> Handle(CreatePolicyCommand request, CancellationToken cancellationToken)
    {
        var validationResult = policyItemValueValidator.ValidateRequestItems(request.Items);
        if (validationResult.IsError)
        {
            return ServiceCommandResult<PolicyDetailedDto>.Failure("", validationResult.Errors);
        }
        var policyItems =
        request.Items.Select(item => PolicyItem.Create(item.PolicyType, item.PolicyValue, item.Priority)).ToList();
        if (policyItems.Any(item => item.IsError))
        {
            return ServiceCommandResult<PolicyDetailedDto>.Failure("",
                policyItems
                    .Where(item => item.IsError).SelectMany(item => item.Errors).ToList());
        }

        var policy = Policy.Create(
            request.PolicyName,
            request.Description,
            policyItems.Select(item => item.Value).ToList()
        );
        if (policy.IsError)
        {
            return ServiceCommandResult<PolicyDetailedDto>.Failure("", policy.Errors);
        }
        await policyRepository.AddAsync(policy.Value, cancellationToken);
        return ServiceCommandResult<PolicyDetailedDto>.Success("",
            (PolicyDetailedDto)policy.Value);
    }
}