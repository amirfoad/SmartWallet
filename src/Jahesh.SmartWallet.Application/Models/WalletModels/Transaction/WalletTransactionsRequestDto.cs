namespace Jahesh.SmartWallet.Application.Models;

public record WalletTransactionsRequestDto
{
    public Guid? PocketId { get; set; }
    public uint? PageIndex { get; set; } = 0;
    public uint? PageSize { get; set; } = 10;
    public DateTime? FromDate { get; set; }
    public DateTime? ToDate { get; set; }
}