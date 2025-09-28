using System.Text.RegularExpressions;
using TaskNet.Shared.Kernel.DDD;

namespace TaskNet.Domain.ValueObjects;

public sealed class ProjectColor : ValueObject
{
    private static readonly Regex Hex = new(@"^#(?:[0-9a-fA-F]{6}|[0-9a-fA-F]{3})$", RegexOptions.Compiled);
    public string Value { get; }

    private ProjectColor(string value)
    {
        if (string.IsNullOrWhiteSpace(value) || !Hex.IsMatch(value))
            throw new ArgumentException("Project color must be a HEX like #4CAF50 or #09f.", nameof(ProjectColor));
        Value = value.Length == 4
            ? $"#{value[1]}{value[1]}{value[2]}{value[2]}{value[3]}{value[3]}"
            : value;
    }

    public static ProjectColor From(string hex) => new(hex);

    protected override IEnumerable<IComparable?> GetEqualityComponents()
    {
        yield return Value.ToUpperInvariant();
    }

    public override string ToString() => Value;
}
