namespace InterviewDesk.Domain.Common;

internal static class Guard
{
    public static T Defined<T>(T value, string parameterName)
        where T : struct, Enum
    {
        return Enum.IsDefined(value)
            ? value
            : throw new ArgumentOutOfRangeException(parameterName, value, "Value is not defined.");
    }

    public static Guid NotEmpty(Guid value, string parameterName)
    {
        return value != Guid.Empty
            ? value
            : throw new ArgumentException("Value cannot be empty.", parameterName);
    }

    public static string Required(string? value, string parameterName)
    {
        return Required(value, parameterName, int.MaxValue);
    }

    public static string Required(string? value, string parameterName, int maxLength)
    {
        var trimmed = value?.Trim();

        if (string.IsNullOrWhiteSpace(trimmed))
        {
            throw new ArgumentException("Value is required.", parameterName);
        }

        return trimmed.Length <= maxLength
            ? trimmed
            : throw new ArgumentException($"Value cannot exceed {maxLength} characters.", parameterName);
    }

    public static DateTimeOffset Utc(DateTimeOffset value, string parameterName)
    {
        return value.Offset == TimeSpan.Zero
            ? value
            : throw new ArgumentException("Value must use the UTC offset.", parameterName);
    }

    public static DateTimeOffset UtcNotBefore(
        DateTimeOffset value,
        DateTimeOffset minimum,
        string parameterName)
    {
        var utcValue = Utc(value, parameterName);

        return utcValue >= minimum
            ? utcValue
            : throw new ArgumentOutOfRangeException(parameterName, value, "Value cannot move time backward.");
    }
}
