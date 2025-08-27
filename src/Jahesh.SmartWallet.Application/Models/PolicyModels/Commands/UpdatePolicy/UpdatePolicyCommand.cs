using Jahesh.SmartWallet.Application.Models.Common;
using Mediator;

namespace Jahesh.SmartWallet.Application.Models.PolicyModels;

public record UpdatePolicyCommand(Guid PolicyId, string? Name, string? Description, List<CreatePolicyItemModel> Items)
    : IRequest<ServiceCommandResult<PolicyDetailedDto>>;