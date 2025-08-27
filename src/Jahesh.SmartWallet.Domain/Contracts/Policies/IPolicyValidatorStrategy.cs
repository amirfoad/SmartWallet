namespace Jahesh.SmartWallet.Domain.Contracts;

public interface IPolicyValidatorStrategy
{
    IPolicyRule? GetPolicyRule(string policyType);
}