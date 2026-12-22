using System.Text.Json.Serialization;

namespace Weather.Api;

public record DailyWeather(DateOnly Date, double MinTempF,
    double MaxTempF, double PrecipitationIn);

public record WeatherEntry(string Input, DateOnly? Date, double? MinTempF,
    double? MaxTempF, double? PrecipitationIn, string Status, string? Error);

public record ArchiveResponse(
    [property: JsonPropertyName("daily")] DailyBlock? Daily);

public record DailyBlock(
    [property: JsonPropertyName("temperature_2m_min")] double?[]? Min,
    [property: JsonPropertyName("temperature_2m_max")] double?[]? Max,
    [property: JsonPropertyName("precipitation_sum")] double?[]? Precipitation);

public class WeatherOptions
{
    public string BaseUrl { get; set; } = "";
    public double Latitude { get; set; }
    public double Longitude { get; set; }
}
