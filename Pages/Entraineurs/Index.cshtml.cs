// Fichier : Pages/Entraineurs/Index.cshtml.cs
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Data.SqlClient;
using System.Collections.Generic;
using System;

namespace GestionClub.Pages.Entraineurs
{
    // ==========================================================
    // 1. MODÈLE DE DONNÉES (MODIFIÉ)
    // ==========================================================
    public class EntraineurInfo
    {
        public int Id { get; set; }
        public string Nom { get; set; } = "";
        public string Prenom { get; set; } = "";
        public string Email { get; set; } = "";
        public string Telephone { get; set; } = "";
        public string DateEmbauche { get; set; } = ""; // Pour l'affichage

        // NOUVEAU : Propriétés pour l'équipe entraînée
        public string NomEquipePrincipale { get; set; } = "Non Assigné";
        public int? EquipePrincipaleId { get; set; }
    }

    // ==========================================================
    // 2. MODÈLE DE PAGE (Lecture)
    // ==========================================================
    public class IndexModel : PageModel
    {
        public List<EntraineurInfo> ListeEntraineurs { get; set; } = new List<EntraineurInfo>();
        public string errorMessage = "";

        private readonly string connectionString = "Data Source=localhost\\SQLEXPRESS;Initial Catalog=GestionClub;Integrated Security=True;Encrypt=False";

        public void OnGet()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    // REQUÊTE SQL CORRIGÉE : Jointure basée sur T.EntraineurId = E.Id
                    // pour trouver l'équipe dont cet Entraîneur est l'EntraineurPrincipal.
                    string sql = @"
                        SELECT 
                            E.Id, E.Nom, E.Prenom, E.Email, E.Telephone, E.DateEmbauche,
                            T.NomEquipe AS NomEquipe, T.Id AS EquipeId
                        FROM Entraineurs AS E
                        LEFT JOIN Equipes AS T ON T.EntraineurId = E.Id -- CHANGEMENT CLÉ ICI
                        ORDER BY E.Nom";

                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                EntraineurInfo entraineur = new EntraineurInfo();
                                entraineur.Id = reader.GetInt32(0);
                                entraineur.Nom = reader.GetString(1);
                                entraineur.Prenom = reader.GetString(2);

                                // Champs Entraineur
                                entraineur.Email = reader.IsDBNull(3) ? "" : reader.GetString(3);
                                entraineur.Telephone = reader.IsDBNull(4) ? "" : reader.GetString(4);

                                if (!reader.IsDBNull(5))
                                {
                                    entraineur.DateEmbauche = reader.GetDateTime(5).ToString("yyyy-MM-dd");
                                }

                                // CHARGEMENT DE L'ÉQUIPE (Index 6 et 7)
                                if (!reader.IsDBNull(6)) // Le 6ème index correspond à T.NomEquipe
                                {
                                    entraineur.NomEquipePrincipale = reader.GetString(6);
                                    // Le 7ème index correspond à T.Id (ID de l'équipe)
                                    entraineur.EquipePrincipaleId = reader.GetInt32(7);
                                }
                                else
                                {
                                    entraineur.NomEquipePrincipale = "Non Assigné";
                                    entraineur.EquipePrincipaleId = null;
                                }

                                ListeEntraineurs.Add(entraineur);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                errorMessage = "Erreur SQL lors du chargement des entraîneurs : " + ex.Message;
                Console.WriteLine(errorMessage);
            }
        }
    }
}