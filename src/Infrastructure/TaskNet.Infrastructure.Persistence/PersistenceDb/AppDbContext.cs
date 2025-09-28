using Microsoft.EntityFrameworkCore;
using TaskNet.Domain.Entities;
using TaskNet.Infrastructure.Persistence.PersistenceDb.Converters;
using TaskNet.Shared.Kernel.DDD;
using TaskNet.Shared.Kernel.Primitives;
using TaskNet.Shared.Kernel.Time;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace TaskNet.Infrastructure.Persistence.PersistenceDb;

public sealed class AppDbContext : DbContext
{
    private readonly IDomainEventDispatcher _dispatcher;
    private readonly IClock _clock;

    public AppDbContext(DbContextOptions<AppDbContext> options,
                        IDomainEventDispatcher dispatcher,
                        IClock clock) : base(options)
    { _dispatcher = dispatcher; _clock = clock; }

    public DbSet<Project> Projects => Set<Project>();
    public DbSet<Domain.Entities.Task> Tasks => Set<Domain.Entities.Task>();
    public DbSet<Tag> Tags => Set<Tag>();
    public DbSet<Reminder> Reminders => Set<Reminder>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        b.HasDefaultSchema("app");

        b.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);

        b.Model.GetEntityTypes().ToList().ForEach(et =>
        {
            foreach (var prop in et.GetProperties())
            {
                var t = prop.ClrType;

                // StronglyTypedId<Guid> → Guid
                if (t.BaseType is { IsGenericType: true } baseT &&
                    baseT.GetGenericTypeDefinition() == typeof(StronglyTypedId<>))
                {
                    var convType = typeof(StronglyTypedIdConverter<>).MakeGenericType(t);
                    var conv = (ValueConverter)Activator.CreateInstance(convType)!;
                    prop.SetValueConverter(conv);
                }

                // Enumeration → int
                if (typeof(Enumeration).IsAssignableFrom(t))
                {
                    var convType = typeof(EnumerationValueConverter<>).MakeGenericType(t);
                    var conv = (ValueConverter)Activator.CreateInstance(convType)!;
                    prop.SetValueConverter(conv);
                }
            }
        });

        base.OnModelCreating(b);
    }

    public override async Task<int> SaveChangesAsync(CancellationToken ct = default)
    {
        var now = _clock.UtcNow;

        foreach (var entry in ChangeTracker.Entries())
        {
            var type = entry.Entity.GetType();
            var createdProp = type.GetProperty("CreatedAt");
            var updatedProp = type.GetProperty("UpdatedAt");

            if (entry.State == EntityState.Added)
            {
                createdProp?.SetValue(entry.Entity, now);
                updatedProp?.SetValue(entry.Entity, now);
            }
            else if (entry.State == EntityState.Modified)
            {
                updatedProp?.SetValue(entry.Entity, now);
            }
        }

        var result = await base.SaveChangesAsync(ct);

        var domainEvents = ChangeTracker.Entries()
            .Select(e => e.Entity)
            .Select(e => e.GetType().GetProperty("DomainEvents")?.GetValue(e) as IEnumerable<IDomainEvent>)
            .Where(list => list != null && list.Any())
            .SelectMany(list => list!)
            .ToList();

        if (domainEvents.Count > 0)
        {
            await _dispatcher.DispatchAsync(domainEvents, ct);
            foreach (var entry in ChangeTracker.Entries())
            {
                entry.Entity.GetType().GetMethod("ClearDomainEvents")?.Invoke(entry.Entity, null);
            }
        }

        return result;
    }
}
