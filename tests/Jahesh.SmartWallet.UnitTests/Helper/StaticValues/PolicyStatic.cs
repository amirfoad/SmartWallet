using Jahesh.SmartWallet.Domain.PolicyAggregate;

namespace Jahesh.SmartWallet.UnitTests.Helper;

public static partial class StaticValues
{
    public static class PolicyStatic
    {
        public static List<PolicyItem> EmptyPolicyItems = new();
        public static Guid PersonalWalletPolicyId = Guid.NewGuid();
        public static Guid PersonalWalletPolicyId2 = Guid.NewGuid();
        public static Guid PersonalWalletPolicyId3 = Guid.NewGuid();
        public static Guid BusinessWalletPolicyId = Guid.NewGuid();
        public static string Description = "Policy description";
        public static string Name = "Policy name";
    }
}