using ErrorOr;
using Jahesh.SmartWallet.Application.Models.Common;
using Jahesh.SmartWallet.Application.Services;
using Jahesh.SmartWallet.Domain.Common;
using Jahesh.SmartWallet.Domain.Contracts.Repositories;
using Jahesh.SmartWallet.Domain.PolicyAggregate;
using Jahesh.SmartWallet.Domain.WalletAggregateRoot;
using Mediator;

namespace Jahesh.SmartWallet.Application.Models.WalletModels;

public class CreateWalletCommandHandler
    (IWalletRepository walletRepository)
    : IRequestHandler<CreateWalletCommand, ServiceCommandResult<CreateWalletResponseDto?>>
{
    public async ValueTask<ServiceCommandResult<CreateWalletResponseDto?>> Handle(CreateWalletCommand request, CancellationToken cancellationToken)
    {
        var uniqueUserResult =
            await walletRepository.IsUserUnique(request.UserUniqueId, request.OwnerId!, request.CurrencyCode ?? Currency.IRR, cancellationToken);
        if (uniqueUserResult)
            return ServiceCommandResult<CreateWalletResponseDto?>.Failure("", Error.Conflict(code: WalletErrors.UserIsNotUnique,
                description: "User already exist with same currency"));

        if (request.PolicyId == Guid.Empty)
            return ServiceCommandResult<CreateWalletResponseDto?>.Failure("", Error.NotFound(code: PolicyErrors.PolicyNotFound,
                description: "Policy not found"));

        if (string.IsNullOrEmpty(request.OwnerId))
            return ServiceCommandResult<CreateWalletResponseDto?>.Failure("", Error.NotFound(code: WalletErrors.InvalidOwner,
                description: "Owner not found"));

        var wallet = Wallet.Create(request.UserUniqueId, request.OwnerId, request.PolicyId, request.CurrencyCode!);
        if (wallet.IsError)
            return ServiceCommandResult<CreateWalletResponseDto?>.Failure("", wallet.Errors);

        await walletRepository.AddAsync(wallet.Value, cancellationToken);

        var transactionReferenceId = TransactionReferenceHelper.GenerateTransactionReferenceId(wallet.Value.Id, wallet.Value.GetDefaultPocket()?.Id);

        return ServiceCommandResult<CreateWalletResponseDto?>.Success(transactionReferenceId, (CreateWalletResponseDto)wallet.Value);
    }
}