namespace Jahesh.SmartWallet.Application.Models.WalletModels.Purchase
{
    public record WalletPurchaseResponseDto
    {
        public WalletPurchaseResponseDto(string sourceWalletUserUniqueId
            , Guid? sourcePocketId
            , Guid destinationWalletId
            , Guid? destinationPocketId
            , string currencyCode
            , decimal amount
            , string description
            , string referenceId
            , string trackingId)
        {
            SourceWalletUserUniqueId = sourceWalletUserUniqueId;
            SourcePocketId = sourcePocketId;
            DestinationWalletId = destinationWalletId;
            DestinationPocketId = destinationPocketId;
            CurrencyCode = currencyCode;
            Amount = amount;
            Description = description;
            ReferenceId = referenceId;
            TrackingId = trackingId;
        }

        public string SourceWalletUserUniqueId { get; }
        public Guid? SourcePocketId { get; }
        public Guid DestinationWalletId { get; }
        public Guid? DestinationPocketId { get; }
        public string CurrencyCode { get; }
        public decimal Amount { get; }
        public string Description { get; }
        public string ReferenceId { get; }
        public string TrackingId { get; }
    }
}