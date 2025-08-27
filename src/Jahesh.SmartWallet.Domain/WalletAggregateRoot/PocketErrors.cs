namespace Jahesh.SmartWallet.Domain.WalletAggregateRoot;

public static class PocketErrors
{
    public const string InsufficientFunds = "Pocket.InsufficientFunds";
    public const string InvalidAmount = "Pocket.InvalidAmount";
    public const string CurrencyMismatch = "Pocket.CurrencyMismatch";
    public const string CreationFailure = "Pocket.CreationFailure";
    public const string DisAllowedTransactionType = "Pocket.DisAllowedTransactionType";
    public const string InvalidPocketName = "Pocket.InvalidPocketName";
    public const string Duplicate = "Pocket.Duplicate";
}