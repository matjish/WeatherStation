using WeatherStation;

var apiKey = Environment.GetEnvironmentVariable("WEATHER_API_KEY");
// Example: OpenWeatherMap city id or coordinates
var location = "London,UK";

if (string.IsNullOrWhiteSpace(apiKey))
{
    Console.WriteLine("Missing API key. Set WEATHER_API_KEY environment variable.");
    return;
}

var service = new WeatherService(apiKey);

while (true)
{
    try
    {
        var report = await service.GetCurrentWeatherAsync(location);

        Console.Clear();
        Console.WriteLine("=== Weather Station ===");
        Console.WriteLine($"Location: {report.Location}");
        Console.WriteLine($"Observed: {report.Timestamp:yyyy-MM-dd HH:mm:ss}");
        Console.WriteLine($"Temperature: {report.TemperatureC} °C");
        Console.WriteLine($"Feels Like: {report.FeelsLikeC} °C");
        Console.WriteLine($"Humidity: {report.Humidity}%");
        Console.WriteLine($"Pressure: {report.Pressure} hPa");
        Console.WriteLine($"Wind: {report.WindSpeed} m/s  (dir {report.WindDirection}°)");
        Console.WriteLine($"Conditions: {report.Description}");
        Console.WriteLine();
        Console.WriteLine("Updating again in 60s…");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Error fetching weather: {ex.Message}");
    }

    await Task.Delay(TimeSpan.FromMinutes(1));
}
