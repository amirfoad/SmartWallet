namespace Jahesh.SmartWallet.Application.Models.WalletModels.Purchase
{
    public struct WalletPurchaseRequestDto
    {
        public WalletPurchaseRequestDto(
            string destinationWalletUserUniqueId
            , Guid? sourcePocketId
            , Guid sourceWalletId
            , string? currencyCode
            , decimal amount
            , string description
            , string trackingId)
        {
            DestinationWalletUserUniqueId = destinationWalletUserUniqueId;
            SourcePocketId = sourcePocketId;
            SourceWalletId = sourceWalletId;
            CurrencyCode = currencyCode;
            Amount = amount;
            Description = description;
            TrackingId = trackingId;
        }

        public string DestinationWalletUserUniqueId { get; set; }
        public Guid? SourcePocketId { get; set; }
        public Guid SourceWalletId { get; set; }
        public string? CurrencyCode { get; set; }
        public decimal Amount { get; set; }
        public string Description { get; set; }
        public string TrackingId { get; set; }
    }
}