using Jahesh.SmartWallet.Application.Models.Common;
using Mediator;

namespace Jahesh.SmartWallet.Application.Models.PolicyModels;

public record GetPolicyByIdQuery(Guid PolicyId)
    : IRequest<ServiceQueryResult<PolicyDetailedDto>>;