namespace Jahesh.SmartWallet.Application.Models;

public record WalletTransferResponseDto
{
    public Guid SourceWalletId { get; }
    public Guid? SourcePocketId { get; }
    public Guid DestinationWalletId { get; }
    public Guid? DestinationPocketId { get; }
    public string CurrencyCode { get; }
    public decimal Amount { get; }
    public string Description { get; }
    public string ReferenceId { get; }
    public string TrackingId { get; }

    public WalletTransferResponseDto(
        Guid sourceWalletId,
        Guid destinationWalletId,
        Guid? sourcePocketId,
        Guid? destinationPocketId,
      string currencyCode,
      decimal amount,
      string description,
      string referenceId,
      string trackingId)
    {
        SourceWalletId = sourceWalletId;
        SourcePocketId = sourcePocketId;
        DestinationWalletId = destinationWalletId;
        DestinationPocketId = destinationPocketId;
        CurrencyCode = currencyCode;
        Amount = amount;
        Description = description;
        ReferenceId = referenceId;
        TrackingId = trackingId;
    }
}