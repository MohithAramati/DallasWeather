using System.Globalization;

namespace Weather.Api;

public static class DateParser
{
    private static readonly string[] Formats =
        ["M/d/yyyy", "MMMM d, yyyy", "MMM-d-yyyy"];

    public static bool TryParse(string raw, out DateOnly date) =>
        DateOnly.TryParseExact(raw.Trim(), Formats,
            CultureInfo.InvariantCulture, DateTimeStyles.None, out date);
}
