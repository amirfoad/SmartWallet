namespace Jahesh.SmartWallet.Domain.PolicyAggregate;

public static class PolicyErrors
{
    public const string NoPolicyItems = "Policy.NoPolicyItems";
    public const string InvalidMinAndMaxAmount = "Policy.InvalidMinAndMaxAmount";
    public const string DuplicatePolicyItemTypes = "Policy.DuplicatePolicyItemTypes";
    public const string InvalidPolicy = "Policy.InvalidPolicy";
    public const string PolicyNotFound = "Policy.PolicyNotFound";
    public const string DisAllowedTransactionType = "Policy.DisAllowedTransactionType";
    public const string ParentPolicyNotFound = "Policy.ParentPolicyNotFound";
    public const string InvalidPolicyValue = "Policy.InvalidPolicyValues";
    public const string InvalidPolicyName = "Policy.InvalidPolicyName";
    public const string InvalidPolicyDescription = "Policy.InvalidPolicyDescription";
}