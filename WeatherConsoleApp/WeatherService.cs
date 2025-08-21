using System;
using System.Net.Http;
using System.Threading.Tasks;
using Newtonsoft.Json.Linq;
using WeatherConsoleApp.Models;

namespace WeatherConsoleApp
{
    public class WeatherService
    {
        private static readonly HttpClient _http = new HttpClient();
        // Removed API key + base URL fields.
        // Mapping of Open-Meteo weather codes to simple descriptions.
        private static readonly Dictionary<int, string> _codeMap = new()
        {
            { 0, "Clear" }, { 1, "Mainly clear" }, { 2, "Partly cloudy" }, { 3, "Overcast" },
            { 45, "Fog" }, { 48, "Depositing rime fog" },
            { 51, "Light drizzle" }, { 53, "Moderate drizzle" }, { 55, "Dense drizzle" },
            { 61, "Slight rain" }, { 63, "Rain" }, { 65, "Heavy rain" },
            { 71, "Slight snow" }, { 73, "Snow" }, { 75, "Heavy snow" },
            { 80, "Rain showers" }, { 81, "Heavy rain showers" }, { 82, "Violent rain showers" },
            { 95, "Thunderstorm" }, { 96, "Thunderstorm w/ slight hail" }, { 99, "Thunderstorm w/ heavy hail" }
        };

        public WeatherService() { /* No API key required now. */ }

        public async Task<WeatherInfo> GetWeatherAsync(string city)
        {
            if (string.IsNullOrWhiteSpace(city))
                throw new ArgumentException("City cannot be empty.", nameof(city));

            // 1. Geocode city to lat/lon
            var geoUrl = $"https://geocoding-api.open-meteo.com/v1/search?name={Uri.EscapeDataString(city)}&count=1";
            var geoJson = await GetStringSafeAsync(geoUrl, "geocoding");
            var geo = JObject.Parse(geoJson);
            var first = geo["results"]?.First;
            if (first == null)
                throw new InvalidOperationException("City not found.");
            var latitude = first["latitude"]?.ToObject<double>() ?? throw new InvalidOperationException("Latitude missing.");
            var longitude = first["longitude"]?.ToObject<double>() ?? throw new InvalidOperationException("Longitude missing.");
            var resolvedName = first["name"]?.ToString() ?? city;

            // 2. Fetch current weather
            var weatherUrl = $"https://api.open-meteo.com/v1/forecast?latitude={latitude}&longitude={longitude}&current_weather=true";
            var weatherJson = await GetStringSafeAsync(weatherUrl, "weather");
            var w = JObject.Parse(weatherJson)["current_weather"];
            if (w == null)
                throw new InvalidOperationException("Current weather data unavailable.");

            var temp = w["temperature"]?.ToObject<double?>() ?? double.NaN;
            var code = w["weathercode"]?.ToObject<int?>() ?? -1;
            var condition = _codeMap.TryGetValue(code, out var desc) ? desc : $"Code {code}";

            return new WeatherInfo
            {
                City = resolvedName,
                Temperature = temp,
                Condition = condition
            };
        }

        private static async Task<string> GetStringSafeAsync(string url, string context)
        {
            HttpResponseMessage resp;
            try
            {
                resp = await _http.GetAsync(url);
            }
            catch (HttpRequestException ex)
            {
                throw new InvalidOperationException($"Network error during {context} request.", ex);
            }

            if (!resp.IsSuccessStatusCode)
                throw new InvalidOperationException($"{context} API error {(int)resp.StatusCode} {resp.ReasonPhrase}");

            return await resp.Content.ReadAsStringAsync();
        }
    }
}