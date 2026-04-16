using System;
using System.Collections.Generic;
using System.Windows;
using MySqlConnector;

namespace TP1_CSharp
{
    public partial class EmpruntsWindow : Window
    {
        private readonly string _connectionString;
        private int _selectedEmpruntId = -1;

        public EmpruntsWindow(string connectionString)
        {
            InitializeComponent();
            _connectionString = connectionString;

            DpEmprunt.SelectedDate       = DateTime.Today;
            DpRetourPrevu.SelectedDate   = DateTime.Today.AddDays(14);

            ChargerLivresDisponibles();
            ChargerEmprunteurs();
            ChargerEmprunts();
        }


        private void ChargerLivresDisponibles()
        {
            try
            {
                using var conn = new MySqlConnection(_connectionString);
                conn.Open();
                const string q = "SELECT id_livre, titre, auteur FROM livres WHERE disponibilite = TRUE ORDER BY titre";
                using var cmd = new MySqlCommand(q, conn);
                using var dr  = cmd.ExecuteReader();

                var items = new List<ComboItem>();
                while (dr.Read())
                    items.Add(new ComboItem
                    {
                        Id      = dr.GetInt32("id_livre"),
                        Display = $"{dr["titre"]} — {dr["auteur"]}"
                    });

                CmbLivres.ItemsSource = items;
                if (items.Count > 0) CmbLivres.SelectedIndex = 0;
            }
            catch (MySqlException ex)
            {
                MessageBox.Show($"Erreur chargement livres : {ex.Message}", "Erreur",
                                MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ChargerEmprunteurs()
        {
            try
            {
                using var conn = new MySqlConnection(_connectionString);
                conn.Open();
                const string q = "SELECT id_emprunteur, nom, prenom FROM emprunteurs ORDER BY nom, prenom";
                using var cmd = new MySqlCommand(q, conn);
                using var dr  = cmd.ExecuteReader();

                var items = new List<ComboItem>();
                while (dr.Read())
                    items.Add(new ComboItem
                    {
                        Id      = dr.GetInt32("id_emprunteur"),
                        Display = $"{dr["nom"]} {dr["prenom"]}"
                    });

                CmbEmprunteurs.ItemsSource = items;
                if (items.Count > 0) CmbEmprunteurs.SelectedIndex = 0;
            }
            catch (MySqlException ex)
            {
                MessageBox.Show($"Erreur chargement emprunteurs : {ex.Message}", "Erreur",
                                MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ChargerEmprunts()
        {
            try
            {
                using var conn = new MySqlConnection(_connectionString);
                conn.Open();
                const string q = @"
                    SELECT e.id_emprunt,
                           l.titre AS titre_livre,
                           CONCAT(emp.nom, ' ', emp.prenom) AS nom_emprunteur,
                           e.date_emprunt,
                           e.date_retour_prevue,
                           e.date_retour_reelle
                    FROM emprunts e
                    JOIN livres       l   ON e.id_livre       = l.id_livre
                    JOIN emprunteurs  emp ON e.id_emprunteur  = emp.id_emprunteur
                    ORDER BY e.date_retour_reelle IS NOT NULL, e.date_retour_prevue";

                using var cmd = new MySqlCommand(q, conn);
                using var dr  = cmd.ExecuteReader();

                var emprunts = new List<EmpruntViewModel>();
                while (dr.Read())
                {
                    bool rendu = !dr.IsDBNull(dr.GetOrdinal("date_retour_reelle"));
                    var retourPrevue = dr.GetDateTime("date_retour_prevue");
                    bool enRetard   = !rendu && retourPrevue < DateTime.Today;

                    emprunts.Add(new EmpruntViewModel
                    {
                        id_emprunt          = dr.GetInt32("id_emprunt"),
                        titre_livre         = dr["titre_livre"].ToString() ?? "",
                        nom_emprunteur      = dr["nom_emprunteur"].ToString() ?? "",
                        date_emprunt        = dr.GetDateTime("date_emprunt"),
                        date_retour_prevue  = retourPrevue,
                        date_retour_reelle  = rendu ? dr.GetDateTime("date_retour_reelle") : (DateTime?)null,
                        statut              = rendu ? "✅ Rendu" : (enRetard ? "⚠️ Retard" : "📖 En cours"),
                        statut_couleur      = rendu ? "#27AE60" : (enRetard ? "#E74C3C" : "#2980B9")
                    });
                }

                DgEmprunts.ItemsSource = emprunts;
                TxtStatutEmprunt.Text  = $"{emprunts.Count} emprunt(s)";
            }
            catch (MySqlException ex)
            {
                MessageBox.Show($"Erreur chargement emprunts : {ex.Message}", "Erreur",
                                MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnEmprunter_Click(object sender, RoutedEventArgs e)
        {
            if (CmbLivres.SelectedItem is not ComboItem livre)
            {
                MessageBox.Show("Veuillez sélectionner un livre disponible.", "Champ manquant",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (CmbEmprunteurs.SelectedItem is not ComboItem emprunteur)
            {
                MessageBox.Show("Veuillez sélectionner un emprunteur.", "Champ manquant",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (DpEmprunt.SelectedDate == null || DpRetourPrevu.SelectedDate == null)
            {
                MessageBox.Show("Veuillez renseigner les deux dates.", "Champ manquant",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                using var conn = new MySqlConnection(_connectionString);
                conn.Open();
                using var tx = conn.BeginTransaction();

                // Insérer l'emprunt
                const string insertEmprunt = @"
                    INSERT INTO emprunts (id_livre, id_emprunteur, date_emprunt, date_retour_prevue)
                    VALUES (@idLivre, @idEmp, @dateEmp, @dateRetour)";
                using var cmdInsert = new MySqlCommand(insertEmprunt, conn, tx);
                cmdInsert.Parameters.AddWithValue("@idLivre",    livre.Id);
                cmdInsert.Parameters.AddWithValue("@idEmp",      emprunteur.Id);
                cmdInsert.Parameters.AddWithValue("@dateEmp",    DpEmprunt.SelectedDate!.Value);
                cmdInsert.Parameters.AddWithValue("@dateRetour", DpRetourPrevu.SelectedDate!.Value);
                cmdInsert.ExecuteNonQuery();

                // Marquer le livre comme non disponible
                const string updateLivre = "UPDATE livres SET disponibilite = FALSE WHERE id_livre = @id";
                using var cmdUpdate = new MySqlCommand(updateLivre, conn, tx);
                cmdUpdate.Parameters.AddWithValue("@id", livre.Id);
                cmdUpdate.ExecuteNonQuery();

                tx.Commit();

                MessageBox.Show("📤 Emprunt enregistré avec succès !", "Succès",
                                MessageBoxButton.OK, MessageBoxImage.Information);

                // Recharger
                ChargerLivresDisponibles();
                ChargerEmprunts();
            }
            catch (MySqlException ex)
            {
                MessageBox.Show($"Erreur MySQL : {ex.Message}", "Erreur",
                                MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnRetourner_Click(object sender, RoutedEventArgs e)
        {
            if (DgEmprunts.SelectedItem is not EmpruntViewModel emprunt)
            {
                MessageBox.Show("Veuillez sélectionner un emprunt dans la liste.",
                                "Aucune sélection", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (emprunt.date_retour_reelle.HasValue)
            {
                MessageBox.Show("Ce livre a déjà été rendu.", "Déjà rendu",
                                MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            try
            {
                using var conn = new MySqlConnection(_connectionString);
                conn.Open();
                using var tx = conn.BeginTransaction();

                // Mettre à jour la date de retour réelle
                const string updateEmprunt = @"
                    UPDATE emprunts SET date_retour_reelle = CURDATE()
                    WHERE id_emprunt = @id";
                using var cmdEmprunt = new MySqlCommand(updateEmprunt, conn, tx);
                cmdEmprunt.Parameters.AddWithValue("@id", emprunt.id_emprunt);
                cmdEmprunt.ExecuteNonQuery();

                // Remettre le livre disponible
                const string updateLivre = @"
                    UPDATE livres SET disponibilite = TRUE
                    WHERE id_livre = (SELECT id_livre FROM emprunts WHERE id_emprunt = @id2)";
                using var cmdLivre = new MySqlCommand(updateLivre, conn, tx);
                cmdLivre.Parameters.AddWithValue("@id2", emprunt.id_emprunt);
                cmdLivre.ExecuteNonQuery();

                tx.Commit();

                MessageBox.Show("📥 Retour enregistré ! Le livre est à nouveau disponible.", "Succès",
                                MessageBoxButton.OK, MessageBoxImage.Information);

                ChargerLivresDisponibles();
                ChargerEmprunts();
            }
            catch (MySqlException ex)
            {
                MessageBox.Show($"Erreur MySQL : {ex.Message}", "Erreur",
                                MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }

    // ══════════════════════════════════════════════
    //  MODÈLES
    // ══════════════════════════════════════════════

    public class ComboItem
    {
        public int    Id      { get; set; }
        public string Display { get; set; } = "";
    }

    public class EmpruntViewModel
    {
        public int       id_emprunt         { get; set; }
        public string    titre_livre        { get; set; } = "";
        public string    nom_emprunteur     { get; set; } = "";
        public DateTime  date_emprunt       { get; set; }
        public DateTime  date_retour_prevue { get; set; }
        public DateTime? date_retour_reelle { get; set; }
        public string    statut             { get; set; } = "";
        public string    statut_couleur     { get; set; } = "";
    }
}
