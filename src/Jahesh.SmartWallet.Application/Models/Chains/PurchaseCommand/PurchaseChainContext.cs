using Jahesh.SmartWallet.Application.Models.Common;
using Jahesh.SmartWallet.Application.Models.WalletModels.Commands.WalletPurchase;
using Jahesh.SmartWallet.Application.Models.WalletModels.Purchase;
using Jahesh.SmartWallet.Domain.Transaction;
using Jahesh.SmartWallet.Domain.WalletAggregateRoot;
using Mediator;

namespace Jahesh.SmartWallet.Application.Models.Chains;

public class PurchaseChainContext
: BaseChainContext,
IRequest<ServiceCommandResult<WalletPurchaseResponseDto?>>
{
    private PurchaseChainContext(
     WalletPurchaseCommand command,
        string destinationWalletUserUniqueId) :
        base(TransactionType.PurchaseOut,
        command,
        command.GetType(),
        command.SourceWalletId)
    {
        DestinationWalletUserUniqueId = destinationWalletUserUniqueId;
    }

    public string DestinationWalletUserUniqueId { get; }
    public Guid? DestinationWalletId { get; set; }
    public Wallet? DestinationWallet { get; set; }
    public TransactionType DestinationTransactionType = TransactionType.PurchaseIn;

    public static PurchaseChainContext Create(
        Guid sourceWalletId,
        decimal amount,
        string description,
        string trackingId,
        Guid? sourcePocketId,
        string? currencyCode,
        string destinationWalletUserUniqueId) =>
        new(new WalletPurchaseCommand(
                sourcePocketId,
                destinationWalletUserUniqueId,
                currencyCode,
                amount,
                description,
                trackingId,
                sourceWalletId
                ),
            destinationWalletUserUniqueId);
}