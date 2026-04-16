using System;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using TP2_CSharp.Models;
using TP2_CSharp.Services;

namespace TP2_CSharp
{
    public partial class MainWindow : Window
    {
        private readonly WeatherService _weatherService = new();
        private readonly FavoritesService _favoritesService = new();
        private WeatherData? _currentWeather;
        private const string PlaceholderText = "Entrez une ville...";

        public MainWindow()
        {
            InitializeComponent();
            RefreshFavoritesList();
        }

        // ============================
        // SEARCH HANDLERS
        // ============================

        private async void SearchButton_Click(object sender, RoutedEventArgs e)
        {
            await SearchCity();
        }

        private async void CitySearchBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Return || e.Key == Key.Enter)
                await SearchCity();
        }

        private async System.Threading.Tasks.Task SearchCity()
        {
            var input = CitySearchBox.Text.Trim();
            if (string.IsNullOrWhiteSpace(input) || input == PlaceholderText)
            {
                ShowError("Veuillez entrer le nom d'une ville.");
                return;
            }

            HideError();
            ShowLoading(true);
            HideWeather();

            try
            {
                var geo = await _weatherService.GeocodeAsync(input);
                if (geo == null)
                {
                    ShowError($"Ville \"{input}\" introuvable. Vérifiez l'orthographe.");
                    ShowLoading(false);
                    return;
                }

                var (name, lat, lon) = geo.Value;
                _currentWeather = await _weatherService.GetForecastAsync(name, lat, lon);
                DisplayWeather(_currentWeather);
            }
            catch (Exception ex)
            {
                ShowError($"Erreur réseau : {ex.Message}");
            }
            finally
            {
                ShowLoading(false);
            }
        }

        // ============================
        // DISPLAY
        // ============================

        private void DisplayWeather(WeatherData data)
        {
            if (data.Forecasts.Count == 0) return;

            var today = data.Forecasts[0];

            // Header
            CityNameText.Text = data.CityName;
            DateText.Text = FormatDate(today.Date, full: true);

            // Current weather
            CurrentIconText.Text = today.Icon;
            CurrentTempText.Text = $"{today.TempCurrent:F1}°C";
            CurrentDescText.Text = today.Description;
            WindText.Text = $"{today.WindSpeed} km/h";
            HumidityText.Text = $"{today.Humidity} %";
            CloudText.Text = $"{today.CloudCover} %";

            // Favorite button state
            UpdateFavoriteButton();

            // 7-day forecast cards
            ForecastDaysPanel.Children.Clear();
            foreach (var day in data.Forecasts)
            {
                var card = BuildDayCard(day, isToday: day == today);
                ForecastDaysPanel.Children.Add(card);
            }

            CurrentWeatherPanel.Visibility = Visibility.Visible;
            ForecastPanel.Visibility = Visibility.Visible;
        }

        private Border BuildDayCard(DayForecast day, bool isToday)
        {
            var bg = isToday ? new SolidColorBrush(Color.FromRgb(233, 69, 96)) 
                              : new SolidColorBrush(Color.FromRgb(15, 52, 96));

            var card = new Border
            {
                Background = bg,
                CornerRadius = new CornerRadius(10),
                Padding = new Thickness(12, 10, 12, 10),
                Margin = new Thickness(4, 0, 4, 0),
                MinWidth = 110
            };

            var sp = new StackPanel { HorizontalAlignment = HorizontalAlignment.Center };

            sp.Children.Add(new TextBlock
            {
                Text = isToday ? "Aujourd'hui" : FormatDate(day.Date),
                Foreground = isToday ? Brushes.White : new SolidColorBrush(Color.FromRgb(170, 170, 170)),
                FontSize = 11,
                FontWeight = FontWeights.SemiBold,
                HorizontalAlignment = HorizontalAlignment.Center
            });

            sp.Children.Add(new TextBlock
            {
                Text = day.Icon,
                FontSize = 30,
                HorizontalAlignment = HorizontalAlignment.Center,
                Margin = new Thickness(0, 6, 0, 4)
            });

            sp.Children.Add(new TextBlock
            {
                Text = day.Description,
                Foreground = Brushes.White,
                FontSize = 10,
                TextWrapping = TextWrapping.Wrap,
                TextAlignment = TextAlignment.Center,
                MaxWidth = 100,
                HorizontalAlignment = HorizontalAlignment.Center,
                Margin = new Thickness(0, 0, 0, 6)
            });

            // Temp max / min
            var tempPanel = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Center };
            tempPanel.Children.Add(new TextBlock
            {
                Text = $"{day.TempMax:F0}°",
                Foreground = Brushes.White,
                FontSize = 16,
                FontWeight = FontWeights.Bold
            });
            tempPanel.Children.Add(new TextBlock
            {
                Text = $" / {day.TempMin:F0}°",
                Foreground = new SolidColorBrush(Color.FromRgb(170, 200, 255)),
                FontSize = 13,
                VerticalAlignment = VerticalAlignment.Bottom,
                Margin = new Thickness(0, 0, 0, 1)
            });
            sp.Children.Add(tempPanel);

            // Extra info
            sp.Children.Add(MakeInfoLine("💧", $"{day.Humidity}%"));
            sp.Children.Add(MakeInfoLine("💨", $"{day.WindSpeed} km/h"));
            sp.Children.Add(MakeInfoLine("☁️", $"{day.CloudCover}%"));

            card.Child = sp;
            return card;
        }

        private static TextBlock MakeInfoLine(string icon, string value)
            => new()
            {
                Text = $"{icon} {value}",
                Foreground = new SolidColorBrush(Color.FromRgb(170, 200, 255)),
                FontSize = 11,
                HorizontalAlignment = HorizontalAlignment.Center,
                Margin = new Thickness(0, 2, 0, 0)
            };

        // ============================
        // FAVORITES
        // ============================

        private void FavoriteToggleButton_Click(object sender, RoutedEventArgs e)
        {
            if (_currentWeather == null) return;

            if (_favoritesService.IsFavorite(_currentWeather.CityName))
            {
                _favoritesService.Remove(_currentWeather.CityName);
            }
            else
            {
                _favoritesService.Add(new FavoriteCity
                {
                    Name = _currentWeather.CityName,
                    Latitude = _currentWeather.Latitude,
                    Longitude = _currentWeather.Longitude
                });
            }

            UpdateFavoriteButton();
            RefreshFavoritesList();
        }

        private void UpdateFavoriteButton()
        {
            if (_currentWeather == null) return;
            bool isFav = _favoritesService.IsFavorite(_currentWeather.CityName);
            FavoriteToggleButton.Content = isFav ? "💛 Retirer des favoris" : "⭐ Ajouter aux favoris";
            FavoriteToggleButton.Background = isFav
                ? new SolidColorBrush(Color.FromRgb(180, 100, 0))
                : new SolidColorBrush(Color.FromRgb(15, 52, 96));
        }

        private void RefreshFavoritesList()
        {
            FavoritesPanel.Children.Clear();
            var favs = _favoritesService.Favorites;
            NoFavoritesText.Visibility = favs.Count == 0 ? Visibility.Visible : Visibility.Collapsed;

            foreach (var fav in favs)
            {
                var row = new Border
                {
                    Background = new SolidColorBrush(Color.FromRgb(15, 52, 96)),
                    CornerRadius = new CornerRadius(8),
                    Padding = new Thickness(10, 8, 10, 8),
                    Margin = new Thickness(0, 0, 0, 8)
                };

                var grid = new Grid();
                grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

                var cityBtn = new Button
                {
                    Content = $"📍 {fav.Name}",
                    Background = Brushes.Transparent,
                    BorderThickness = new Thickness(0),
                    Foreground = Brushes.White,
                    FontSize = 12,
                    HorizontalAlignment = HorizontalAlignment.Left,
                    Cursor = Cursors.Hand,
                    Padding = new Thickness(0),
                    Tag = fav
                };
                cityBtn.Click += async (s, e) =>
                {
                    var f = (FavoriteCity)((Button)s).Tag;
                    ShowLoading(true);
                    HideWeather();
                    HideError();
                    try
                    {
                        _currentWeather = await _weatherService.GetForecastAsync(f.Name, f.Latitude, f.Longitude);
                        DisplayWeather(_currentWeather);
                    }
                    catch (Exception ex) { ShowError($"Erreur : {ex.Message}"); }
                    finally { ShowLoading(false); }
                };

                var deleteBtn = new Button
                {
                    Content = "✕",
                    Background = new SolidColorBrush(Color.FromRgb(100, 30, 30)),
                    BorderThickness = new Thickness(0),
                    Foreground = Brushes.White,
                    FontSize = 11,
                    Width = 24,
                    Height = 24,
                    Cursor = Cursors.Hand,
                    Tag = fav.Name
                };
                deleteBtn.Template = RoundButtonTemplate();
                deleteBtn.Click += (s, e) =>
                {
                    _favoritesService.Remove((string)((Button)s).Tag);
                    RefreshFavoritesList();
                    if (_currentWeather != null) UpdateFavoriteButton();
                };

                Grid.SetColumn(cityBtn, 0);
                Grid.SetColumn(deleteBtn, 1);
                grid.Children.Add(cityBtn);
                grid.Children.Add(deleteBtn);
                row.Child = grid;
                FavoritesPanel.Children.Add(row);
            }
        }

        private static ControlTemplate RoundButtonTemplate()
        {
            var template = new ControlTemplate(typeof(Button));
            var border = new FrameworkElementFactory(typeof(Border));
            border.SetValue(Border.CornerRadiusProperty, new CornerRadius(12));
            border.SetValue(Border.BackgroundProperty, new TemplateBindingExtension(Button.BackgroundProperty));
            var content = new FrameworkElementFactory(typeof(ContentPresenter));
            content.SetValue(ContentPresenter.HorizontalAlignmentProperty, HorizontalAlignment.Center);
            content.SetValue(ContentPresenter.VerticalAlignmentProperty, VerticalAlignment.Center);
            border.AppendChild(content);
            template.VisualTree = border;
            return template;
        }

        // ============================
        // HELPERS
        // ============================

        private void ShowLoading(bool show)
            => LoadingPanel.Visibility = show ? Visibility.Visible : Visibility.Collapsed;

        private void HideWeather()
        {
            CurrentWeatherPanel.Visibility = Visibility.Collapsed;
            ForecastPanel.Visibility = Visibility.Collapsed;
        }

        private void ShowError(string msg)
        {
            ErrorText.Text = msg;
            ErrorText.Visibility = Visibility.Visible;
        }

        private void HideError()
            => ErrorText.Visibility = Visibility.Collapsed;

        private static string FormatDate(string dateStr, bool full = false)
        {
            if (!DateTime.TryParse(dateStr, out var dt)) return dateStr;
            var ci = new CultureInfo("fr-FR");
            return full
                ? dt.ToString("dddd d MMMM yyyy", ci)
                : dt.ToString("ddd d MMM", ci);
        }

        private void CitySearchBox_GotFocus(object sender, RoutedEventArgs e)
        {
            if (CitySearchBox.Text == PlaceholderText)
            {
                CitySearchBox.Text = "";
                CitySearchBox.Foreground = Brushes.White;
            }
        }

        private void CitySearchBox_LostFocus(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(CitySearchBox.Text))
            {
                CitySearchBox.Text = PlaceholderText;
                CitySearchBox.Foreground = new SolidColorBrush(Color.FromRgb(136, 136, 136));
            }
        }
    }
}
