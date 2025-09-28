using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using TaskNet.Shared.Kernel.Primitives;

namespace TaskNet.Infrastructure.Persistence.PersistenceDb.Converters;

public sealed class EnumerationValueConverter<TEnum> : ValueConverter<TEnum, int>
    where TEnum : Enumeration
{
    public EnumerationValueConverter()
        : base(
            v => v.Value,
            v => Enumeration.GetAll<TEnum>().First(e => e.Value == v)
        )
    { }
}
