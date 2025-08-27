namespace Jahesh.SmartWallet.Domain.WalletAggregateRoot;

public static class WalletErrors
{
    public const string WalletNotFound = "Wallet.WalletNotFound";

    public const string PocketNotFound = "Wallet.PocketNotFound";
    public const string TrackingIdInvalid = "Wallet.TrackingIdInvalid";
    public const string UserIsNotUnique = "Wallet.UserIsNotUnique";

    public const string InvalidCurrency = "Wallet.InvalidCurrency";
    public const string SameSourceAndDestinationWallet = "Wallet.SameSourceAndDestinationWallet";
    public const string PurchaseNotAllowed = "Wallet.PurchaseNotAllowed";
    public const string InvalidUniqueIdOrOwnerId = "Wallet.InvalidUniqueIdOrOwnerId";
    public const string InvalidOwner = "Wallet.InvalidOwner";
}