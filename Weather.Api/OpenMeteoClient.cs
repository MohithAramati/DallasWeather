using System.Globalization;
using Microsoft.Extensions.Options;

namespace Weather.Api;

public class OpenMeteoClient(HttpClient http, IOptions<WeatherOptions> options)
{

    public async Task<DailyWeather?> GetAsync(DateOnly date, CancellationToken ct)
    {
        var o = options.Value;
        var url = string.Create(CultureInfo.InvariantCulture,
            $"v1/archive?latitude={o.Latitude}&longitude={o.Longitude}&start_date={date:O}&end_date={date:O}&daily=temperature_2m_max,temperature_2m_min,precipitation_sum&temperature_unit=fahrenheit&precipitation_unit=inch&timezone=auto");

        var response = await http.GetFromJsonAsync<ArchiveResponse>(url, ct);
        var daily = response?.Daily;

        if (daily?.Min?.FirstOrDefault() is double min
            && daily.Max?.FirstOrDefault() is double max
            && daily.Precipitation?.FirstOrDefault() is double rain)
        {
            return new DailyWeather(date, min, max, rain);
        }

        return null;
    }
}
