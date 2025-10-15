using System.Text.Json.Serialization;

namespace WeatherApi.Models
{
    // API V2.5
    public class OpenWeatherResponse
    {
        public MainInfo Main { get; set; } = new();
        public WindInfo Wind { get; set; } = new();
        public List<WeatherDescription> Weather { get; set; } = new();
        [JsonPropertyName("timezone")]
        public decimal TimezoneOffset { get; set; }
        public string Name { get; set; } = string.Empty;
    }

    public class MainInfo
    {
        public decimal Temp { get; set; }
        public int Humidity { get; set; }
    }

    public class WindInfo
    {
        [JsonPropertyName("speed")]
        public decimal WindSpeed { get; set; }
    }

    public class WeatherDescription
    {
        public string Description { get; set; } = string.Empty;
        public string Icon { get; set; } = string.Empty;
    }

    // API V3.0
    public class WeatherResponse
    {
        public decimal Lat { get; set; }
        public decimal Lon { get; set; }
        public string? Timezone { get; set; }
        [JsonPropertyName("timezone_offset")]
        public decimal TimezoneOffset { get; set; }
        public CurrentWeather Current { get; set; } = new();
    }

    public class CurrentWeather
    {
        public decimal Temp { get; set; }
        public int Humidity { get; set; }
        [JsonPropertyName("wind_speed")]
        public decimal WindSpeed { get; set; }
        public List<WeatherDescription> Weather { get; set; } = new();
    }

    public class WeatherDescriptionV3
    {
        public string Main { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Icon { get; set; } = string.Empty;
    }
}
