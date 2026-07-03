// File: Domain/Common/Guard.cs
// Purpose: Central guard helper for concise domain validation.
// Date: 2026-07-03

namespace Sasd.TrainingControl.Domain.Common;

public static class Guard
{
    public static string NotBlank(string value, string parameterName, int maxLength = 400)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new ArgumentException($"{parameterName} must not be empty.", parameterName);
        }

        var trimmed = value.Trim();
        if (trimmed.Length > maxLength)
        {
            throw new ArgumentException($"{parameterName} must not exceed {maxLength} characters.", parameterName);
        }

        return trimmed;
    }

    public static string? OptionalTrimmed(string? value, int maxLength = 4000)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return null;
        }

        var trimmed = value.Trim();
        if (trimmed.Length > maxLength)
        {
            throw new ArgumentException($"Value must not exceed {maxLength} characters.");
        }

        return trimmed;
    }

    public static int Percent(int value, string parameterName)
    {
        if (value is < 0 or > 100)
        {
            throw new ArgumentOutOfRangeException(parameterName, "Percent values must be between 0 and 100.");
        }

        return value;
    }

    public static double NonNegative(double value, string parameterName)
    {
        if (value < 0)
        {
            throw new ArgumentOutOfRangeException(parameterName, "Value must not be negative.");
        }

        return value;
    }
}
