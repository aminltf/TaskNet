namespace TaskNet.Shared.Kernel.Primitives;

public interface IStronglyTypedId<out TPrimitive> where TPrimitive : notnull
{
    TPrimitive Value { get; }
}

public abstract record StronglyTypedId<TPrimitive>(TPrimitive Value)
    : IStronglyTypedId<TPrimitive>
    where TPrimitive : notnull
{
    public override string ToString() => Value?.ToString() ?? string.Empty;
}
