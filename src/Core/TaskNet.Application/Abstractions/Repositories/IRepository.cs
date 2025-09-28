using TaskNet.Shared.Kernel.DDD;

namespace TaskNet.Application.Abstractions.Repositories;

public interface IRepository<TAggregate, TId> : IReadRepository<TAggregate, TId>
    where TAggregate : AggregateRoot<TId>
{
    Task AddAsync(TAggregate aggregate, CancellationToken ct = default);
    void Update(TAggregate aggregate);
    void Remove(TAggregate aggregate);
}
