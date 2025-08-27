using Jahesh.SmartWallet.Application.Helpers;

namespace Jahesh.SmartWallet.UnitTests.Helper;

public static partial class StaticValues
{
    public static class WalletServiceStatic
    {
        public static string ReferenceId = "wallet-service-1";

        //description
        public static string Description = "wallet service description";

        //tracking id
        public static string TrackingId = TrackingIdHelper.GenerateTrackingId();

        private static Guid? _walletId;
        public static Guid WalletId => _walletId ??= Guid.NewGuid();

        private static Guid? _defaultPocketId;
        public static Guid DefaultPocketId => _defaultPocketId ??= Guid.NewGuid();
    }
}