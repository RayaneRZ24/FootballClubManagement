// Fichier : Pages/Entraineurs/Create.cshtml.cs
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Data.SqlClient;
using System;
// Note: EntraineurInfo est défini dans Index.cshtml.cs

namespace GestionClub.Pages.Entraineurs
{
    public class CreateModel : PageModel
    {
        [BindProperty]
        public EntraineurInfo EntraineurInfo { get; set; } = new EntraineurInfo();

        public string errorMessage = "";
        public string successMessage = "";

        // Nouvelle chaîne de connexion
        private readonly string connectionString = "Data Source=localhost\\SQLEXPRESS;Initial Catalog=GestionClub;Integrated Security=True;Encrypt=False";

        public void OnGet() { }

        public void OnPost()
        {
            if (string.IsNullOrEmpty(EntraineurInfo.Nom) || string.IsNullOrEmpty(EntraineurInfo.Prenom))
            {
                errorMessage = "Le Nom et le Prénom sont obligatoires.";
                return;
            }

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string sql = @"INSERT INTO Entraineurs (Nom, Prenom, Email, Telephone, DateEmbauche) 
                                   VALUES (@Nom, @Prenom, @Email, @Telephone, @DateEmbauche)";

                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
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

                successMessage = "Entraîneur ajouté avec succès !";
                EntraineurInfo = new EntraineurInfo();
            }
            catch (Exception ex)
            {
                errorMessage = "Erreur SQL lors de l'ajout de l'entraîneur: " + ex.Message;
            }
        }
    }
}