using MediatR;
using TaskNet.Shared.Kernel.DDD;

namespace TaskNet.Application.Common.DomainEvents;

public sealed class MediatRDomainEventDispatcher : IDomainEventDispatcher
{
    private readonly IMediator _mediator;
    public MediatRDomainEventDispatcher(IMediator mediator) => _mediator = mediator;

    public async Task DispatchAsync(IEnumerable<IDomainEvent> domainEvents, CancellationToken ct = default)
    {
        foreach (var ev in domainEvents)
        {
            var notifType = typeof(DomainEventNotification<>).MakeGenericType(ev.GetType());
            var notification = (INotification)Activator.CreateInstance(notifType, ev)!;
            await _mediator.Publish(notification, ct);
        }
    }
}
