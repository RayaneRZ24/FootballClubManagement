// Fichier : Pages/Entraineurs/Edit.cshtml.cs
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Data.SqlClient;
using System;

namespace GestionClub.Pages.Entraineurs
{
    public class EditModel : PageModel
    {
        [BindProperty]
        public EntraineurInfo EntraineurInfo { get; set; } = new EntraineurInfo();

        public string errorMessage = "";
        public string successMessage = "";

        // Nouvelle chaîne de connexion
        private readonly string connectionString = "Data Source=localhost\\SQLEXPRESS;Initial Catalog=GestionClub;Integrated Security=True;Encrypt=False";

        // ==========================================================
        // 1. OnGet : Chargement des données
        // ==========================================================
        public void OnGet()
        {
            string idParam = Request.Query["id"];
            if (string.IsNullOrEmpty(idParam)) { errorMessage = "ID manquant."; return; }

            int id = int.Parse(idParam);

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string sql = "SELECT Id, Nom, Prenom, Email, Telephone, DateEmbauche FROM Entraineurs WHERE Id=@id";

                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@id", id);

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                EntraineurInfo.Id = reader.GetInt32(0);
                                EntraineurInfo.Nom = reader.GetString(1);
                                EntraineurInfo.Prenom = reader.GetString(2);

                                EntraineurInfo.Email = reader.IsDBNull(3) ? "" : reader.GetString(3);
                                EntraineurInfo.Telephone = reader.IsDBNull(4) ? "" : reader.GetString(4);

                                if (!reader.IsDBNull(5))
                                {
                                    EntraineurInfo.DateEmbauche = reader.GetDateTime(5).ToString("yyyy-MM-dd");
                                }
                            }
                            else
                            {
                                errorMessage = "Aucun entraîneur trouvé avec cet ID.";
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                errorMessage = "Erreur SQL lors du chargement des données : " + ex.Message;
            }
        }

        // ==========================================================
        // 2. OnPost : Mise à jour des données
        // ==========================================================
        public IActionResult OnPost()
        {
            if (string.IsNullOrEmpty(EntraineurInfo.Nom) || string.IsNullOrEmpty(EntraineurInfo.Prenom))
            {
                errorMessage = "Le Nom et le Prénom sont obligatoires.";
                return Page();
            }

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string sql = @"UPDATE Entraineurs 
                                   SET Nom=@Nom, Prenom=@Prenom, Email=@Email, Telephone=@Telephone, DateEmbauche=@DateEmbauche 
                                   WHERE Id=@Id";

                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@Id", EntraineurInfo.Id);
                        command.Parameters.AddWithValue("@Nom", EntraineurInfo.Nom);
                        command.Parameters.AddWithValue("@Prenom", EntraineurInfo.Prenom);

                        command.Parameters.AddWithValue("@Email", string.IsNullOrEmpty(EntraineurInfo.Email) ? DBNull.Value : EntraineurInfo.Email);
                        command.Parameters.AddWithValue("@Telephone", string.IsNullOrEmpty(EntraineurInfo.Telephone) ? DBNull.Value : EntraineurInfo.Telephone);

                        if (string.IsNullOrEmpty(EntraineurInfo.DateEmbauche))
                            command.Parameters.AddWithValue("@DateEmbauche", DBNull.Value);
                        else
                            command.Parameters.AddWithValue("@DateEmbauche", DateTime.Parse(EntraineurInfo.DateEmbauche));

                        command.ExecuteNonQuery();
                    }
                }

                successMessage = "Entraîneur mis à jour avec succès !";
            }
            catch (Exception ex)
            {
                errorMessage = "Erreur SQL lors de la mise à jour de l'entraîneur: " + ex.Message;
                return Page();
            }

            return RedirectToPage("/Entraineurs/Index");
        }
    }
}