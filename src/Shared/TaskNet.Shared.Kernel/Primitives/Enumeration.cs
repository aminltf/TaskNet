namespace TaskNet.Shared.Kernel.Primitives;

public abstract class Enumeration : IComparable
{
    public string Name { get; }
    public int Value { get; }

    protected Enumeration(int value, string name)
    {
        Value = value;
        Name = name;
    }

    public override string ToString() => Name;

    public override bool Equals(object? obj)
        => obj is Enumeration other && Value == other.Value && GetType() == other.GetType();

    public override int GetHashCode() => HashCode.Combine(Value, GetType());

    public int CompareTo(object? other) => Value.CompareTo(((Enumeration)other!).Value);

    public static IEnumerable<T> GetAll<T>() where T : Enumeration
        => typeof(T).GetFields(System.Reflection.BindingFlags.Public |
                               System.Reflection.BindingFlags.Static |
                               System.Reflection.BindingFlags.DeclaredOnly)
        .Select(f => f.GetValue(null)).Cast<T>();

    public static T FromValue<T>(int value) where T : Enumeration
    => GetAll<T>().First(x => x.Value == value);

    public static T? TryFromValue<T>(int value) where T : Enumeration
        => GetAll<T>().FirstOrDefault(x => x.Value == value);
}
