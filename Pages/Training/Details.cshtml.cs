using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Data.SqlClient;
using System;
using System.Collections.Generic;
using GestionClub.Pages.Equipes;

namespace GestionClub.Pages.Training
{
    public class DetailsModel : PageModel
    {
        [BindProperty]
        public TrainingInfo TrainingInfo { get; set; } = new TrainingInfo();

        [BindProperty]
        public List<JoueurPresence> ListeJoueurs { get; set; } = new List<JoueurPresence>();

        public string errorMessage = "";
        public string successMessage = "";

        private readonly string connectionString = "Data Source=localhost\\SQLEXPRESS;Initial Catalog=GestionClub;Integrated Security=True;Encrypt=False";

        public void OnGet(int id)
        {
            if (id <= 0)
            {
                errorMessage = "ID de séance invalide.";
                return;
            }

            TrainingInfo.Id = id;
            ChargerDetailsSeance();

            // Charge la liste des joueurs uniquement si les détails de l'équipe ont été chargés avec succès
            if (TrainingInfo.EquipeId > 0)
            {
                ChargerListeJoueursAvecPresence();
            }
        }

        // --- Logique de chargement de la Séance ---
        private void ChargerDetailsSeance()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    // Requête SQL: Liste explicite des colonnes
                    string sql = @"
                        SELECT 
                            T.Id, T.Titre, T.DateSeance, T.HeureDebut, T.HeureFin, T.Lieu, T.Theme, 
                            T.EquipeId, T.EntraineurId, T.NotesSeance, T.EvaluationPerformance, 
                            E.NomEquipe, 
                            TR.Prenom + ' ' + TR.Nom AS NomEntraineur
                        FROM Training T
                        INNER JOIN Equipes E ON T.EquipeId = E.Id
                        INNER JOIN Entraineurs TR ON T.EntraineurId = TR.Id
                        WHERE T.Id = @Id";

                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@Id", TrainingInfo.Id);

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                // Lecture des colonnes
                                TrainingInfo.Titre = reader.GetString(1);
                                TrainingInfo.DateSeance = reader.GetDateTime(2);
                                TrainingInfo.HeureDebut = reader.GetTimeSpan(3).ToString(@"hh\:mm");
                                TrainingInfo.HeureFin = reader.GetTimeSpan(4).ToString(@"hh\:mm");
                                TrainingInfo.Lieu = reader.IsDBNull(5) ? "N/A" : reader.GetString(5);
                                TrainingInfo.Theme = reader.IsDBNull(6) ? "Non spécifié" : reader.GetString(6);
                                TrainingInfo.EquipeId = reader.GetInt32(7);
                                TrainingInfo.EntraineurId = reader.GetInt32(8);
                                TrainingInfo.NotesSeance = reader.IsDBNull(9) ? "" : reader.GetString(9);

                                // EvaluationPerformance est un INT
                                TrainingInfo.EvaluationPerformance = reader.IsDBNull(10) ? 0 : reader.GetInt32(10);

                                TrainingInfo.NomEquipe = reader.GetString(11);
                                TrainingInfo.NomEntraineur = reader.GetString(12);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                errorMessage = "Erreur de chargement des détails de la séance : " + ex.Message;
            }
        }

        // --- Logique de chargement des Joueurs et Présences ---
        private void ChargerListeJoueursAvecPresence()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    string sql = @"
                        SELECT 
                            J.Id, J.Prenom + ' ' + J.Nom AS NomComplet, J.EquipeId, P.Statut
                        FROM Joueurs J
                        LEFT JOIN Presence P ON J.Id = P.JoueurId AND P.TrainingId = @TrainingId
                        WHERE J.EquipeId = @EquipeId
                        ORDER BY J.Nom";

                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@TrainingId", TrainingInfo.Id);
                        command.Parameters.AddWithValue("@EquipeId", TrainingInfo.EquipeId);

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                ListeJoueurs.Add(new JoueurPresence
                                {
                                    Id = reader.GetInt32(0),
                                    NomComplet = reader.GetString(1),
                                    EquipeId = reader.GetInt32(2),
                                    StatutPresence = reader.IsDBNull(3) ? "Présent" : reader.GetString(3)
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                errorMessage += " Erreur lors du chargement des joueurs et des présences : " + ex.Message;
            }
        }

        // --- Logique de sauvegarde (OnPostSauvegarder) ---
        public IActionResult OnPostSauvegarder()
        {
            if (TrainingInfo.Id == 0)
            {
                errorMessage = "ID de séance manquant.";
                return RedirectToPage("/Training/Index");
            }

            // Recharge les détails pour s'assurer que l'EquipeId est disponible pour les jointures/redirections futures
            // ChargerDetailsSeance(); // Peut être commenté si l'on est certain de ne pas en avoir besoin ici

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    // 1. Mettre à jour les notes et l'évaluation de la séance
                    string sqlUpdateTraining = @"
                        UPDATE Training
                        SET NotesSeance = @NotesSeance, EvaluationPerformance = @EvaluationPerformance
                        WHERE Id = @Id";

                    using (SqlCommand command = new SqlCommand(sqlUpdateTraining, connection))
                    {
                        // **CORRECTION CLÉ:** Utiliser string.IsNullOrEmpty() pour gérer les champs de texte vides 
                        // qui doivent être enregistrés comme NULL en base de données.
                        command.Parameters.AddWithValue("@NotesSeance",
                            string.IsNullOrEmpty(TrainingInfo.NotesSeance) ? (object)DBNull.Value : TrainingInfo.NotesSeance);

                        command.Parameters.AddWithValue("@EvaluationPerformance", TrainingInfo.EvaluationPerformance);
                        command.Parameters.AddWithValue("@Id", TrainingInfo.Id);

                        command.ExecuteNonQuery();
                    }

                    // 2. Mettre à jour les présences
                    // Supprimer les anciennes présences pour cette séance
                    string sqlDeletePresence = "DELETE FROM Presence WHERE TrainingId = @TrainingId";
                    using (SqlCommand command = new SqlCommand(sqlDeletePresence, connection))
                    {
                        command.Parameters.AddWithValue("@TrainingId", TrainingInfo.Id);
                        command.ExecuteNonQuery();
                    }

                    // Insérer les nouvelles (uniquement si le statut est Absent ou Blessé)
                    string sqlInsertPresence = "INSERT INTO Presence (TrainingId, JoueurId, Statut) VALUES (@TrainingId, @JoueurId, @Statut)";

                    foreach (var joueur in ListeJoueurs)
                    {
                        if (joueur.StatutPresence != "Présent")
                        {
                            using (SqlCommand command = new SqlCommand(sqlInsertPresence, connection))
                            {
                                command.Parameters.AddWithValue("@TrainingId", TrainingInfo.Id);
                                command.Parameters.AddWithValue("@JoueurId", joueur.Id);
                                command.Parameters.AddWithValue("@Statut", joueur.StatutPresence);
                                command.ExecuteNonQuery();
                            }
                        }
                    }
                }
                successMessage = "Détails de la séance et présences mis à jour avec succès!";
            }
            catch (Exception ex)
            {
                errorMessage = "Erreur de sauvegarde : " + ex.Message;
            }

            // Recharger la page après la sauvegarde
            return RedirectToPage(new { id = TrainingInfo.Id });
        }
    }
}