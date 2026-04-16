using System;
using System.Collections.Generic;
using System.Data;
using System.Windows;
using System.Windows.Media.Imaging;
using Microsoft.Win32;
using MySqlConnector;

namespace TP1_CSharp
{
    public partial class MainWindow : Window
    {

        private const string ConnectionString =
            "server=localhost;port=3308;database=gestion_bibliotheque;user=votre_user;password=votre_mdp"; // À adapter selon votre configuration

        private int _selectedLivreId = -1;


        public MainWindow()
        {
            InitializeComponent();
            ChargerLivres();
        }



        /// <summary></summary>
        private void ChargerLivres(string whereClause = "", MySqlParameter[]? parameters = null)
        {
            try
            {
                string query = @"
                    SELECT id_livre, titre, auteur, isbn,
                           annee_publication, genre, rayon, etagere,
                           disponibilite, chemin_couverture
                    FROM livres " + whereClause + " ORDER BY titre";

                using var conn = new MySqlConnection(ConnectionString);
                conn.Open();

                using var cmd = new MySqlCommand(query, conn);
                if (parameters != null)
                    cmd.Parameters.AddRange(parameters);

                using var dr = cmd.ExecuteReader();

                var livres = new List<LivreViewModel>();
                while (dr.Read())
                {
                    livres.Add(new LivreViewModel
                    {
                        id_livre           = dr.GetInt32("id_livre"),
                        titre              = dr["titre"].ToString() ?? "",
                        auteur             = dr["auteur"].ToString() ?? "",
                        isbn               = dr["isbn"].ToString() ?? "",
                        annee_publication  = dr.IsDBNull(dr.GetOrdinal("annee_publication"))
                                                ? (int?)null
                                                : dr.GetInt32("annee_publication"),
                        genre              = dr["genre"].ToString() ?? "",
                        rayon              = dr["rayon"].ToString() ?? "",
                        etagere            = dr["etagere"].ToString() ?? "",
                        disponibilite      = dr.GetBoolean("disponibilite"),
                        chemin_couverture  = dr["chemin_couverture"].ToString() ?? ""
                    });
                }

                DgLivres.ItemsSource = livres;
                TxtStatut.Text = $"{livres.Count} livre(s) affiché(s)";
            }
            catch (MySqlException ex)
            {
                MessageBox.Show($"Erreur MySQL : {ex.Message}", "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }


        /// <summary>Vérifie que les champs obligatoires sont remplis.</summary>
        private bool ValiderChamps()
        {
            if (string.IsNullOrWhiteSpace(TxtTitre.Text))
            {
                MessageBox.Show("Le champ « Titre » est obligatoire.", "Champ manquant",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                TxtTitre.Focus();
                return false;
            }
            if (string.IsNullOrWhiteSpace(TxtAuteur.Text))
            {
                MessageBox.Show("Le champ « Auteur » est obligatoire.", "Champ manquant",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                TxtAuteur.Focus();
                return false;
            }
            if (string.IsNullOrWhiteSpace(TxtIsbn.Text))
            {
                MessageBox.Show("Le champ « ISBN » est obligatoire.", "Champ manquant",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                TxtIsbn.Focus();
                return false;
            }
            if (!string.IsNullOrWhiteSpace(TxtAnnee.Text) &&
                !int.TryParse(TxtAnnee.Text, out _))
            {
                MessageBox.Show("Le champ « Année » doit être un nombre entier (ex : 1984).", "Valeur invalide",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                TxtAnnee.Focus();
                return false;
            }
            return true;
        }

        // ══════════════════════════════════════════════
        //  CRUD : AJOUTER
        // ══════════════════════════════════════════════

        private void BtnAjouter_Click(object sender, RoutedEventArgs e)
        {
            if (!ValiderChamps()) return;

            try
            {
                using var conn = new MySqlConnection(ConnectionString);
                conn.Open();

                const string query = @"
                    INSERT INTO livres (titre, auteur, isbn, annee_publication, genre, rayon, etagere, disponibilite, chemin_couverture)
                    VALUES (@titre, @auteur, @isbn, @annee, @genre, @rayon, @etagere, @dispo, @couverture)";

                using var cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@titre",     TxtTitre.Text.Trim());
                cmd.Parameters.AddWithValue("@auteur",    TxtAuteur.Text.Trim());
                cmd.Parameters.AddWithValue("@isbn",      TxtIsbn.Text.Trim());
                cmd.Parameters.AddWithValue("@annee",     string.IsNullOrWhiteSpace(TxtAnnee.Text)
                                                              ? DBNull.Value
                                                              : (object)int.Parse(TxtAnnee.Text));
                cmd.Parameters.AddWithValue("@genre",     TxtGenre.Text.Trim());
                cmd.Parameters.AddWithValue("@rayon",     TxtRayon.Text.Trim());
                cmd.Parameters.AddWithValue("@etagere",   TxtEtagere.Text.Trim());
                cmd.Parameters.AddWithValue("@dispo",     ChkDisponible.IsChecked ?? true);
                cmd.Parameters.AddWithValue("@couverture", TxtCheminCouverture.Text.Trim());

                cmd.ExecuteNonQuery();

                MessageBox.Show("✅ Livre ajouté avec succès !", "Succès",
                                MessageBoxButton.OK, MessageBoxImage.Information);
                ViderChamps();
                ChargerLivres();
            }
            catch (MySqlException ex) when (ex.Number == 1062)
            {
                MessageBox.Show("Un livre avec cet ISBN existe déjà.", "ISBN en double",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
            }
            catch (MySqlException ex)
            {
                MessageBox.Show($"Erreur MySQL : {ex.Message}", "Erreur",
                                MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // ══════════════════════════════════════════════
        //  CRUD : MODIFIER
        // ══════════════════════════════════════════════

        private void BtnModifier_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedLivreId == -1)
            {
                MessageBox.Show("Veuillez sélectionner un livre dans la liste avant de modifier.",
                                "Aucune sélection", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (!ValiderChamps()) return;

            try
            {
                using var conn = new MySqlConnection(ConnectionString);
                conn.Open();

                const string query = @"
                    UPDATE livres SET
                        titre              = @titre,
                        auteur             = @auteur,
                        isbn               = @isbn,
                        annee_publication  = @annee,
                        genre              = @genre,
                        rayon              = @rayon,
                        etagere            = @etagere,
                        disponibilite      = @dispo,
                        chemin_couverture  = @couverture
                    WHERE id_livre = @id";

                using var cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id",        _selectedLivreId);
                cmd.Parameters.AddWithValue("@titre",     TxtTitre.Text.Trim());
                cmd.Parameters.AddWithValue("@auteur",    TxtAuteur.Text.Trim());
                cmd.Parameters.AddWithValue("@isbn",      TxtIsbn.Text.Trim());
                cmd.Parameters.AddWithValue("@annee",     string.IsNullOrWhiteSpace(TxtAnnee.Text)
                                                              ? DBNull.Value
                                                              : (object)int.Parse(TxtAnnee.Text));
                cmd.Parameters.AddWithValue("@genre",     TxtGenre.Text.Trim());
                cmd.Parameters.AddWithValue("@rayon",     TxtRayon.Text.Trim());
                cmd.Parameters.AddWithValue("@etagere",   TxtEtagere.Text.Trim());
                cmd.Parameters.AddWithValue("@dispo",     ChkDisponible.IsChecked ?? true);
                cmd.Parameters.AddWithValue("@couverture", TxtCheminCouverture.Text.Trim());

                cmd.ExecuteNonQuery();

                MessageBox.Show("✅ Livre modifié avec succès !", "Succès",
                                MessageBoxButton.OK, MessageBoxImage.Information);
                ViderChamps();
                ChargerLivres();
            }
            catch (MySqlException ex) when (ex.Number == 1062)
            {
                MessageBox.Show("Un autre livre possède déjà cet ISBN.", "ISBN en double",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
            }
            catch (MySqlException ex)
            {
                MessageBox.Show($"Erreur MySQL : {ex.Message}", "Erreur",
                                MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // ══════════════════════════════════════════════
        //  CRUD : SUPPRIMER
        // ══════════════════════════════════════════════

        private void BtnSupprimer_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedLivreId == -1)
            {
                MessageBox.Show("Veuillez sélectionner un livre dans la liste avant de supprimer.",
                                "Aucune sélection", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var confirm = MessageBox.Show(
                $"Êtes-vous sûr de vouloir supprimer le livre « {TxtTitre.Text} » ?\nCette action est irréversible.",
                "Confirmation de suppression",
                MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (confirm != MessageBoxResult.Yes) return;

            try
            {
                using var conn = new MySqlConnection(ConnectionString);
                conn.Open();

                using var cmd = new MySqlCommand("DELETE FROM livres WHERE id_livre = @id", conn);
                cmd.Parameters.AddWithValue("@id", _selectedLivreId);
                cmd.ExecuteNonQuery();

                MessageBox.Show("🗑️ Livre supprimé.", "Supprimé",
                                MessageBoxButton.OK, MessageBoxImage.Information);
                ViderChamps();
                ChargerLivres();
            }
            catch (MySqlException ex)
            {
                MessageBox.Show($"Erreur MySQL : {ex.Message}", "Erreur",
                                MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // ══════════════════════════════════════════════
        //  RECHERCHE
        // ══════════════════════════════════════════════

        private void BtnRechercher_Click(object sender, RoutedEventArgs e)
        {
            LancerRecherche();
        }

        private void TxtRecherche_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
        {
            // Recherche en temps réel (live search)
            LancerRecherche();
        }

        private void LancerRecherche()
        {
            string terme = TxtRecherche.Text.Trim();

            if (string.IsNullOrEmpty(terme))
            {
                ChargerLivres();
                return;
            }

            string colonne = (CmbCritereRecherche.SelectedItem as System.Windows.Controls.ComboBoxItem)?.Content.ToString() switch
            {
                "Auteur" => "auteur",
                "Genre"  => "genre",
                "ISBN"   => "isbn",
                _        => "titre"
            };

            string where = $"WHERE {colonne} LIKE @terme";
            var param = new[] { new MySqlParameter("@terme", $"%{terme}%") };
            ChargerLivres(where, param);
        }

        private void BtnReinitialiser_Click(object sender, RoutedEventArgs e)
        {
            TxtRecherche.Clear();
            CmbCritereRecherche.SelectedIndex = 0;
            CmbTri.SelectedIndex = 0;
            ChargerLivres();
        }

        // ══════════════════════════════════════════════
        //  TRI
        // ══════════════════════════════════════════════

        private void CmbTri_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            if (DgLivres?.ItemsSource == null) return;

            var livres = DgLivres.ItemsSource as List<LivreViewModel>;
            if (livres == null) return;

            string selection = (CmbTri.SelectedItem as System.Windows.Controls.ComboBoxItem)?.Content.ToString() ?? "";

            List<LivreViewModel> trie = selection switch
            {
                "Titre (A→Z)"   => new List<LivreViewModel>(livres).OrderBy(l => l.titre).ToList(),
                "Auteur (A→Z)"  => new List<LivreViewModel>(livres).OrderBy(l => l.auteur).ToList(),
                "Année (récent)"=> new List<LivreViewModel>(livres).OrderByDescending(l => l.annee_publication).ToList(),
                "Genre"         => new List<LivreViewModel>(livres).OrderBy(l => l.genre).ToList(),
                "Disponible"    => new List<LivreViewModel>(livres).OrderByDescending(l => l.disponibilite).ToList(),
                _               => livres
            };

            DgLivres.ItemsSource = null;
            DgLivres.ItemsSource = trie;
        }

        // ══════════════════════════════════════════════
        //  SÉLECTION DANS LE DATAGRID
        // ══════════════════════════════════════════════

        private void DgLivres_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            if (DgLivres.SelectedItem is not LivreViewModel livre) return;

            _selectedLivreId      = livre.id_livre;
            TxtTitre.Text         = livre.titre;
            TxtAuteur.Text        = livre.auteur;
            TxtIsbn.Text          = livre.isbn;
            TxtAnnee.Text         = livre.annee_publication?.ToString() ?? "";
            TxtGenre.Text         = livre.genre;
            TxtRayon.Text         = livre.rayon;
            TxtEtagere.Text       = livre.etagere;
            ChkDisponible.IsChecked = livre.disponibilite;
            TxtCheminCouverture.Text = livre.chemin_couverture;

            // Afficher la couverture si le chemin est valide
            AfficherCouverture(livre.chemin_couverture);
        }

        private void AfficherCouverture(string chemin)
        {
            ImgCouverture.Source = null;
            if (string.IsNullOrWhiteSpace(chemin)) return;

            try
            {
                var uri = Uri.IsWellFormedUriString(chemin, UriKind.Absolute)
                    ? new Uri(chemin)
                    : new Uri(System.IO.Path.GetFullPath(chemin));
                ImgCouverture.Source = new BitmapImage(uri);
            }
            catch
            {
                // Chemin invalide ou fichier absent : on ne fait rien
            }
        }

        // ══════════════════════════════════════════════
        //  IMAGE DE COUVERTURE
        // ══════════════════════════════════════════════

        private void BtnChoisirImage_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new OpenFileDialog
            {
                Title  = "Choisir une image de couverture",
                Filter = "Images|*.jpg;*.jpeg;*.png;*.bmp;*.gif|Tous les fichiers|*.*"
            };

            if (dialog.ShowDialog() == true)
            {
                TxtCheminCouverture.Text = dialog.FileName;
                AfficherCouverture(dialog.FileName);
            }
        }

        // ══════════════════════════════════════════════
        //  GESTION DES EMPRUNTS (fenêtre dédiée)
        // ══════════════════════════════════════════════

        private void BtnGererEmprunts_Click(object sender, RoutedEventArgs e)
        {
            var fenetre = new EmpruntsWindow(ConnectionString);
            fenetre.Owner = this;
            fenetre.ShowDialog();
            // Recharger après la gestion d'emprunts (disponibilité peut avoir changé)
            ChargerLivres();
        }

        // ══════════════════════════════════════════════
        //  UTILITAIRES
        // ══════════════════════════════════════════════

        private void BtnActualiser_Click(object sender, RoutedEventArgs e)
        {
            ChargerLivres();
        }

        private void BtnVider_Click(object sender, RoutedEventArgs e)
        {
            ViderChamps();
        }

        private void ViderChamps()
        {
            _selectedLivreId = -1;
            TxtTitre.Clear();
            TxtAuteur.Clear();
            TxtIsbn.Clear();
            TxtAnnee.Clear();
            TxtGenre.Clear();
            TxtRayon.Clear();
            TxtEtagere.Clear();
            TxtCheminCouverture.Clear();
            ChkDisponible.IsChecked = true;
            ImgCouverture.Source = null;
            DgLivres.SelectedItem = null;
        }
    }


    public class LivreViewModel
    {
        public int     id_livre          { get; set; }
        public string  titre             { get; set; } = "";
        public string  auteur            { get; set; } = "";
        public string  isbn              { get; set; } = "";
        public int?    annee_publication { get; set; }
        public string  genre             { get; set; } = "";
        public string  rayon             { get; set; } = "";
        public string  etagere           { get; set; } = "";
        public bool    disponibilite     { get; set; }
        public string  chemin_couverture { get; set; } = "";

        public string disponibilite_texte  => disponibilite ? "✅ Dispo" : "❌ Emprunté";
        public string disponibilite_couleur => disponibilite ? "#27AE60" : "#E74C3C";
    }
}
