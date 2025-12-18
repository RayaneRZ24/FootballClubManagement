using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Data.SqlClient;
using System.Collections.Generic;
using System;
using GestionClub.Pages.Equipes; // Assurez-vous que le modèle est importé

namespace GestionClub.Pages.Equipes
{
    public class IndexModel : PageModel
    {
        public List<EquipeInfo> ListeEquipes { get; set; } = new List<EquipeInfo>();
        public string errorMessage = "";

        private readonly string connectionString = "Data Source=localhost\\SQLEXPRESS;Initial Catalog=GestionClub;Integrated Security=True;Encrypt=False";

        public void OnGet()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    string sql = @"
                        SELECT 
                            E.Id, 
                            E.NomEquipe, 
                            E.CategorieAge,   
                            E.EntraineurId, 
                            -- Lecture du nom et prénom séparément pour un nettoyage forcé en C#
                            T.Prenom AS EntraineurPrenom,  
                            T.Nom AS EntraineurNom         
                        FROM Equipes AS E
                        LEFT JOIN Entraineurs AS T ON E.EntraineurId = T.Id
                        ORDER BY E.NomEquipe";

                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                EquipeInfo equipe = new EquipeInfo();
                                equipe.Id = reader.GetInt32(0);
                                equipe.NomEquipe = reader.GetString(1);

                                // Lecture de la Catégorie d'Âge
                                int categorieAgeIndex = reader.GetOrdinal("CategorieAge");
                                equipe.CategorieAge = reader.IsDBNull(categorieAgeIndex) ? "N/A" : reader.GetString(categorieAgeIndex);

                                // Lecture de l'EntraineurId
                                int entraineurIdIndex = reader.GetOrdinal("EntraineurId");
                                equipe.EntraineurId = reader.IsDBNull(entraineurIdIndex) ? 0 : reader.GetInt32(entraineurIdIndex);

                                // --- NOUVELLE LOGIQUE DE NETTOYAGE ET CONCATÉNATION EN C# ---
                                int prenomIndex = reader.GetOrdinal("EntraineurPrenom");
                                int nomIndex = reader.GetOrdinal("EntraineurNom");

                                // Lecture et nettoyage (trim) des valeurs
                                string prenom = reader.IsDBNull(prenomIndex) ? "" : reader.GetString(prenomIndex).Trim();
                                string nom = reader.IsDBNull(nomIndex) ? "" : reader.GetString(nomIndex).Trim();

                                // Concaténation et vérification si un nom ou un prénom existe
                                if (!string.IsNullOrEmpty(prenom) || !string.IsNullOrEmpty(nom))
                                {
                                    equipe.EntraineurPrincipal = $"{prenom} {nom}".Trim();
                                }
                                else
                                {
                                    equipe.EntraineurPrincipal = "Non Assigné";
                                }
                                // -----------------------------------------------------------

                                ListeEquipes.Add(equipe);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                errorMessage = "Erreur SQL lors du chargement des équipes : " + ex.Message;
                Console.WriteLine(errorMessage);
            }
        }
    }
}