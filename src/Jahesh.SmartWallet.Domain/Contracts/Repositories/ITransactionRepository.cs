using Jahesh.SmartWallet.Domain.Common;
using Jahesh.SmartWallet.Domain.Transaction;

namespace Jahesh.SmartWallet.Domain.Contracts.Repositories;

public interface ITransactionRepository
: IRepository<Transaction.Transaction>
{
    Task<List<Transaction.Transaction>> GetWalletTransactionsAsync(Guid walletId,
        Guid? pocketId,
        DateTime? startDate,
        DateTime? endDate,
        PaginationRequestModel pagination,
        CancellationToken cancellationToken);

    Task<bool> IsTrackingIdExistsAsync(string trackingId
        , CancellationToken cancellationToken);

    Task<decimal> GetTransactionsSumByPeriodAsync(Guid walletId,
        Guid pocketId,
        DateTime startTime,
        DateTime endTime,
        TransactionType transactionType,
        CancellationToken cancellationToken);
}