namespace WeatherStation;

public record WeatherReport
{
    public string Location { get; init; } = "";
    public DateTime Timestamp { get; init; }
    public decimal TemperatureC { get; init; }
    public decimal FeelsLikeC { get; init; }
    public int Humidity { get; init; }
    public int Pressure { get; init; }
    public decimal WindSpeed { get; init; }
    public int WindDirection { get; init; }
    public string Description { get; init; } = "";
}
