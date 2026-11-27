namespace ThePlatformCoreApi
{
    public class WeatherForecast
    {
        public DateOnly Date { get; set; }

        public int TemperatureC { get; set; }

        public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);

        public string? Summary { get; set; }
    }

    public class ResponseAPI
    {
        public string status { get; set; }
        public string message { get; set; }
        public object data { get; set; }
    }
}