using Jahesh.SmartWallet.Application.Models.Common;
using Mediator;

namespace Jahesh.SmartWallet.Application.Models.PolicyModels;

public record CreatePolicyCommand(string PolicyName, string Description, List<CreatePolicyItemModel> Items)
: IRequest<ServiceCommandResult<PolicyDetailedDto>>;