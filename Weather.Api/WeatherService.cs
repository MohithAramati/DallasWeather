using System.Text.Json;

namespace Weather.Api;

public class WeatherService(OpenMeteoClient client, WeatherStore store,
    IHostEnvironment env, ILogger<WeatherService> log)
{
    public async Task<List<WeatherEntry>> GetAllAsync(CancellationToken ct)
    {
        var path = Path.Combine(env.ContentRootPath, "dates.txt");
        var lines = await File.ReadAllLinesAsync(path, ct);
        var results = new List<WeatherEntry>();

        foreach (var line in lines.Where(l => !string.IsNullOrWhiteSpace(l)))
            results.Add(await GetOneAsync(line.Trim(), ct));

        return results;
    }

    private async Task<WeatherEntry> GetOneAsync(string input, CancellationToken ct)
    {
        if (!DateParser.TryParse(input, out var date))
        {
            log.LogWarning("Invalid date {Input}", input);
            return Fail(input, null, "InvalidDate", "Not a valid calendar date.");
        }

        try
        {
            var weather = await store.GetAsync(date, ct);
            if (weather is null)
            {
                weather = await client.GetAsync(date, ct);
                if (weather is null)
                    return Fail(input, date, "NoData", "No data for this date.");

                await store.SaveAsync(weather, ct);
            }

            return new WeatherEntry(input, date, weather.MinTempF,
                weather.MaxTempF, weather.PrecipitationIn, "Ok", null);
        }
        catch (Exception ex) when (!ct.IsCancellationRequested
            && ex is (HttpRequestException or TaskCanceledException
                or JsonException or IOException))
        {
            log.LogError(ex, "Failed to load {Date}", date);
            return Fail(input, date, "Error", "Could not load weather for this date.");
        }
    }

    private static WeatherEntry Fail(string input, DateOnly? date,
        string status, string error) =>
        new(input, date, null, null, null, status, error);
}