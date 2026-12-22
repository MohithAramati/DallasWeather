# Dallas Historical Weather

Reads dates from a file, gets Dallas weather from Open-Meteo, saves each
day as JSON, and shows the results in a Blazor UI.

## Run it

Requires the .NET 10 SDK. Use two terminals:

```
dotnet run --project src/Weather.Api --launch-profile http
dotnet run --project src/Weather.Web --launch-profile http
```

- API: http://localhost:5080/api/weather
- UI: open the URL shown in the second terminal

In Visual Studio 2026, open the solution, choose Configure Startup Projects,
and start Weather.Api and Weather.Web.

Run the tests with `dotnet test`.

## Structure

- `src/Weather.Api`: date parsing, Open-Meteo client, storage and endpoint
- `src/Weather.Web`: Blazor Server UI
- `tests/Weather.Tests`: unit tests that never call the real API

## Design decisions

- Only known date formats are accepted, so dates can't be misread.
- Each date succeeds or fails on its own.
- Invalid dates are returned with an error instead of being hidden.
- Only successful results are saved, so failures are retried.
- A disk problem is logged but doesn't hide weather already fetched.

## Assumptions

- Slash dates are month/day/year.
- The API returns °F and inches. The UI can switch temperatures to °C.

## For production

- Retries with backoff and a circuit breaker
- A database or shared cache instead of local files
- Limited parallel requests for long date lists
- Health checks, metrics and a CI build