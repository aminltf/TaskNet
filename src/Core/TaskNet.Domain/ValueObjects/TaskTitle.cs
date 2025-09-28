using TaskNet.Shared.Kernel.DDD;
using TaskNet.Shared.Kernel.Guards;

namespace TaskNet.Domain.ValueObjects;

public sealed class TaskTitle : ValueObject
{
    public string Value { get; }

    private TaskTitle(string value)
    {
        Value = Guard.NotNullOrWhiteSpace(value, nameof(TaskTitle), 200);
    }

    public static TaskTitle Create(string title) => new(title);

    protected override IEnumerable<IComparable?> GetEqualityComponents()
    {
        yield return Value;
    }

    public override string ToString() => Value;
}
