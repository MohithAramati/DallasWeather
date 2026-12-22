using Weather.Api;

namespace Weather.Tests;

public class WeatherStoreTests
{
    private static readonly DateOnly Date = new(2021, 2, 27);
    private readonly string _root = Directory.CreateTempSubdirectory().FullName;

    [Fact]
    public async Task Returns_null_when_file_is_missing() =>
        Assert.Null(await TestStore.Create(_root).GetAsync(Date, CancellationToken.None));

    [Fact]
    public async Task Reads_back_what_was_saved()
    {
        var store = TestStore.Create(_root);
        var weather = new DailyWeather(Date, 49.7, 73.1, 1.189);

        await store.SaveAsync(weather, CancellationToken.None);

        Assert.Equal(weather, await store.GetAsync(Date, CancellationToken.None));
    }

    [Theory]
    [InlineData("not json")]
    [InlineData("{}")]
    public async Task Ignores_bad_files(string content)
    {
        var folder = Directory.CreateDirectory(Path.Combine(_root, "weather-data"));
        await File.WriteAllTextAsync(
            Path.Combine(folder.FullName, "2021-02-27.json"), content);

        Assert.Null(await TestStore.Create(_root).GetAsync(Date, CancellationToken.None));
    }
}