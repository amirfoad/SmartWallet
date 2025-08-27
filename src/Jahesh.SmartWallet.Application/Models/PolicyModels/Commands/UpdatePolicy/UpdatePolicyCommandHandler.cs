using ErrorOr;
using Jahesh.SmartWallet.Application.Contracts.Services;
using Jahesh.SmartWallet.Application.Models.Common;
using Jahesh.SmartWallet.Domain.Contracts.Repositories;
using Jahesh.SmartWallet.Domain.PolicyAggregate;
using Mediator;

namespace Jahesh.SmartWallet.Application.Models.PolicyModels;

public class UpdatePolicyCommandHandler
    (IPolicyRepository policyRepository, IPolicyItemValueValidator policyItemValueValidator)
 : IRequestHandler<UpdatePolicyCommand, ServiceCommandResult<PolicyDetailedDto>>
{
    public async ValueTask<ServiceCommandResult<PolicyDetailedDto>> Handle(UpdatePolicyCommand request, CancellationToken cancellationToken)
    {
        var policy = await policyRepository.FindByIdAsync(request.PolicyId, cancellationToken);
        if (policy is null)
        {
            return ServiceCommandResult<PolicyDetailedDto>.Failure(
                "",
                Error.NotFound(
                PolicyErrors.PolicyNotFound,
                $"Policy with ID {request.PolicyId} does not exist."));
        }

        var items = request.Items.OrderBy(x => x.Priority).ToList();
        var validationResult = policyItemValueValidator.ValidateRequestItems(items);
        if (validationResult.IsError)
        {
            return ServiceCommandResult<PolicyDetailedDto>.Failure(
                "",
                validationResult.Errors);
        }
        var policyItems = items.Select(item => PolicyItem.Create(item.PolicyType, item.PolicyValue, item.Priority)).ToList();
        if (policyItems.Any(item => item.IsError))
        {
            return ServiceCommandResult<PolicyDetailedDto>.Failure(
                "",
                policyItems
                    .Where(item => item.IsError).SelectMany(item => item.Errors).ToList());
        }
        var result = policy.Update(request.Name, request.Description, policyItems.Select(item => item.Value).ToList());
        if (result.IsError)
        {
            return ServiceCommandResult<PolicyDetailedDto>.Failure(
                "",
                result.Errors);
        }
        policyRepository.Update(policy);
        return ServiceCommandResult<PolicyDetailedDto>.Success(
            "",
            (PolicyDetailedDto)policy);
    }
}