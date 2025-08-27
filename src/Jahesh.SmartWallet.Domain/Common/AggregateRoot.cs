using Jahesh.SmartWallet.Domain.Contracts;

namespace Jahesh.SmartWallet.Domain.Common;

public class AggregateRoot
: Entity
{
    private List<IDomainEvent> _uncommittedEvents = new List<IDomainEvent>();
    public IEnumerable<IDomainEvent> UncommittedEvents => _uncommittedEvents.AsReadOnly();

    public void ClearEvents()
    {
        _uncommittedEvents = new List<IDomainEvent>();
    }

    protected void AddEvent(IDomainEvent domainEvent)
    {
        _uncommittedEvents.Add(domainEvent);
    }

    public AggregateRoot(Guid? id)
    : base(id)
    {
    }

    private AggregateRoot()
    {
        //EF
    }
}