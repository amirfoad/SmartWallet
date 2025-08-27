namespace Jahesh.SmartWallet.Application.Models;

public record WalletWithdrawResponseDto
{
    public Guid WalletId { get; }
    public Guid? PocketId { get; }
    public string CurrencyCode { get; }
    public decimal Amount { get; }
    public string Description { get; }
    public string ReferenceId { get; }
    public string TrackingId { get; }

    public WalletWithdrawResponseDto(Guid walletId,
      Guid? pocketId,
      string currencyCode,
      decimal amount,
      string description,
      string referenceId,
      string trackingId)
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