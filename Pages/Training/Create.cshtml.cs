using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Data.SqlClient;
using System;
using System.Collections.Generic;

// --- CORRECTION CLÉ : Importe le namespace de vos modèles centralisés ---
using GestionClub.Pages.Equipes;

namespace GestionClub.Pages.Training
{
    public class CreateModel : PageModel
    {
        [BindProperty]
        // Utilise la classe TrainingInfo définie dans Pages/Equipes/EquipesModels.cs
        public TrainingInfo TrainingInfo { get; set; } = new TrainingInfo();

        public string errorMessage = "";
        public string successMessage = "";

        private readonly string connectionString = "Data Source=localhost\\SQLEXPRESS;Initial Catalog=GestionClub;Integrated Security=True;Encrypt=False";

        // --- Méthode d'aide pour charger les listes déroulantes (Équipes et Entraîneurs) ---
        private void ChargerListes()
        {
            TrainingInfo.ListeEquipes = new List<EquipeOption>();
            TrainingInfo.ListeEntraineurs = new List<EntraineurOption>();

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    // 1. Charger les Équipes
                    string sqlEquipes = "SELECT Id, NomEquipe FROM Equipes ORDER BY NomEquipe";
                    using (SqlCommand command = new SqlCommand(sqlEquipes, connection))
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            TrainingInfo.ListeEquipes.Add(new EquipeOption
                            {
                                Id = reader.GetInt32(0),
                                NomEquipe = reader.GetString(1)
                            });
                        }
                    }

                    // 2. Charger les Entraîneurs (Doit utiliser une nouvelle commande si le DataReader précédent n'est pas fermé)
                    connection.Close();
                    connection.Open();

                    string sqlEntraineurs = "SELECT Id, Prenom, Nom FROM Entraineurs ORDER BY Nom";
                    using (SqlCommand command = new SqlCommand(sqlEntraineurs, connection))
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            TrainingInfo.ListeEntraineurs.Add(new EntraineurOption
                            {
                                Id = reader.GetInt32(0),
                                NomComplet = $"{reader.GetString(1)} {reader.GetString(2)}"
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                errorMessage = "Erreur de chargement des listes : " + ex.Message;
            }
        }

        // --- Méthode GET (Affichage du formulaire) ---
        public void OnGet()
        {
            ChargerListes();
        }

        // --- Méthode POST (Soumission du formulaire) ---
        public void OnPost()
        {
            // 1. Validation de base
            if (TrainingInfo.Titre == null || TrainingInfo.Titre.Length == 0 || TrainingInfo.EquipeId == 0 || TrainingInfo.EntraineurId == 0)
            {
                errorMessage = "Le titre, l'équipe et l'entraîneur sont requis.";
                ChargerListes();
                return;
            }

            // Recharger les listes en cas d'erreur de soumission
            ChargerListes();

            try
            {
                // Conversion des heures string en TimeSpan pour SQL Time
                // Gère le cas où l'utilisateur ne rentre pas le format "hh:mm:ss" complet, mais uniquement "hh:mm"
                TimeSpan heureDebut = TimeSpan.Parse(TrainingInfo.HeureDebut + ":00");
                TimeSpan heureFin = TimeSpan.Parse(TrainingInfo.HeureFin + ":00");

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    string sql = @"
                        INSERT INTO Training 
                        (Titre, DateSeance, HeureDebut, HeureFin, Lieu, Theme, NotesSeance, EquipeId, EntraineurId) 
                        VALUES 
                        (@Titre, @DateSeance, @HeureDebut, @HeureFin, @Lieu, @Theme, @NotesSeance, @EquipeId, @EntraineurId)";

                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@Titre", TrainingInfo.Titre);
                        command.Parameters.AddWithValue("@DateSeance", TrainingInfo.DateSeance);
                        command.Parameters.AddWithValue("@HeureDebut", heureDebut);
                        command.Parameters.AddWithValue("@HeureFin", heureFin);
                        command.Parameters.AddWithValue("@Lieu", TrainingInfo.Lieu ?? (object)DBNull.Value);
                        command.Parameters.AddWithValue("@Theme", TrainingInfo.Theme ?? (object)DBNull.Value);
                        command.Parameters.AddWithValue("@NotesSeance", TrainingInfo.NotesSeance ?? (object)DBNull.Value);
                        command.Parameters.AddWithValue("@EquipeId", TrainingInfo.EquipeId);
                        command.Parameters.AddWithValue("@EntraineurId", TrainingInfo.EntraineurId);

                        command.ExecuteNonQuery();
                    }
                }

                successMessage = "Nouvelle séance planifiée avec succès !";
                // Redirection vers la page d'index qui sera créée après
                Response.Redirect("/Training/Index");
                return;
            }
            catch (FormatException)
            {
                errorMessage = "Format d'heure invalide. Assurez-vous d'utiliser le sélecteur d'heure.";
            }
            catch (Exception ex)
            {
                errorMessage = "Erreur SQL lors de la planification de la séance : " + ex.Message;
            }
        }
    }
}