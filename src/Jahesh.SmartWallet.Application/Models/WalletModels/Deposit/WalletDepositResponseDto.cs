namespace Jahesh.SmartWallet.Application.Models;

public readonly struct WalletDepositResponseDto
{
    public Guid WalletId { get; }
    public Guid? PocketId { get; }
    public string CurrencyCode { get; }
    public decimal Amount { get; }
    public string Description { get; }
    public string ReferenceId { get; }
    public string TrackingId { get; }

    public WalletDepositResponseDto(Guid walletId,
     Guid? pocketId,
      string currencyCode,
      decimal amount,
      string description,
      string trackingId,
       string referenceId)
    {
        WalletId = walletId;
        PocketId = pocketId;
        CurrencyCode = currencyCode;
        Amount = amount;
        Description = description;
        ReferenceId = referenceId;
        TrackingId = trackingId;
    }
}