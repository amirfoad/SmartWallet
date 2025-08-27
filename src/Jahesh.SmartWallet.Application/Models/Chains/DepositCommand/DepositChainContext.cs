using Jahesh.SmartWallet.Application.Models.Common;
using Jahesh.SmartWallet.Application.Models.WalletModels;
using Jahesh.SmartWallet.Domain.Common;
using Jahesh.SmartWallet.Domain.Transaction;
using Mediator;

namespace Jahesh.SmartWallet.Application.Models.Chains;

public class DepositChainContext :
    BaseChainContext,
    IRequest<ServiceCommandResult<WalletDepositResponseDto?>>
{
    private DepositChainContext(WalletDepositCommand command,
        Guid walletId)
        : base(TransactionType.Deposit,
        command,
        command.GetType(),
        walletId)
    {
    }

    public static DepositChainContext Create(
        Guid walletId,
        decimal amount,
        string description,
        string trackingId,
        Guid? pocketId = null,
        string? currencyCode = Currency.IRR) => new(new WalletDepositCommand(
        amount,
        description,
        trackingId,
        pocketId,
        currencyCode),
        walletId);
}