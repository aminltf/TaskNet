namespace TaskNet.Shared.Kernel.Abstractions;

public record Error(string Code, string Name)
{
    public static readonly Error None = new(string.Empty, string.Empty);

    public static readonly Error NullValue = new("Error_NullValue", "Null value was provided");
}
