namespace TaskNet.Shared.Kernel.Guards;

public static class Guard
{
    public static string NotNullOrWhiteSpace(string? input, string paramName, int? maxLen = null)
    {
        if (string.IsNullOrWhiteSpace(input))
            throw new ArgumentException($"'{paramName}' cannot be empty.", paramName);

        if (maxLen.HasValue && input.Length > maxLen.Value)
            throw new ArgumentException($"'{paramName}' length must be <= {maxLen}.", paramName);

        return input;
    }

    public static T NotNull<T>(T? obj, string paramName) where T : class
        => obj ?? throw new ArgumentNullException(paramName);

    public static DateTimeOffset NotPast(DateTimeOffset value, string paramName)
        => value < DateTimeOffset.UtcNow
            ? throw new ArgumentException($"'{paramName}' cannot be in the past.", paramName)
            : value;
}
