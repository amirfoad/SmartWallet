namespace Jahesh.SmartWallet.Application.Models;

public readonly struct WalletTransactionsDto
{
    public Guid WalletId { get; }
    public Guid? PocketId { get; }
    public List<TransactionDto> Transactions { get; }

    public WalletTransactionsDto(Guid walletId, Guid? pocketId, List<TransactionDto> transactions)
    {
        WalletId = walletId;
        PocketId = pocketId;
        Transactions = transactions;
    }
}