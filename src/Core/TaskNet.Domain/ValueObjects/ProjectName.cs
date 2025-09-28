using TaskNet.Shared.Kernel.DDD;
using TaskNet.Shared.Kernel.Guards;

namespace TaskNet.Domain.ValueObjects;

public sealed class ProjectName : ValueObject
{
    public string Value { get; }

    private ProjectName(string value) => Value = Guard.NotNullOrWhiteSpace(value, nameof(ProjectName), 100);

    public static ProjectName Create(string name) => new(name.Trim());

    protected override IEnumerable<IComparable?> GetEqualityComponents()
    {
        yield return Value.ToLowerInvariant();
    }

    public override string ToString() => Value;
}
