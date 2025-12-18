// Fichier : Pages/Entraineurs/Delete.cshtml.cs
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Data.SqlClient;
using System;

namespace GestionClub.Pages.Entraineurs
{
    public class DeleteModel : PageModel
    {
        [BindProperty]
        public int EntraineurId { get; set; }
        public string NomPrenom { get; set; } = "";

        public string errorMessage = "";

        // Nouvelle chaîne de connexion
        private readonly string connectionString = "Data Source=localhost\\SQLEXPRESS;Initial Catalog=GestionClub;Integrated Security=True;Encrypt=False";

        // ==========================================================
        // 1. OnGet : Chargement du nom pour confirmation
        // ==========================================================
        public IActionResult OnGet(int id)
        {
            if (id <= 0) return RedirectToPage("/Entraineurs/Index");

            EntraineurId = id;

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string sql = "SELECT Nom, Prenom FROM Entraineurs WHERE Id=@id";
                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@id", id);
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                NomPrenom = reader.GetString(1) + " " + reader.GetString(0);
                            }
                            else
                            {
                                errorMessage = "Entraîneur non trouvé.";
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                errorMessage = "Erreur lors du chargement des données : " + ex.Message;
            }

            return Page();
        }

        // ==========================================================
        // 2. OnPost : Exécution de la suppression
        // ==========================================================
        public IActionResult OnPost()
        {
            if (EntraineurId <= 0)
            {
                errorMessage = "ID de l'entraîneur invalide pour la suppression.";
                return Page();
            }

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string sql = "DELETE FROM Entraineurs WHERE Id=@id";
                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@id", EntraineurId);
                        command.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                errorMessage = "Erreur SQL lors de la suppression de l'entraîneur : " + ex.Message;
                return Page();
            }

            return RedirectToPage("/Entraineurs/Index");
        }
    }
}