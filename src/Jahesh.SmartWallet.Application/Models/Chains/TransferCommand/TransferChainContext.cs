using Jahesh.SmartWallet.Application.Models.Common;
using Jahesh.SmartWallet.Application.Models.WalletModels;
using Jahesh.SmartWallet.Domain.Common;
using Jahesh.SmartWallet.Domain.Transaction;
using Jahesh.SmartWallet.Domain.WalletAggregateRoot;
using Mediator;

namespace Jahesh.SmartWallet.Application.Models.Chains;

public class TransferChainContext
: BaseChainContext,
IRequest<ServiceCommandResult<WalletTransferResponseDto?>>
{
    private TransferChainContext(
     WalletTransferCommand command,
        Guid destinationWalletId) :
        base(TransactionType.TransferOut,
        command,
        command.GetType(),
        command.SourceWalletId)
    {
        DestinationWalletId = destinationWalletId;
    }

    public Guid DestinationWalletId { get; set; }
    public Wallet? DestinationWallet { get; set; }
    public TransactionType DestinationTransactionType = TransactionType.TransferIn;

    public static TransferChainContext Create(
        Guid sourceWalletId,
        Guid destinationWalletId,
        decimal amount,
        string description,
        string trackingId,
        Guid? sourcePocketId = null,
        Guid? destinationPocketId = null,
        string? currencyCode = Currency.IRR) => new(new WalletTransferCommand(
            sourceWalletId,
            destinationWalletId,
            amount,
            description,
            trackingId,
            sourcePocketId,
            destinationPocketId,
            currencyCode),
            destinationWalletId);
}