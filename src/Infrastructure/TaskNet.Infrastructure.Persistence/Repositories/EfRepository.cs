using System.Collections.Generic;
using TaskNet.Application.Abstractions.Repositories;
using TaskNet.Infrastructure.Persistence.PersistenceDb;
using TaskNet.Shared.Kernel.DDD;

namespace TaskNet.Infrastructure.Persistence.Repositories;

public sealed class EfRepository<TAggregate, TId> : EfReadRepository<TAggregate, TId>, IRepository<TAggregate, TId>
    where TAggregate : AggregateRoot<TId>
{
    public EfRepository(AppDbContext db) : base(db) { }

    public async Task AddAsync(TAggregate aggregate, CancellationToken ct = default)
    => await _set.AddAsync(aggregate, ct);

    public void Update(TAggregate aggregate) => _set.Update(aggregate);

    public void Remove(TAggregate aggregate) => _set.Remove(aggregate);
}
