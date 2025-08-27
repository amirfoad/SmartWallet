using Jahesh.SmartWallet.Domain.Common;
using Jahesh.SmartWallet.Domain.Contracts.Repositories;
using Jahesh.SmartWallet.Domain.Transaction;

namespace Jahesh.SmartWallet.Persistence.Repositories;

public class TransactionRepository : Repository<Transaction>, ITransactionRepository
{
    public TransactionRepository(SmartWalletDbContext dbContext) : base(dbContext)
    {
    }

    public async Task<List<Transaction>> GetWalletTransactionsAsync(Guid walletId, Guid? pocketId, DateTime? startDate, DateTime? endDate, PaginationRequestModel pagination, CancellationToken cancellationToken)
    {
        var query = TableNoTracking;
        query = query
            .Where(t => t.WalletId == walletId
            && t.Type != TransactionType.ReConciliation)
            .OrderByDescending(x => x.CreatedAt);

        if (pocketId.HasValue)
        {
            query = query.Where(t => t.PocketId == pocketId.Value);
        }

        if (startDate.HasValue)
        {
            query = query.Where(t => t.CreatedAt >= startDate.Value);
        }

        if (endDate.HasValue)
        {
            query = query.Where(t => t.CreatedAt <= endDate.Value);
        }

        query = query.Skip((int)(pagination.PageIndex * pagination.PageSize))
                     .Take((int)pagination.PageSize);

        var transactions = await query.ToListAsync(cancellationToken);

        return transactions;
    }

    public async Task<bool> IsTrackingIdExistsAsync(string trackingId
        , CancellationToken cancellationToken)
    {
        return await TableNoTracking.AnyAsync(t => t.TrackingId == trackingId, cancellationToken);
    }

    public Task<decimal> GetTransactionsSumByPeriodAsync(Guid walletId,
        Guid pocketId,
        DateTime startTime,
        DateTime endTime,
        TransactionType transactionType,
        CancellationToken cancellationToken)
    {
        return TableNoTracking
            .OrderBy(x => x.CreatedAt)
            .Where(t => t.WalletId == walletId
                        && t.PocketId == pocketId
                        && t.CreatedAt >= startTime
                        && t.CreatedAt <= endTime
                        && t.Type == transactionType)
            .SumAsync(t => t.Money.Amount, cancellationToken);
    }
}