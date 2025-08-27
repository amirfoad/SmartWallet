namespace Jahesh.SmartWallet.Domain.PolicyAggregate;

public class NumericPolicyObject
{
    public decimal Amount { get; set; }
    public PolicyPeriodLimit PeriodLimit { get; set; }
}