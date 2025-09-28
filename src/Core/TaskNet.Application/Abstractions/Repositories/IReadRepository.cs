using TaskNet.Shared.Kernel.DDD;

namespace TaskNet.Application.Abstractions.Repositories;

public interface IReadRepository<TAggregate, TId> where TAggregate : AggregateRoot<TId>
{
    Task<TAggregate?> GetByIdAsync(TId id, CancellationToken ct = default);
    IQueryable<TAggregate> Query();
}
