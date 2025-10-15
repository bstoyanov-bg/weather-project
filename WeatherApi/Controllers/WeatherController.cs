using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using WeatherApi.Models;

namespace WeatherApi.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class WeatherController : ControllerBase
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _config;

        public WeatherController(IHttpClientFactory httpClientFactory, IConfiguration config)
        {
            _httpClientFactory = httpClientFactory;
            _config = config;
        }

        [HttpGet]
        public async Task<IActionResult> Get([FromQuery] double lat, [FromQuery] double lon)
        {
            // Validate - magic numbers can be written in a class with constants
            if (lat < -90 || lat > 90 || lon < -180 || lon > 180)
            {
                return StatusCode(400, "Invalid Coordinates");
            }

            var apiKey25 = _config["OpenWeather:ApiKey2.5"];
            var apiKey30 = _config["OpenWeather:ApiKey3.0"];

            var client = _httpClientFactory.CreateClient();
            // Paid (V3.0 - One Call)
            var urlV3 = $"https://api.openweathermap.org/data/3.0/onecall?lat={lat}&lon={lon}&exclude=minutely,hourly,daily,alerts&appid={apiKey30}&units=metric";
            // Free (2.5)
            var urlV25 = $"https://api.openweathermap.org/data/2.5/weather?lat={lat}&lon={lon}&appid={apiKey25}&units=metric";

            try
            {
                // Try V3
                var response = await client.GetAsync(urlV3);

                if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                {
                    // If V3 fails use V2.5
                    response = await client.GetAsync(urlV25);

                    if (!response.IsSuccessStatusCode)
                    {
                        // Return
                        return StatusCode(502, "Error fetching weather from OpenWeather (v2.5)");
                    }

                    var dataV25 = await response.Content.ReadFromJsonAsync<OpenWeatherResponse>();

                    // Modify Timezone
                    string timezoneOffsettLabelV25 = ModifyTimezoneOffset(dataV25?.TimezoneOffset);

                    // Build model
                    var resultV25 = new
                    {
                        temperature = dataV25?.Main?.Temp ?? 0,
                        humidity = dataV25?.Main?.Humidity ?? 0,
                        windSpeed = dataV25?.Wind?.WindSpeed ?? 0,
                        description = dataV25?.Weather?.FirstOrDefault()?.Description ?? string.Empty,
                        icon = dataV25?.Weather?.FirstOrDefault()?.Icon ?? string.Empty,
                        timezoneOffset = timezoneOffsettLabelV25,
                        city = dataV25?.Name ?? "Unknown"
                    };

                    // Return
                    return Ok(resultV25);
                }

                if (!response.IsSuccessStatusCode)
                {
                    return StatusCode(502, "Error fetching weather from OpenWeather (v3.0).");
                }

                // If V3 is working
                var json = await response.Content.ReadAsStringAsync();
                var dataV3 = JsonSerializer.Deserialize<WeatherResponse>(json, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                // Get city name via reverse geocoding (API call)
                var cityName = await GetCityName(lat, lon, apiKey30, client);

                // Modify Timezone
                string timezoneOffsettLabelV3 = ModifyTimezoneOffset(dataV3?.TimezoneOffset);

                // Build model
                var result = new
                {
                    temperature = dataV3?.Current.Temp ?? 0,
                    humidity = dataV3?.Current.Humidity ?? 0,
                    windSpeed = dataV3?.Current.WindSpeed ?? 0,
                    description = dataV3?.Current.Weather.FirstOrDefault()?.Description ?? string.Empty,
                    icon = dataV3?.Current.Weather.FirstOrDefault()?.Icon ?? string.Empty,
                    timezone = dataV3?.Timezone ?? "Unknown",
                    timezoneOffset = timezoneOffsettLabelV3,
                    city = cityName
                };

                // Return
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(502, $"Error contacting OpenWeather API: {ex.Message}");
            }
        }

        private async Task<string> GetCityName(double lat, double lon, string? apiKey, HttpClient client)
        {
            try
            {
                var geoUrl = $"https://api.openweathermap.org/geo/1.0/reverse?lat={lat}&lon={lon}&limit=1&appid={apiKey}";

                var response = await client.GetAsync(geoUrl);
                if (!response.IsSuccessStatusCode)
                {
                    // Return
                    return "Unknown";
                }

                var json = await response.Content.ReadAsStringAsync();
                var arr = JsonSerializer.Deserialize<JsonElement[]>(json);

                if (arr?.Length > 0 && arr[0].TryGetProperty("name", out var name))
                {
                    return name.GetString() ?? "Unknown";
                }
            }
            catch 
            { 

            }

            // Return
            return "Unknown";
        }

        private string ModifyTimezoneOffset(decimal? value)
        {
            if (value == null)
            {
                // Return
                return "Unknown";
            }

            int offsetSeconds = (int)value.Value;
            int hours = offsetSeconds / 3600;
            int minutes = Math.Abs((offsetSeconds % 3600) / 60);

            string sign = hours >= 0 ? "+" : "-";
            int absHours = Math.Abs(hours);

            string timezoneLabel = minutes > 0
                ? $"UTC{sign}{absHours:D2}:{minutes:D2}"
                : $"UTC{sign}{absHours:D2}";

            // Return
            return timezoneLabel;
        }
    }
}
