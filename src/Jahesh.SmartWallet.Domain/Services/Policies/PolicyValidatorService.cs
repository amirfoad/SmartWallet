using ErrorOr;
using Jahesh.SmartWallet.Domain.Contracts;
using Jahesh.SmartWallet.Domain.PolicyAggregate;
using Microsoft.Extensions.Logging;

namespace Jahesh.SmartWallet.Domain.Services;

public class PolicyValidatorService : IPolicyValidatorService
{
    private readonly IPolicyValidatorStrategy _policyValidatorStrategy;
    private readonly ILogger<PolicyValidatorService> _logger;

    public PolicyValidatorService(
        IPolicyValidatorStrategy policyValidatorStrategy,
        ILogger<PolicyValidatorService> logger)
    {
        _policyValidatorStrategy = policyValidatorStrategy;
        _logger = logger;
    }

    public async Task<ErrorOr<Success>> ValidateAsync(PolicyValidationContext policyContext,
        CancellationToken cancellationToken)
    {
        foreach (var relevantPolicyItem in policyContext.AllPolicyItems)
        {
            var result = await ValidateAsync(policyContext, relevantPolicyItem.PolicyItem, cancellationToken);
            if (result.IsError)
                return result;
            relevantPolicyItem.IsValid = true;
        }

        return new Success();
    }

    private Task<ErrorOr<Success>> ValidateAsync(PolicyValidationContext policyContext, PolicyItem policyItem, CancellationToken cancellationToken)
    {
        var policyRule = _policyValidatorStrategy.GetPolicyRule(policyItem.PolicyType);
        if (policyRule is null)
        {
            _logger.LogError("Policy rule not found {PolicyType}", policyItem.PolicyType);
            return Task.FromResult(ErrorOr<Success>.From([Error.Failure(code: PolicyErrors.InvalidPolicy)]));
        }
        return policyRule.ValidateAsync(policyContext, policyItem, cancellationToken);
    }
}