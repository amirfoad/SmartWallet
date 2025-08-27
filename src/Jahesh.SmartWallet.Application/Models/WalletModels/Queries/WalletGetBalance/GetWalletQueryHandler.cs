using ErrorOr;
using Jahesh.SmartWallet.Application.Models.Common;
using Jahesh.SmartWallet.Domain.Contracts.Repositories;
using Jahesh.SmartWallet.Domain.WalletAggregateRoot;
using Mediator;

namespace Jahesh.SmartWallet.Application.Models.WalletModels;

public class WalletGetBalanceHandler(IWalletRepository walletRepository) :
    IRequestHandler<WalletGetBalanceQuery, ServiceQueryResult<WalletBalanceResponseDto?>>
{
    public async ValueTask<ServiceQueryResult<WalletBalanceResponseDto?>> Handle(WalletGetBalanceQuery request, CancellationToken cancellationToken)
    {
        var wallet = await walletRepository.FindByIdAsync(request.WalletId, cancellationToken);
        if (wallet is null)
            return ServiceQueryResult<WalletBalanceResponseDto?>.Failure(Error.NotFound(code: WalletErrors.WalletNotFound,
                description: "Wallet not found"));
        var balance = wallet.GetBalance(request.PocketId);
        if (balance.IsError)
            return ServiceQueryResult<WalletBalanceResponseDto?>.Failure(balance.Errors);

        return (WalletBalanceResponseDto)balance.Value;
    }
}