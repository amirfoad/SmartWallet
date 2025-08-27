using Jahesh.SmartWallet.Application.Models.Common;
using Jahesh.SmartWallet.Domain.Common;
using Mediator;

namespace Jahesh.SmartWallet.Application.Models.WalletModels;

public class WalletWithdrawCommand
: BaseTransactionalCommand,
 IRequest<ServiceCommandResult<WalletWithdrawResponseDto?>>
{
    public string Description { get; set; }

    public WalletWithdrawCommand(
        decimal amount,
        string description,
        string trackingId,
        Guid? sourcePocketId = null,
        string? currencyCode = Currency.IRR)
    : base(sourcePocketId, trackingId, amount, currencyCode)
    {
        Description = description;
    }
}