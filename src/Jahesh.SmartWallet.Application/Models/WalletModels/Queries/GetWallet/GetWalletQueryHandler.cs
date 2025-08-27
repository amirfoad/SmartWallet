using ErrorOr;
using Jahesh.SmartWallet.Application.Models.Common;
using Jahesh.SmartWallet.Domain.Contracts.Repositories;
using Jahesh.SmartWallet.Domain.WalletAggregateRoot;
using Mediator;

namespace Jahesh.SmartWallet.Application.Models.WalletModels;

public class GetWalletQueryHandler(IWalletRepository walletRepository) :
    IRequestHandler<GetWalletQuery, ServiceQueryResult<WalletDto?>>
{
    public async ValueTask<ServiceQueryResult<WalletDto?>> Handle(GetWalletQuery request,
        CancellationToken cancellationToken)
    {
        var wallet = await walletRepository.FindByIdAsync(request.WalletId, cancellationToken);
        if (wallet is null)
        {
            var response = ServiceQueryResult<WalletDto?>.Failure(Error.NotFound(code: WalletErrors.WalletNotFound,
                description: "Wallet not found"));
            return response;
        }

        return (WalletDto)wallet;
    }
}