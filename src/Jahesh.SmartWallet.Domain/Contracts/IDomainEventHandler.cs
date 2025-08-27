namespace Jahesh.SmartWallet.Domain.Contracts;

public interface IDomainEventHandler
{
    Task HandleAsync(IDomainEvent domainEvent);
}

public interface IDomainEventHandler<in TEvent>
    : IDomainEventHandler
    where TEvent : IDomainEvent
{
    Task HandleAsync(TEvent domainEvent);
}