using System.Globalization;
using Microsoft.AspNetCore.Mvc;

namespace TimeSheet.Api.Helpers;

internal static class DateValidationHelper
{
    private const string DateFormat = "yyyy-MM-dd";

    internal static bool TryParseIsoDate(string? value, out DateOnly? date)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            date = null;
            return true;
        }

        var isValid = DateOnly.TryParseExact(
            value,
            DateFormat,
            CultureInfo.InvariantCulture,
            DateTimeStyles.None,
            out var parsedDate);

        date = isValid ? parsedDate : null;
        return isValid;
    }

    internal static bool TryParseRequiredIsoDate(string value, out DateOnly date)
    {
        return DateOnly.TryParseExact(
            value,
            DateFormat,
            CultureInfo.InvariantCulture,
            DateTimeStyles.None,
            out date);
    }

    internal static ValidationProblemDetails CreateIsoDateValidationProblem(string parameterName)
    {
        return new ValidationProblemDetails(new Dictionary<string, string[]>
        {
            [parameterName] = [$"{parameterName} must be a valid ISO date in the format {DateFormat}."]
        });
    }
}
