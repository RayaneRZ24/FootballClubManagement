// Fichier : Pages/Joueurs/Edit.cshtml.cs
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Data.SqlClient;
using System.Collections.Generic;
using System;

namespace GestionClub.Pages.Joueurs
{
    // Le modèle JoueurInfo est utilisé ici (défini dans Index.cshtml.cs)

    public class EditModel : PageModel
    {
        [BindProperty]
        public JoueurInfo JoueurInfo { get; set; } = new JoueurInfo();

        public List<SelectListItem> EquipesOptions { get; set; } = new List<SelectListItem>();

        public string errorMessage = "";
        public string successMessage = "";

        private readonly string connectionString = "Data Source=localhost\\SQLEXPRESS;Initial Catalog=GestionClub;Integrated Security=True;Encrypt=False";

        // ==========================================================
        // 1. OnGet : Chargement des données (appelé à l'ouverture de la page)
        // ==========================================================
        public void OnGet()
        {
            // Récupérer l'ID du joueur depuis l'URL
            string idParam = Request.Query["id"];
            if (string.IsNullOrEmpty(idParam))
            {
                errorMessage = "ID du joueur manquant ou non valide.";
                return;
            }

            int id = 0;
            if (!int.TryParse(idParam, out id))
            {
                errorMessage = "ID du joueur non valide.";
                return;
            }

            // Charger les options d'équipe pour le menu déroulant
            LoadEquipes();

            // Charger les informations actuelles du joueur
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string sql = "SELECT Id, Nom, Prenom, DateNaissance, NumeroMaillot, EquipeId FROM Joueurs WHERE Id=@id";

                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@id", id);

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                JoueurInfo.Id = reader.GetInt32(0);
                                JoueurInfo.Nom = reader.GetString(1);
                                JoueurInfo.Prenom = reader.GetString(2);

                                // Gérer les valeurs NULL pour DateNaissance
                                if (!reader.IsDBNull(3))
                                {
                                    // Utiliser le format YYYY-MM-DD pour que l'input type="date" fonctionne correctement
                                    JoueurInfo.DateNaissance = reader.GetDateTime(3).ToString("yyyy-MM-dd");
                                }

                                // Gérer les valeurs NULL pour NumeroMaillot
                                if (!reader.IsDBNull(4))
                                {
                                    JoueurInfo.NumeroMaillot = reader.GetInt32(4);
                                }

                                JoueurInfo.EquipeId = reader.GetInt32(5);
                            }
                            else
                            {
                                errorMessage = "Aucun joueur trouvé avec cet ID.";
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                errorMessage = "Erreur SQL lors du chargement des données du joueur: " + ex.Message;
                Console.WriteLine(errorMessage);
            }
        }

        // ==========================================================
        // 2. OnPost : Mise à jour des données (appelé lors de la soumission du formulaire)
        // ==========================================================
        public void OnPost()
        {
            // 1. Vérification de base
            if (string.IsNullOrEmpty(JoueurInfo.Nom) || string.IsNullOrEmpty(JoueurInfo.Prenom) || JoueurInfo.EquipeId == 0)
            {
                errorMessage = "Le Nom, le Prénom et l'Équipe sont obligatoires.";
                LoadEquipes();
                return;
            }

            // 2. Mise à jour dans la base de données
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string sql = @"UPDATE Joueurs 
                                   SET Nom=@Nom, Prenom=@Prenom, DateNaissance=@DateNaissance, 
                                       NumeroMaillot=@NumeroMaillot, EquipeId=@EquipeId 
                                   WHERE Id=@Id";

                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@Id", JoueurInfo.Id);
                        command.Parameters.AddWithValue("@Nom", JoueurInfo.Nom);
                        command.Parameters.AddWithValue("@Prenom", JoueurInfo.Prenom);

                        // Gérer les valeurs NULL pour DateNaissance
                        if (string.IsNullOrEmpty(JoueurInfo.DateNaissance))
                            command.Parameters.AddWithValue("@DateNaissance", DBNull.Value);
                        else
                            command.Parameters.AddWithValue("@DateNaissance", DateTime.Parse(JoueurInfo.DateNaissance));

                        // Gérer les valeurs NULL pour NumeroMaillot
                        if (JoueurInfo.NumeroMaillot.HasValue)
                            command.Parameters.AddWithValue("@NumeroMaillot", JoueurInfo.NumeroMaillot.Value);
                        else
                            command.Parameters.AddWithValue("@NumeroMaillot", DBNull.Value);

                        command.Parameters.AddWithValue("@EquipeId", JoueurInfo.EquipeId);

                        command.ExecuteNonQuery();
                    }
                }

                successMessage = "Joueur mis à jour avec succès !";
            }
            catch (Exception ex)
            {
                errorMessage = "Erreur SQL lors de la mise à jour du joueur: " + ex.Message;
                LoadEquipes();
                return;
            }

            // Redirection vers la liste après succès pour voir le résultat
            Response.Redirect("/Joueurs/Index");
        }

        // Fonction utilitaire pour charger les équipes (réutilisée de Create.cshtml.cs)
        private void LoadEquipes()
        {
            EquipesOptions.Clear();
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string sqlEquipes = "SELECT Id, NomEquipe FROM Equipes ORDER BY NomEquipe";
                    using (SqlCommand command = new SqlCommand(sqlEquipes, connection))
                    {
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                EquipesOptions.Add(new SelectListItem
                                {
                                    Value = reader["Id"].ToString(),
                                    Text = reader["NomEquipe"].ToString()
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                errorMessage = "Erreur lors du chargement des équipes: " + ex.Message;
            }
        }
    }
}