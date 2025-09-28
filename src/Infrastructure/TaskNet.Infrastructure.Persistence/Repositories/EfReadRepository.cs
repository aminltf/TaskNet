using Microsoft.EntityFrameworkCore;
using TaskNet.Application.Abstractions.Repositories;
using TaskNet.Infrastructure.Persistence.PersistenceDb;
using TaskNet.Shared.Kernel.DDD;

namespace TaskNet.Infrastructure.Persistence.Repositories;

public class EfReadRepository<TAggregate, TId> : IReadRepository<TAggregate, TId>
    where TAggregate : AggregateRoot<TId>
{
    protected readonly AppDbContext _db;
    protected readonly DbSet<TAggregate> _set;
    public EfReadRepository(AppDbContext db) { _db = db; _set = db.Set<TAggregate>(); }

    public Task<TAggregate?> GetByIdAsync(TId id, CancellationToken ct = default)
        => _set.FirstOrDefaultAsync(e => e.Id!.Equals(id), ct);

    public IQueryable<TAggregate> Query() => _set.AsQueryable().AsNoTracking();
}
