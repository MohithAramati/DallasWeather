using System.Text.Json;

namespace Weather.Api;

public class WeatherStore(IHostEnvironment env, IConfiguration config,
    ILogger<WeatherStore> log)
{
    // Uses weather data 
    private readonly string _dir = Path.Combine(env.ContentRootPath,
        config["Weather:DataFolder"] ?? "weather-data");

    private string PathFor(DateOnly date) => Path.Combine(_dir, $"{date:O}.json");

    public async Task<DailyWeather?> GetAsync(DateOnly date, CancellationToken ct)
    {
        var path = PathFor(date);
        if (!File.Exists(path)) return null;

        try
        {
            var json = await File.ReadAllTextAsync(path, ct);
            var weather = JsonSerializer.Deserialize<DailyWeather>(json);
            if (weather?.Date == date) return weather;

            log.LogWarning("Invalid file {Path}, fetching again", path);
        }
        catch (Exception ex) when (ex is JsonException or IOException
            or UnauthorizedAccessException)
        {
            log.LogWarning(ex, "Could not read {Path}, fetching again", path);
        }

        return null;
    }

    // Saving is best effort: a disk problem should not hide weather we already have.
    public async Task SaveAsync(DailyWeather weather, CancellationToken ct)
    {
        var path = PathFor(weather.Date);
        var temp = $"{path}.{Guid.NewGuid():N}.tmp";

        try
        {
            Directory.CreateDirectory(_dir);
            await File.WriteAllTextAsync(temp, JsonSerializer.Serialize(weather), ct);
            File.Move(temp, path, overwrite: true);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            log.LogWarning(ex, "Could not save {Path}", path);
        }
    }
}