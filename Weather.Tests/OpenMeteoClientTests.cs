using System.Net;
using System.Text;
using Microsoft.Extensions.Options;
using Weather.Api;

namespace Weather.Tests;

public class OpenMeteoClientTests
{
    private static readonly DateOnly Date = new(2021, 2, 27);

    [Fact]
    public async Task Returns_weather_when_data_exists()
    {
        var client = CreateClient(HttpStatusCode.OK,
            """{"daily":{"temperature_2m_min":[50.5],"temperature_2m_max":[64.2],"precipitation_sum":[0.1]}}""");

        var result = await client.GetAsync(Date, CancellationToken.None);

        Assert.Equal(new DailyWeather(Date, 50.5, 64.2, 0.1), result);
    }

    [Theory]
    [InlineData("""{}""")]
    [InlineData("""{"daily":{"temperature_2m_min":[],"temperature_2m_max":[],"precipitation_sum":[]}}""")]
    [InlineData("""{"daily":{"temperature_2m_min":[null],"temperature_2m_max":[null],"precipitation_sum":[null]}}""")]
    public async Task Returns_null_when_data_is_missing(string json)
    {
        var client = CreateClient(HttpStatusCode.OK, json);

        Assert.Null(await client.GetAsync(Date, CancellationToken.None));
    }

    [Fact]
    public async Task Throws_when_api_fails()
    {
        var client = CreateClient(HttpStatusCode.InternalServerError, "{}");

        await Assert.ThrowsAsync<HttpRequestException>(
            () => client.GetAsync(Date, CancellationToken.None));
    }

    private static OpenMeteoClient CreateClient(HttpStatusCode status, string json)
    {
        var http = new HttpClient(new FakeHandler(status, json))
        {
            BaseAddress = new Uri("https://example.test/")
        };
        return new OpenMeteoClient(http, Options.Create(new WeatherOptions()));
    }

    private class FakeHandler(HttpStatusCode status, string json) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request, CancellationToken cancellationToken) =>
            Task.FromResult(new HttpResponseMessage(status)
            {
                Content = new StringContent(json, Encoding.UTF8, "application/json")
            });
    }
}
