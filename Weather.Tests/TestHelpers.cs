using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging.Abstractions;
using Weather.Api;

namespace Weather.Tests;

internal class FakeEnvironment(string root) : IHostEnvironment
{
    public string ApplicationName { get; set; } = "Tests";
    public string EnvironmentName { get; set; } = "Test";
    public string ContentRootPath { get; set; } = root;
    public IFileProvider ContentRootFileProvider { get; set; } = new NullFileProvider();
}

internal static class TestStore
{
    public static WeatherStore Create(string root) =>
        new(new FakeEnvironment(root), new ConfigurationBuilder().Build(),
            NullLogger<WeatherStore>.Instance);
}