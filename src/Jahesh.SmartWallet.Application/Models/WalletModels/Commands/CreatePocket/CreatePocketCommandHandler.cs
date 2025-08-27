using ErrorOr;
using Jahesh.SmartWallet.Application.Models.Common;
using Jahesh.SmartWallet.Application.Services;
using Jahesh.SmartWallet.Domain.Contracts.Repositories;
using Jahesh.SmartWallet.Domain.PolicyAggregate;
using Jahesh.SmartWallet.Domain.WalletAggregateRoot;
using Mediator;

namespace Jahesh.SmartWallet.Application.Models.WalletModels;

public class CreatePocketCommandHandler
    (IWalletRepository walletRepository)
    : IRequestHandler<CreatePocketCommand, ServiceCommandResult<CreatePocketResponseDto?>>
{
    public async ValueTask<ServiceCommandResult<CreatePocketResponseDto?>> Handle(CreatePocketCommand request, CancellationToken cancellationToken)
    {
        if (request.PolicyId == Guid.Empty)
            return ServiceCommandResult<CreatePocketResponseDto?>.Failure("", Error.NotFound(code: PolicyErrors.PolicyNotFound,
                description: "Policy not found"));

        var wallet = await walletRepository.FindByIdAsync(request.WalletId, cancellationToken);
        if (wallet is null)
            return ServiceCommandResult<CreatePocketResponseDto?>.Failure("", Error.NotFound(code: WalletErrors.WalletNotFound,
                description: "Wallet not found"));

        var pocketResult = wallet.CreatePocket(request.PolicyId, request.PocketName, request.InitialBalance);
        if (pocketResult.IsError)
            return ServiceCommandResult<CreatePocketResponseDto?>.Failure("", pocketResult.Errors);

        var transactionReferenceId = TransactionReferenceHelper.GenerateTransactionReferenceId(wallet.Id, pocketResult.Value.Id);

        return ServiceCommandResult<CreatePocketResponseDto?>.Success(transactionReferenceId, new CreatePocketResponseDto(wallet.Id, pocketResult.Value.Id));
    }
}