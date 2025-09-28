using MediatR;
using TaskNet.Shared.Kernel.DDD;

namespace TaskNet.Application.Common.DomainEvents;
public sealed class DomainEventNotification<TDomainEvent> : INotification
    where TDomainEvent : IDomainEvent
{
    public TDomainEvent DomainEvent { get; }
    public DomainEventNotification(TDomainEvent domainEvent) => DomainEvent = domainEvent;
}
