// Fichier : Pages/Equipes/Delete.cshtml.cs
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Data.SqlClient;
using System;

namespace GestionClub.Pages.Equipes
{
    // Note: Utilise les mêmes conventions que Joueurs/Entraineurs (Id, Nom)
    public class DeleteModel : PageModel
    {
        [BindProperty]
        public int EquipeId { get; set; }
        public string NomEquipe { get; set; } = ""; // Pour afficher le nom à confirmer

        public string errorMessage = "";

        private readonly string connectionString = "Data Source=localhost\\SQLEXPRESS;Initial Catalog=GestionClub;Integrated Security=True;Encrypt=False";

        // ==========================================================
        // 1. OnGet : Chargement du nom de l'équipe (Confirmation)
        // ==========================================================
        public IActionResult OnGet(int id)
        {
            if (id <= 0)
            {
                errorMessage = "ID de l'équipe invalide.";
                return RedirectToPage("/Equipes/Index");
            }

            EquipeId = id;

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    // Récupérer le nom de l'équipe à confirmer
                    string sql = "SELECT NomEquipe FROM Equipes WHERE Id=@id";
                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@id", id);
                        object result = command.ExecuteScalar(); // Exécute la requête et récupère la première valeur

                        if (result != null)
                        {
                            NomEquipe = result.ToString();
                        }
                        else
                        {
                            errorMessage = "Équipe non trouvée.";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                errorMessage = "Erreur lors du chargement des données de l'équipe : " + ex.Message;
                Console.WriteLine(errorMessage);
            }

            return Page(); // Affiche la page de confirmation (Delete.cshtml)
        }

        // ==========================================================
        // 2. OnPost : Exécution de la suppression (Après confirmation)
        // ==========================================================
        public IActionResult OnPost()
        {
            if (EquipeId <= 0)
            {
                errorMessage = "ID de l'équipe invalide pour la suppression.";
                return Page();
            }

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string sql = "DELETE FROM Equipes WHERE Id=@id";
                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@id", EquipeId);
                        command.ExecuteNonQuery(); // La suppression en cascade s'occupe des joueurs
                    }
                }
            }
            catch (Exception ex)
            {
                errorMessage = "Erreur SQL lors de la suppression de l'équipe : " + ex.Message;
                return Page();
            }

            // Rediriger vers la liste après suppression réussie
            return RedirectToPage("/Equipes/Index");
        }
    }
}