// Fichier : Pages/Joueurs/Delete.cshtml.cs
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Data.SqlClient;
using System;

namespace GestionClub.Pages.Joueurs
{
    public class DeleteModel : PageModel
    {
        [BindProperty]
        public int JoueurId { get; set; }
        public string NomPrenom { get; set; } = "";

        public string errorMessage = "";

        private readonly string connectionString = "Data Source=localhost\\SQLEXPRESS;Initial Catalog=GestionClub;Integrated Security=True;Encrypt=False";

        // ==========================================================
        // 1. OnGet : Chargement du nom pour confirmation (pas de formulaire de suppression direct)
        // ==========================================================
        public IActionResult OnGet(int id)
        {
            if (id <= 0)
            {
                return RedirectToPage("/Joueurs/Index");
            }

            JoueurId = id;

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string sql = "SELECT Nom, Prenom FROM Joueurs WHERE Id=@id";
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
                                errorMessage = "Joueur non trouvé.";
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                errorMessage = "Erreur lors du chargement des données : " + ex.Message;
                Console.WriteLine(errorMessage);
            }

            return Page();
        }

        // ==========================================================
        // 2. OnPost : Exécution de la suppression
        // ==========================================================
        public IActionResult OnPost()
        {
            if (JoueurId <= 0)
            {
                errorMessage = "ID de joueur invalide pour la suppression.";
                return Page();
            }

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string sql = "DELETE FROM Joueurs WHERE Id=@id";
                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@id", JoueurId);
                        command.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                errorMessage = "Erreur SQL lors de la suppression du joueur : " + ex.Message;
                Console.WriteLine(errorMessage);
                return Page();
            }

            // Redirection vers la liste après suppression réussie
            return RedirectToPage("/Joueurs/Index");
        }
    }
}