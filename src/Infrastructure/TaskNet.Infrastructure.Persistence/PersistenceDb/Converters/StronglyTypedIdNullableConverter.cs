using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using TaskNet.Shared.Kernel.Primitives;

namespace TaskNet.Infrastructure.Persistence.PersistenceDb.Converters;

public sealed class StronglyTypedIdNullableConverter<TStrongId>
    : ValueConverter<TStrongId?, Guid?>
    where TStrongId : class, IStronglyTypedId<Guid>
{
    public StronglyTypedIdNullableConverter(Func<Guid, TStrongId> factory)
        : base(
            id => id == null ? null : id.Value,
            g => g.HasValue ? factory(g.Value) : null)
    { }
}
