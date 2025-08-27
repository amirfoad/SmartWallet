using Asp.Versioning;
using Jahesh.SmartWallet.Api.Helper;
using Jahesh.SmartWallet.Application.Models.Common;
using Jahesh.SmartWallet.Application.Models.PolicyModels;
using Mediator;
using Microsoft.AspNetCore.Mvc;

namespace Jahesh.SmartWallet.Api.Controllers;

/// <summary>
/// Controller for managing wallet policies.
/// </summary>
/// <param name="logger"></param>
/// <param name="mediator"></param>
[ApiVersion(1)]
public class PolicyController(ILogger<PolicyController> logger, IMediator mediator) : BaseController
{
    /// <summary>
    /// Retrieves all policies
    /// </summary>
    /// <param name="ct"></param>
    /// <returns></returns>
    [HttpGet(Name = "GetAllPolicies")]
    [ProducesResponseType(typeof(List<PolicyModel>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ServiceQueryResult<List<PolicyModel>>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetList(CancellationToken ct)
    {
        var query = new GetAllPoliciesQuery();
        var transactions = await mediator.Send(query, ct);
        return OperationResult(transactions);
    }

    /// <summary>
    /// Creates a new policy.
    /// </summary>
    /// <param name="request">
    /// contains the details of the policy to be created.
    /// </param>
    /// <param name="ct"></param>
    /// <returns></returns>
    [HttpPost(Name = "CreatePolicy")]
    [ProducesResponseType(typeof(PolicyDetailedDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ServiceQueryResult<PolicyDetailedDto>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> CreatePolicy([FromBody] CreatePolicyDto request, CancellationToken ct)
    {
        var command = new CreatePolicyCommand(request.Name, request.Description, request.PolicyItems
        .Select(x => new CreatePolicyItemModel(x.PolicyType, x.PolicyValue, x.Priority)).ToList());
        var result = await mediator.Send(command, ct);
        return OperationResult(result);
    }

    /// <summary>
    /// Updates an existing policy.
    /// </summary>
    /// <param name="policyId">policy id </param>
    /// <param name="request">
    /// contains the updated policy details.
    /// </param>
    /// <param name="ct"></param>
    /// <returns></returns>
    [HttpPut(template: "{policyId}", Name = "UpdatePolicy")]
    [ProducesResponseType(typeof(PolicyDetailedDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ServiceQueryResult<PolicyDetailedDto>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> UpdatePolicy(Guid policyId, [FromBody] UpdatePolicyDto request, CancellationToken ct)
    {
        var command = new UpdatePolicyCommand(policyId, request.Name, request.Description, request.PolicyItems
        .Select(x => new CreatePolicyItemModel(x.PolicyType, x.PolicyValue, x.Priority)).ToList());
        var result = await mediator.Send(command, ct);
        return OperationResult(result);
    }

    /// <summary>
    /// Retrieves a policy by its ID.
    /// </summary>
    /// <param name="policyId"></param>
    /// <param name="ct"></param>
    /// <returns></returns>
    [HttpGet(template: "{policyId}", Name = "GetPolicyById")]
    [ProducesResponseType(typeof(PolicyDetailedDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ServiceQueryResult<PolicyDetailedDto>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetPolicyById(Guid policyId, CancellationToken ct)
    {
        var query = new GetPolicyByIdQuery(policyId);
        var result = await mediator.Send(query, ct);
        return OperationResult(result);
    }

    /// <summary>
    /// Retrieves all policy types
    /// </summary>
    /// <param name="ct"></param>
    /// <returns></returns>
    [HttpGet(template: "Types", Name = "GetAllPolicyTypes")]
    [ProducesResponseType(typeof(AllPolicyTypeResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ServiceQueryResult<AllPolicyTypeResponse>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetAllPolicyTypes(CancellationToken ct)
    {
        var query = new GetAllPolicyTypesQuery();
        var result = await mediator.Send(query, ct);
        return OperationResult(result);
    }
}