using TaskNet.Application.Abstractions.Repositories;
using TaskNet.Infrastructure.Persistence.PersistenceDb;

namespace TaskNet.Infrastructure.Persistence.Repositories;

public sealed class UnitOfWork : IUnitOfWork
{
    private readonly AppDbContext _db;
    public UnitOfWork(AppDbContext db) => _db = db;
    public Task<int> SaveChangesAsync(CancellationToken ct = default) => _db.SaveChangesAsync(ct);
}
