// Fichier : Pages/Joueurs/Create.cshtml.cs (UTILISE JoueurInfo, NE LE DÉFINIT PAS)
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Data.SqlClient;
using System.Collections.Generic;
using System;

namespace GestionClub.Pages.Joueurs
{
    // ATTENTION : JoueurInfo N'EST PAS DÉFINI DANS CE FICHIER.
    // Il est accessible car il est dans le même namespace que IndexModel.

    public class CreateModel : PageModel
    {
        [BindProperty]
        public JoueurInfo JoueurInfo { get; set; } = new JoueurInfo();

        public List<SelectListItem> EquipesOptions { get; set; } = new List<SelectListItem>();

        public string errorMessage = "";
        public string successMessage = "";

        private readonly string connectionString = "Data Source=localhost\\SQLEXPRESS;Initial Catalog=GestionClub;Integrated Security=True;Encrypt=False";

        // Méthode appelée lors du chargement de la page (GET)
        public void OnGet()
        {
            LoadEquipes();
        }

        // Méthode appelée lors de l'envoi du formulaire (POST)
        public void OnPost()
        {
            if (string.IsNullOrEmpty(JoueurInfo.Nom) || string.IsNullOrEmpty(JoueurInfo.Prenom) || JoueurInfo.EquipeId == 0)
            {
                errorMessage = "Le Nom, le Prénom et l'Équipe sont obligatoires.";
                LoadEquipes();
                return;
            }

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string sql = @"INSERT INTO Joueurs (Nom, Prenom, DateNaissance, NumeroMaillot, EquipeId) 
                                   VALUES (@Nom, @Prenom, @DateNaissance, @NumeroMaillot, @EquipeId)";

                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@Nom", JoueurInfo.Nom);
                        command.Parameters.AddWithValue("@Prenom", JoueurInfo.Prenom);

                        if (string.IsNullOrEmpty(JoueurInfo.DateNaissance))
                            command.Parameters.AddWithValue("@DateNaissance", DBNull.Value);
                        else
                            command.Parameters.AddWithValue("@DateNaissance", DateTime.Parse(JoueurInfo.DateNaissance));

                        if (JoueurInfo.NumeroMaillot.HasValue)
                            command.Parameters.AddWithValue("@NumeroMaillot", JoueurInfo.NumeroMaillot.Value);
                        else
                            command.Parameters.AddWithValue("@NumeroMaillot", DBNull.Value);

                        command.Parameters.AddWithValue("@EquipeId", JoueurInfo.EquipeId);

                        command.ExecuteNonQuery();
                    }
                }

                successMessage = "Joueur ajouté avec succès !";
                JoueurInfo = new JoueurInfo();
                LoadEquipes();
            }
            catch (Exception ex)
            {
                errorMessage = "Erreur SQL lors de l'ajout du joueur: " + ex.Message;
                LoadEquipes();
            }
        }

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