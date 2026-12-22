using Microsoft.Extensions.Options;
using Weather.Api;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddProblemDetails();
builder.Services.Configure<WeatherOptions>(
    builder.Configuration.GetSection("Weather"));

builder.Services.AddHttpClient<OpenMeteoClient>((sp, http) =>
{
    var options = sp.GetRequiredService<IOptions<WeatherOptions>>().Value;
    http.BaseAddress = new Uri(options.BaseUrl);
    http.Timeout = TimeSpan.FromSeconds(10);
});

builder.Services.AddSingleton<WeatherStore>();
builder.Services.AddScoped<WeatherService>();

var app = builder.Build();

app.UseExceptionHandler();
app.MapGet("/api/weather",
    (WeatherService service, CancellationToken ct) => service.GetAllAsync(ct));

app.Run();