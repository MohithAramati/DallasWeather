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
            return JsonSerializer.Deserialize<DailyWeather>(json);
        }
        catch (JsonException ex)
        {
            log.LogWarning(ex, "Corrupt file {Path}, fetching again", path);
            return null;
        }
    }

    public async Task SaveAsync(DailyWeather weather, CancellationToken ct)
    {
        Directory.CreateDirectory(_dir);
        await File.WriteAllTextAsync(PathFor(weather.Date),
            JsonSerializer.Serialize(weather), ct);
    }
}