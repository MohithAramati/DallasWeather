using System.Net;
using System.Text;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Weather.Api;

namespace Weather.Tests;

public class WeatherServiceTests
{
    private readonly string _root = Directory.CreateTempSubdirectory().FullName;

    [Fact]
    public async Task Second_request_uses_saved_file()
    {
        var handler = new StubHandler(_ => HttpStatusCode.OK);
        var service = CreateService(handler, "02/27/2021");

        await service.GetAllAsync(CancellationToken.None);
        await service.GetAllAsync(CancellationToken.None);

        Assert.Equal(1, handler.Calls);
    }

    [Fact]
    public async Task One_bad_date_does_not_stop_the_others()
    {
        var handler = new StubHandler(query => query.Contains("start_date=2021-02-27")
            ? HttpStatusCode.InternalServerError
            : HttpStatusCode.OK);
        var service = CreateService(handler,
            "02/27/2021", "April 31, 2022", "June 2, 2022");

        var results = await service.GetAllAsync(CancellationToken.None);

        Assert.Equal(new[] { "Error", "InvalidDate", "Ok" },
            results.Select(r => r.Status));
    }

    private WeatherService CreateService(StubHandler handler, params string[] dates)
    {
        File.WriteAllLines(Path.Combine(_root, "dates.txt"), dates);
        var http = new HttpClient(handler) { BaseAddress = new Uri("https://example.test/") };

        return new WeatherService(
            new OpenMeteoClient(http, Options.Create(new WeatherOptions())),
            TestStore.Create(_root), new FakeEnvironment(_root),
            NullLogger<WeatherService>.Instance);
    }

    private class StubHandler(Func<string, HttpStatusCode> status) : HttpMessageHandler
    {
        private const string Json =
            """{"daily":{"temperature_2m_min":[50],"temperature_2m_max":[70],"precipitation_sum":[0]}}""";

        public int Calls { get; private set; }

        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request, CancellationToken cancellationToken)
        {
            Calls++;
            return Task.FromResult(new HttpResponseMessage(status(request.RequestUri!.Query))
            {
                Content = new StringContent(Json, Encoding.UTF8, "application/json")
            });
        }
    }
}