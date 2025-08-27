using ErrorOr;
using Jahesh.SmartWallet.Application.Contracts.Services;
using Jahesh.SmartWallet.Application.Helpers;
using Jahesh.SmartWallet.Application.Models;
using Jahesh.SmartWallet.Application.Models.Common;
using Jahesh.SmartWallet.Domain.Common;
using Jahesh.SmartWallet.Domain.Contracts.Repositories;
using Jahesh.SmartWallet.Domain.WalletAggregateRoot;

namespace Jahesh.SmartWallet.Application.Services;

/// <summary>
/// Service for handling wallet transactions.
/// </summary>
public class TransactionService(ITransactionRepository transactionRepository, IWalletRepository walletRepository) : ITransactionService
{
    /// <summary>
    /// Retrieves wallet transactions based on the provided request parameters.
    /// </summary>
    /// <param name="walletId">The ID of the wallet.</param>
    /// <param name="request">The request containing filtering and pagination options.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A <see cref="WalletTransactionsDto"/> containing the transactions or an error.</returns>
    public async Task<ServiceQueryResult<WalletTransactionsDto?>> GetWalletTransactionsAsync(Guid walletId,
        WalletTransactionsRequestDto request, CancellationToken cancellationToken)
    {
        var wallet = await walletRepository.FindByIdAsync(walletId, cancellationToken);
        if (wallet is null)
            return ServiceQueryResult<WalletTransactionsDto?>.Failure(Error.NotFound(code: WalletErrors.WalletNotFound, description: "Wallet not found"));

        var pocket = request.PocketId == null
            ? wallet.GetDefaultPocket()
            : wallet.GetPocket(request.PocketId.Value);

        if (pocket is null)
            return ServiceQueryResult<WalletTransactionsDto?>.Failure(Error.NotFound(code: WalletErrors.PocketNotFound, description: "Pocket not found"));

        var transactions = await transactionRepository.GetWalletTransactionsAsync(walletId,
            pocket.Id,
            request.FromDate,
            request.ToDate,
            PaginationRequestModel.Create(request.PageIndex, request.PageSize),
            cancellationToken);

        return ServiceQueryResult<WalletTransactionsDto?>.Success(new WalletTransactionsDto(walletId,
        pocket.Id,
        transactions.Select(t => (TransactionDto)t).ToList()));
    }

    public async Task<bool> IsTrackingIdValid(string trackingId
        , CancellationToken cancellationToken)
    {
        var isTrackingIdValid = TrackingIdHelper.IsValid(trackingId);
        if (!isTrackingIdValid)
            return false;

        var isTrackingIdExists = await transactionRepository.IsTrackingIdExistsAsync(trackingId, cancellationToken);
        if (isTrackingIdExists)
            return false;

        return true;
    }
}