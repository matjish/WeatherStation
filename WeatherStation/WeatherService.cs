using System.Net.Http.Json;
using System.Text.Json;

namespace WeatherStation;

public class WeatherService
{
    private readonly HttpClient _http;
    private readonly string _apiKey;

    public WeatherService(string apiKey)
    {
        _apiKey = apiKey;
        _http = new HttpClient
        {
            BaseAddress = new Uri("https://api.openweathermap.org/")
        };
    }

    public async Task<WeatherReport> GetCurrentWeatherAsync(string location)
    {
        var url =
            $"data/2.5/weather?q={Uri.EscapeDataString(location)}&appid={_apiKey}&units=metric";

        var json = await _http.GetFromJsonAsync<JsonElement>(url);

        return new WeatherReport
        {
            Location = json.GetProperty("name").GetString() ?? location,
            Timestamp = DateTimeOffset.FromUnixTimeSeconds(
                json.GetProperty("dt").GetInt64()).LocalDateTime,
            TemperatureC = json.GetProperty("main").GetProperty("temp").GetDecimal(),
            FeelsLikeC = json.GetProperty("main").GetProperty("feels_like").GetDecimal(),
            Humidity = json.GetProperty("main").GetProperty("humidity").GetInt32(),
            Pressure = json.GetProperty("main").GetProperty("pressure").GetInt32(),
            WindSpeed = json.GetProperty("wind").GetProperty("speed").GetDecimal(),
            WindDirection = json.GetProperty("wind").TryGetProperty("deg", out var deg)
                ? deg.GetInt32() : 0,
            Description = json.GetProperty("weather")[0].GetProperty("description").GetString() ?? ""
        };
    }
}
