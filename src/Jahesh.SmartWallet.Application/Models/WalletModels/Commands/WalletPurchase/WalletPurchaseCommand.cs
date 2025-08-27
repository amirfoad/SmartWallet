using Jahesh.SmartWallet.Application.Models.Common;
using Jahesh.SmartWallet.Application.Models.WalletModels.Purchase;
using Jahesh.SmartWallet.Domain.WalletAggregateRoot;
using Mediator;

namespace Jahesh.SmartWallet.Application.Models.WalletModels.Commands.WalletPurchase;

public class WalletPurchaseCommand :
    BaseTransactionalCommand,
    IRequest<ServiceCommandResult<WalletPurchaseResponseDto?>>
{
    public WalletPurchaseCommand(
        Guid? sourcePocketId,
        string destinationWalletUserUniqueId,
        string? currencyCode,
        decimal amount,
        string description,
        string trackingId,
        Guid sourceWalletId)
        : base(
            sourcePocketId,
            trackingId,
            amount,
            currencyCode)
    {
        DestinationWalletUserUniqueId = destinationWalletUserUniqueId;
        Description = description;
        SourceWalletId = sourceWalletId;
    }

    public Guid SourceWalletId { get; }
    public Wallet? DestinationWallet { get; set; }
    public string DestinationWalletUserUniqueId { get; }
    public Guid? DestinationPocketId { get; set; }
    public string Description { get; }
}