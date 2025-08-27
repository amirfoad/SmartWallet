using Jahesh.SmartWallet.Application.Models.Common;
using Jahesh.SmartWallet.Domain.WalletAggregateRoot;
using Mediator;

namespace Jahesh.SmartWallet.Application.Models.WalletModels;

public class WalletTransferCommand
: BaseTransactionalCommand,
 IRequest<ServiceCommandResult<WalletTransferResponseDto?>>
{
    public Guid SourceWalletId { get; set; }
    public Wallet DestinationWallet { get; set; }
    public Guid DestinationWalletId { get; set; }
    public Guid? DestinationPocketId { get; set; }
    public string Description { get; set; }

    public WalletTransferCommand(
        Guid sourceWalletId,
        Guid destinationWalletId,
        decimal amount,
        string description,
        string trackingId,
        Guid? sourcePocketId = null,
        Guid? destinationPocketId = null,
        string? currencyCode = null)
        : base(
            sourcePocketId,
            trackingId,
            amount,
            currencyCode)
    {
        SourceWalletId = sourceWalletId;
        DestinationWalletId = destinationWalletId;
        DestinationPocketId = destinationPocketId;
        Description = description;
    }
}