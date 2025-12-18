using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Data.SqlClient;
using System.Collections.Generic;
using System;
using GestionClub.Pages.Equipes; // Importe les modèles TrainingInfo, EquipeOption, EntraineurOption

namespace GestionClub.Pages.Training
{
    public class IndexModel : PageModel
    {
        public List<TrainingInfo> ListeEntrainements { get; set; } = new List<TrainingInfo>();
        public string ErrorMessage = "";

        private readonly string connectionString = "Data Source=localhost\\SQLEXPRESS;Initial Catalog=GestionClub;Integrated Security=True;Encrypt=False";

        public void OnGet()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    // Requête SQL avec JOINTURES pour récupérer les noms des entités liées
                    string sql = @"
                        SELECT 
                            T.Id, T.Titre, T.DateSeance, T.HeureDebut, T.HeureFin, T.Lieu, T.Theme, T.EquipeId, T.EntraineurId,
                            E.NomEquipe, 
                            TR.Prenom + ' ' + TR.Nom AS NomEntraineur
                        FROM Training T
                        INNER JOIN Equipes E ON T.EquipeId = E.Id
                        INNER JOIN Entraineurs TR ON T.EntraineurId = TR.Id
                        ORDER BY T.DateSeance DESC"; // Trié par date récente

                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                TrainingInfo entrainement = new TrainingInfo
                                {
                                    Id = reader.GetInt32(0),
                                    Titre = reader.GetString(1),
                                    DateSeance = reader.GetDateTime(2),
                                    HeureDebut = reader.GetTimeSpan(3).ToString(@"hh\:mm"), // Formate l'heure
                                    HeureFin = reader.GetTimeSpan(4).ToString(@"hh\:mm"),
                                    Lieu = reader.IsDBNull(5) ? "N/A" : reader.GetString(5),
                                    Theme = reader.IsDBNull(6) ? "Non spécifié" : reader.GetString(6),
                                    EquipeId = reader.GetInt32(7),
                                    EntraineurId = reader.GetInt32(8),
                                    NomEquipe = reader.GetString(9),
                                    NomEntraineur = reader.GetString(10)
                                };

                                ListeEntrainements.Add(entrainement);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = "Erreur lors du chargement des séances d'entraînement : " + ex.Message;
            }
        }
    }
}