using Jahesh.SmartWallet.Domain.Transaction;

namespace Jahesh.SmartWallet.Application.Contracts.Handlers;

public interface IChainExecuteHandler
{
    Task<object> ExecuteAsync<TRequest>(TRequest request, TransactionType? transactionType, CancellationToken ct);
}