# Gestion de Bibliothèque

Application de bureau WPF (.NET 10) permettant de gérer l'inventaire d'une bibliothèque avec une base de données MySQL. Développée dans le cadre du module C#.

---

## Fonctionnalités

### Gestion des livres
- Ajouter, modifier et supprimer des livres
- Affichage sous forme de tableau (DataGrid)
- Validation des champs obligatoires (titre, auteur, ISBN)
- Gestion des doublons d'ISBN (erreur MySQL 1062)
- Affichage de la couverture du livre (sélection via explorateur de fichiers)

### Recherche & tri
- Recherche **en temps réel** (live search) par titre, auteur, genre ou ISBN
- Tri par titre, auteur, année de publication, genre ou disponibilité

### Gestion des emprunts *(bonus)*
- Fenêtre dédiée pour les emprunts
- Enregistrement d'un emprunt avec date de retour prévue
- Enregistrement du retour (remise automatique du livre en disponible)
- Statuts visuels : ✅ Rendu / ⚠️ Retard / 📖 En cours

---

## Stack technique

| Élément | Détail |
|---|---|
| Langage | C# |
| Framework UI | WPF (.NET 10) |
| Base de données | MySQL |
| Connecteur | MySqlConnector 2.5.0 |
| IDE recommandé | Visual Studio / Rider |

---

## Prérequis

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- MySQL Server (port `3308` par défaut dans le projet)

---

## Installation & lancement

### 1. Créer la base de données

Exécuter le script de création des tables :

```sql
-- script.sql
```

Puis insérer les données de test :

```sql
-- insert.sql
```

Les deux fichiers se trouvent à la racine du projet.

### 2. Configurer la connexion

Dans `MainWindow.xaml.cs`, modifier la chaîne de connexion si nécessaire :

```csharp
private const string ConnectionString =
    "server=localhost;port=3308;database=gestion_bibliotheque;user=root;password=VOTRE_MOT_DE_PASSE";
```

### 3. Lancer l'application

```bash
cd TP1-CSharp
dotnet run
```

Ou ouvrir la solution `.sln` dans Visual Studio / Rider et lancer avec F5.

---

## Structure du projet

```
TP1-CSharp/
├── MainWindow.xaml          # Interface principale (liste des livres)
├── MainWindow.xaml.cs       # Logique CRUD, recherche, tri
├── EmpruntsWindow.xaml      # Interface de gestion des emprunts
├── EmpruntsWindow.xaml.cs   # Logique des emprunts et retours
├── script.sql               # Création des tables MySQL
└── insert.sql               # Données de test
```

---

## Modèle de données

```
livres
  id_livre, titre, auteur, isbn (UNIQUE), annee_publication,
  genre, rayon, etagere, disponibilite, chemin_couverture

emprunteurs
  id_emprunteur, nom, prenom, telephone, email (UNIQUE)

emprunts
  id_emprunt, id_livre (FK), id_emprunteur (FK),
  date_emprunt, date_retour_prevue, date_retour_reelle
```

Les clés étrangères sont définies avec `ON DELETE CASCADE`.

---

## Points techniques notables

- **Requêtes paramétrées** — utilisation de `MySqlParameter` pour prévenir les injections SQL
- **Transactions SQL** — l'emprunt et le retour d'un livre sont atomiques (`BeginTransaction`)
- **Recherche live** — le DataGrid se met à jour à chaque frappe clavier via `TextChanged`
- **Pattern ViewModel** — classes `LivreViewModel` et `EmpruntViewModel` séparant logique d'affichage et données