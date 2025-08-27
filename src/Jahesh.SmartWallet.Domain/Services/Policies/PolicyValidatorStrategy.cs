using Jahesh.SmartWallet.Domain.Contracts;
using Microsoft.Extensions.DependencyInjection;

namespace Jahesh.SmartWallet.Domain.Services;

public class PolicyValidatorStrategy : IPolicyValidatorStrategy
{
    private readonly List<IPolicyRule> _policyRules;

    public PolicyValidatorStrategy(IServiceProvider serviceProvider)
    {
        _policyRules = serviceProvider.GetServices<IPolicyRule>().ToList();
    }

    public IPolicyRule? GetPolicyRule(string policyType)
    {
        return _policyRules.FirstOrDefault(x => x.PolicyTypes.Contains(policyType));
    }
}