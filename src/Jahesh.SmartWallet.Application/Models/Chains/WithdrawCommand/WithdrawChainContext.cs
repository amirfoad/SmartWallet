using Jahesh.SmartWallet.Application.Models.Common;
using Jahesh.SmartWallet.Application.Models.WalletModels;
using Jahesh.SmartWallet.Domain.Common;
using Jahesh.SmartWallet.Domain.Transaction;
using Mediator;

namespace Jahesh.SmartWallet.Application.Models.Chains;

public class WithdrawChainContext :
    BaseChainContext,
    IRequest<ServiceCommandResult<WalletWithdrawResponseDto?>>
{
    private WithdrawChainContext(WalletWithdrawCommand command,
        Guid walletId)
        : base(TransactionType.Withdrawal,
        command,
        command.GetType(),
        walletId)
    {
    }

    public static WithdrawChainContext Create(
        Guid walletId,
        decimal amount,
        string description,
        string trackingId,
        Guid? pocketId = null,
        string? currencyCode = Currency.IRR) => new(new WalletWithdrawCommand(
        amount,
        description,
        trackingId,
        pocketId,
        currencyCode),
        walletId);
}