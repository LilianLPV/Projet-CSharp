# Application Météo

Application de bureau WPF (.NET 8) affichant les prévisions météo sur 7 jours pour n'importe quelle ville, avec gestion des favoris. Développée dans le cadre du module C#.

---

## Fonctionnalités

### Recherche de ville
- Saisie du nom d'une ville dans un champ de recherche
- Lancement via le bouton ou la touche **Entrée**
- Géocodage automatique (résolution du nom → coordonnées GPS)
- Gestion des erreurs (ville introuvable, erreur réseau)

### Affichage météo
- Température actuelle, min et max
- Couverture nuageuse, humidité, vitesse du vent
- Icône et description des conditions météo
- Prévisions sur **7 jours** sous forme de cartes

### Gestion des favoris
- Ajout et suppression de villes en favoris
- Chargement rapide de la météo d'une ville favorite en un clic
- Sauvegarde persistante dans un fichier JSON (les favoris survivent entre les sessions)

---

## Stack technique

| Élément | Détail |
|---|---|
| Langage | C# |
| Framework UI | WPF (.NET 8) |
| API météo | [Open-Meteo](https://open-meteo.com/) |
| API géocodage | [Open-Meteo Geocoding](https://open-meteo.com/en/docs/geocoding-api) |
| Dépendances | Aucune (uniquement les bibliothèques .NET natives) |

---

## Prérequis

- [.NET 8 SDK](https://dotnet.microsoft.com/download)
- Connexion internet (pour les appels API)

---

## Installation & lancement

```bash
cd TP2-CSharp/TP2-CSharp
dotnet run
```

Ou ouvrir la solution `TP2-CSharp.sln` dans Visual Studio / Rider et lancer avec F5.

Aucune configuration supplémentaire n'est requise. L'API Open-Meteo est gratuite et ne nécessite pas de clé.

---

## Structure du projet

```
TP2-CSharp/
├── Models/
│   └── WeatherData.cs        # WeatherData, DayForecast, FavoriteCity
├── Services/
│   ├── WeatherService.cs     # Appels API (géocodage + météo)
│   └── FavoritesService.cs   # Lecture/écriture des favoris en JSON
├── MainWindow.xaml           # Interface principale
└── MainWindow.xaml.cs        # Logique UI et gestion des événements
```

---

## Fichier des favoris

Les favoris sont sauvegardés automatiquement dans :

```
%APPDATA%\TP2-CSharp-Meteo\favorites.json
```

Format exemple :

```json
[
  {
    "Name": "Paris, France",
    "Latitude": 48.85341,
    "Longitude": 2.3488
  }
]
```

---

## Points techniques notables

- **Programmation asynchrone** — tous les appels réseau utilisent `async/await` pour ne pas bloquer l'interface
- **Double appel API en chaîne** — géocodage (nom → lat/lon) puis prévisions météo (lat/lon → données)
- **Calcul d'humidité** — moyenne calculée à partir des 24 valeurs horaires retournées par l'API
- **Architecture en couches** — séparation stricte entre Models, Services et UI
- **Zéro dépendance externe** — `HttpClient` et `System.Text.Json` suffisent, pas de NuGet
- **Persistance sans base de données** — sérialisation JSON native dans `AppData`