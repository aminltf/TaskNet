using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using TaskNet.Shared.Kernel.Primitives;

namespace TaskNet.Infrastructure.Persistence.PersistenceDb.Converters;

public sealed class StronglyTypedIdConverter<TStrongId> : ValueConverter<TStrongId, Guid>
    where TStrongId : class, IStronglyTypedId<Guid>
{
    public StronglyTypedIdConverter(Func<Guid, TStrongId> factory)
        : base(
            id => id.Value,
            g => factory(g))
    { }
}
