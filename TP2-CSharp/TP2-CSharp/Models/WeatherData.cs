using System.Collections.Generic;

namespace TP2_CSharp.Models
{
    public class WeatherData
    {
        public string CityName { get; set; } = "";
        public double Latitude { get; set; }
        public double Longitude { get; set; }
        public List<DayForecast> Forecasts { get; set; } = new();
    }

    public class DayForecast
    {
        public string Date { get; set; } = "";
        public double TempMin { get; set; }
        public double TempMax { get; set; }
        public double TempCurrent { get; set; }
        public int CloudCover { get; set; }       // %
        public int Humidity { get; set; }          // %
        public double WindSpeed { get; set; }       // km/h
        public int WeatherCode { get; set; }
        public string Description => GetDescription(WeatherCode);
        public string Icon => GetIcon(WeatherCode);

        private static string GetDescription(int code) => code switch
        {
            0 => "Ciel dégagé",
            1 => "Principalement dégagé",
            2 => "Partiellement nuageux",
            3 => "Couvert",
            45 or 48 => "Brouillard",
            51 or 53 or 55 => "Bruine",
            61 or 63 or 65 => "Pluie",
            71 or 73 or 75 => "Neige",
            80 or 81 or 82 => "Averses",
            85 or 86 => "Averses de neige",
            95 => "Orage",
            96 or 99 => "Orage avec grêle",
            _ => "Inconnu"
        };

        private static string GetIcon(int code) => code switch
        {
            0 => "☀️",
            1 => "🌤️",
            2 => "⛅",
            3 => "☁️",
            45 or 48 => "🌫️",
            51 or 53 or 55 => "🌦️",
            61 or 63 or 65 => "🌧️",
            71 or 73 or 75 => "❄️",
            80 or 81 or 82 => "🌧️",
            85 or 86 => "🌨️",
            95 => "⛈️",
            96 or 99 => "⛈️",
            _ => "🌡️"
        };
    }

    public class FavoriteCity
    {
        public string Name { get; set; } = "";
        public double Latitude { get; set; }
        public double Longitude { get; set; }
    }
}
