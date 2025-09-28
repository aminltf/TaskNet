namespace TaskNet.Shared.Kernel.Results;

public readonly struct Maybe<T>
{
    private readonly T? _value;
    public bool HasValue { get; }
    public T Value => HasValue ? _value! : throw new InvalidOperationException("No value.");
    private Maybe(T value) { _value = value; HasValue = true; }
    public static Maybe<T> None => new();
    public static Maybe<T> From(T value) => value is null ? None : new(value);
}
