using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using TP2_CSharp.Models;

namespace TP2_CSharp.Services
{
    public class FavoritesService
    {
        private readonly string _filePath;
        private List<FavoriteCity> _favorites = new();

        public FavoritesService()
        {
            var appData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
            var dir = Path.Combine(appData, "TP2-CSharp-Meteo");
            Directory.CreateDirectory(dir);
            _filePath = Path.Combine(dir, "favorites.json");
            Load();
        }

        public IReadOnlyList<FavoriteCity> Favorites => _favorites.AsReadOnly();

        public bool IsFavorite(string cityName)
            => _favorites.Exists(f => f.Name.Equals(cityName, StringComparison.OrdinalIgnoreCase));

        public void Add(FavoriteCity city)
        {
            if (!IsFavorite(city.Name))
            {
                _favorites.Add(city);
                Save();
            }
        }

        public void Remove(string cityName)
        {
            _favorites.RemoveAll(f => f.Name.Equals(cityName, StringComparison.OrdinalIgnoreCase));
            Save();
        }

        private void Load()
        {
            if (!File.Exists(_filePath)) return;
            try
            {
                var json = File.ReadAllText(_filePath);
                _favorites = JsonSerializer.Deserialize<List<FavoriteCity>>(json) ?? new();
            }
            catch { _favorites = new(); }
        }

        private void Save()
        {
            var json = JsonSerializer.Serialize(_favorites, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(_filePath, json);
        }
    }
}
