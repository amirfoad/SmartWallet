using Jahesh.SmartWallet.Domain.Contracts;
using Microsoft.Extensions.DependencyInjection;

namespace Jahesh.SmartWallet.Persistence.Services.EventHandlers;

public class DomainEventDispatcher : IDomainEventDispatcher
{
    private readonly IServiceProvider _serviceProvider;

    public DomainEventDispatcher(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    public async Task DispatchAsync<TEvent>(TEvent domainEvent)
    where TEvent : IDomainEvent
    {
        var eventType = domainEvent.GetType();
        var type = typeof(IDomainEventHandler<>).MakeGenericType(eventType);
        var handlers = _serviceProvider.GetServices(type);
        foreach (var handler in handlers)
        {
            if (handler != null)
                await ((IDomainEventHandler)handler).HandleAsync(domainEvent);
        }
    }
}