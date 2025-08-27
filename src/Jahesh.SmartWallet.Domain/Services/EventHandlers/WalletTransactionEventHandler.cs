using Jahesh.SmartWallet.Domain.Contracts;
using Jahesh.SmartWallet.Domain.Contracts.Repositories;
using Jahesh.SmartWallet.Domain.DomainEvents;

namespace Jahesh.SmartWallet.Domain.Services.EventHandlers;

public class WalletTransactionEventHandler
: IDomainEventHandler<WalletTransactionEvent>
{
    private readonly ITransactionRepository _transactionRepository;

    public async Task HandleAsync(WalletTransactionEvent domainEvent)
    {
        var transaction = Transaction.Transaction.Create(domainEvent.WalletId,
            domainEvent.PocketId,
            domainEvent.Money,
            domainEvent.Balance,
            domainEvent.Type,
            domainEvent.CreatedAt,
            domainEvent.Status,
            domainEvent.ReferenceId,
            domainEvent.TrackingId,
            domainEvent.Description);
        if (transaction.IsError)
        {
            throw new ArgumentException(transaction.Errors.First().Description);
        }
        await _transactionRepository.AddAsync(transaction.Value, CancellationToken.None);
    }

    public WalletTransactionEventHandler(ITransactionRepository transactionRepository)
    {
        _transactionRepository = transactionRepository;
    }

    public Task HandleAsync(IDomainEvent domainEvent)
    {
        return HandleAsync((WalletTransactionEvent)domainEvent);
    }
}