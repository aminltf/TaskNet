namespace TaskNet.Shared.Kernel.DDD;

public abstract class ValueObject : IEquatable<ValueObject>
{
    protected abstract IEnumerable<IComparable?> GetEqualityComponents();

    public override bool Equals(object? obj) => Equals(obj as ValueObject);

    public bool Equals(ValueObject? other)
        => other is not null &&
           GetEqualityComponents().SequenceEqual(other.GetEqualityComponents());

    public override int GetHashCode()
    {
        unchecked
        {
            int hash = 19;
            foreach (var component in GetEqualityComponents())
                hash = hash * 31 + (component?.GetHashCode() ?? 0);
            return hash;
        }
    }
}
