namespace Jahesh.SmartWallet.Application.Models;

public struct WalletWithdrawRequestDto
{
    public Guid? PocketId { get; set; }
    public string? CurrencyCode { get; set; }
    public decimal Amount { get; set; }
    public string Description { get; set; }
    public string TrackingId { get; set; }

    public WalletWithdrawRequestDto(
     decimal amount,
      string description,
      string trackingId,
       Guid? pocketId = null,
       string? currencyCode = null)
    {
        PocketId = pocketId;
        CurrencyCode = currencyCode;
        Amount = amount;
        Description = description;
        TrackingId = trackingId;
    }
}