namespace Jahesh.SmartWallet.Application.Models;

public struct WalletTransferRequestDto
{
    public Guid SourceWalletId { get; set; }
    public Guid? SourcePocketId { get; set; }
    public Guid DestinationWalletId { get; set; }
    public Guid? DestinationPocketId { get; set; }
    public string? CurrencyCode { get; set; }
    public decimal Amount { get; set; }
    public string Description { get; set; }
    public string TrackingId { get; set; }

    public WalletTransferRequestDto(
        Guid sourceWalletId,
        Guid destinationWalletId,
        decimal amount,
        string description,
        string trackingId,
        Guid? sourcePocketId = null,
        Guid? destinationPocketId = null,
        string? currencyCode = null)
    {
        SourceWalletId = sourceWalletId;
        SourcePocketId = sourcePocketId;
        DestinationWalletId = destinationWalletId;
        DestinationPocketId = destinationPocketId;
        CurrencyCode = currencyCode;
        Amount = amount;
        Description = description;
        TrackingId = trackingId;
    }
}