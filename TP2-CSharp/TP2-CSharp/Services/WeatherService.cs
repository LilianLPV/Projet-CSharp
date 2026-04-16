using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using TP2_CSharp.Models;

namespace TP2_CSharp.Services
{
    public class WeatherService
    {
        private readonly HttpClient _http = new();

        // Step 1: Geocoding — find lat/lon from city name (Open-Meteo Geocoding API)
        public async Task<(string name, double lat, double lon)?> GeocodeAsync(string city)
        {
            var url = $"https://geocoding-api.open-meteo.com/v1/search?name={Uri.EscapeDataString(city)}&count=1&language=fr&format=json";
            var json = await _http.GetStringAsync(url);
            using var doc = JsonDocument.Parse(json);

            if (!doc.RootElement.TryGetProperty("results", out var results) || results.GetArrayLength() == 0)
                return null;

            var r = results[0];
            var name = r.GetProperty("name").GetString() ?? city;
            var country = r.TryGetProperty("country", out var c) ? c.GetString() : "";
            var lat = r.GetProperty("latitude").GetDouble();
            var lon = r.GetProperty("longitude").GetDouble();

            return ($"{name}, {country}", lat, lon);
        }

        // Step 2: Fetch 7-day forecast from Open-Meteo Weather API
        public async Task<WeatherData> GetForecastAsync(string cityName, double lat, double lon)
        {
            var url = $"https://api.open-meteo.com/v1/forecast" +
                      $"?latitude={lat.ToString(System.Globalization.CultureInfo.InvariantCulture)}" +
                      $"&longitude={lon.ToString(System.Globalization.CultureInfo.InvariantCulture)}" +
                      $"&daily=weather_code,temperature_2m_max,temperature_2m_min,precipitation_sum,windspeed_10m_max,cloudcover_mean" +
                      $"&hourly=relativehumidity_2m" +
                      $"&current_weather=true" +
                      $"&timezone=auto" +
                      $"&forecast_days=7";

            var json = await _http.GetStringAsync(url);
            using var doc = JsonDocument.Parse(json);

            var daily = doc.RootElement.GetProperty("daily");
            var dates = daily.GetProperty("time");
            var codes = daily.GetProperty("weather_code");
            var tempMax = daily.GetProperty("temperature_2m_max");
            var tempMin = daily.GetProperty("temperature_2m_min");
            var windSpeed = daily.GetProperty("windspeed_10m_max");
            var cloudCover = daily.GetProperty("cloudcover_mean");

            // Humidity: average of hourly values per day
            var hourlyHumidity = doc.RootElement.GetProperty("hourly").GetProperty("relativehumidity_2m");
            var currentTemp = doc.RootElement.GetProperty("current_weather").GetProperty("temperature").GetDouble();

            var forecasts = new List<DayForecast>();
            int count = dates.GetArrayLength();

            for (int i = 0; i < count; i++)
            {
                // Average humidity for the day (24 hourly values per day)
                double humSum = 0;
                for (int h = i * 24; h < (i + 1) * 24 && h < hourlyHumidity.GetArrayLength(); h++)
                    humSum += hourlyHumidity[h].GetDouble();
                int humidity = (int)(humSum / 24);

                forecasts.Add(new DayForecast
                {
                    Date = dates[i].GetString() ?? "",
                    WeatherCode = codes[i].GetInt32(),
                    TempMax = tempMax[i].GetDouble(),
                    TempMin = tempMin[i].GetDouble(),
                    TempCurrent = i == 0 ? currentTemp : (tempMax[i].GetDouble() + tempMin[i].GetDouble()) / 2,
                    WindSpeed = windSpeed[i].GetDouble(),
                    CloudCover = (int)cloudCover[i].GetDouble(),
                    Humidity = humidity
                });
            }

            return new WeatherData
            {
                CityName = cityName,
                Latitude = lat,
                Longitude = lon,
                Forecasts = forecasts
            };
        }
    }
}
