using TaskNet.Shared.Kernel.DDD;
using TaskNet.Shared.Kernel.Guards;

namespace TaskNet.Domain.ValueObjects;

public sealed class DueDate : ValueObject
{
    public DateTimeOffset Value { get; }

    private DueDate(DateTimeOffset value)
    {
        Value = Guard.NotPast(value, nameof(DueDate));
    }

    public static DueDate From(DateTimeOffset value) => new(value);

    protected override IEnumerable<IComparable?> GetEqualityComponents()
    {
        yield return Value;
    }

    public override string ToString() => Value.ToString("u");
}
