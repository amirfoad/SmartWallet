using Jahesh.SmartWallet.Application.Models;
using Jahesh.SmartWallet.Application.Models.Common;

namespace Jahesh.SmartWallet.Application.Contracts.Services;

public interface ITransactionService
{
    public Task<ServiceQueryResult<WalletTransactionsDto?>> GetWalletTransactionsAsync(Guid walletId, WalletTransactionsRequestDto request, CancellationToken cancellationToken);

    public Task<bool> IsTrackingIdValid(string trackingId, CancellationToken cancellationToken);
}