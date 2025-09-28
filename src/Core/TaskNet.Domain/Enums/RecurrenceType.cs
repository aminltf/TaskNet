using TaskNet.Shared.Kernel.Primitives;

namespace TaskNet.Domain.Enums;

public sealed class RecurrenceType : Enumeration
{
    public static readonly RecurrenceType None = new(0, nameof(None));
    public static readonly RecurrenceType Daily = new(1, nameof(Daily));
    public static readonly RecurrenceType Weekly = new(2, nameof(Weekly));

    private RecurrenceType(int value, string name) : base(value, name) { }
}
