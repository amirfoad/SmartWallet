namespace Jahesh.SmartWallet.Application.Models;

public record WalletBalanceRequestDto
{
    public WalletBalanceRequestDto(Guid walletId, Guid? pocketId)
    {
        WalletId = walletId;
        PocketId = pocketId;
    }

    public Guid WalletId { get; set; }
    public Guid? PocketId { get; set; }
}