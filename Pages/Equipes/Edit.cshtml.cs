using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Data.SqlClient;
using System.Collections.Generic;
using System;
// Assurez-vous d'avoir le using nécessaire pour accéder à EquipeInfo et EntraineurOption
using GestionClub.Pages.Equipes;

namespace GestionClub.Pages.Equipes
{
    public class EditModel : PageModel
    {
        [BindProperty]
        public EquipeInfo EquipeInfo { get; set; } = new EquipeInfo();
        public List<EntraineurOption> Entraineurs { get; set; } = new List<EntraineurOption>();

        public string errorMessage = "";
        public string successMessage = "";

        private readonly string connectionString = "Data Source=localhost\\SQLEXPRESS;Initial Catalog=GestionClub;Integrated Security=True;Encrypt=False";

        // --- Méthode GET : Chargement des données de l'équipe à modifier ---
        public void OnGet()
        {
            // ... (Le code de la méthode OnGet() commence ici)

            string idParam = Request.Query["id"];
            if (string.IsNullOrEmpty(idParam))
            {
                errorMessage = "ID de l'équipe manquant.";
                return;
            }

            int id = int.Parse(idParam);

            // 1. Charger la liste des entraîneurs pour le dropdown
            ChargerEntraineurs();

            // 2. Charger les détails de l'équipe
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    // Dans Pages/Equipes/Edit.cshtml.cs, méthode OnGet()

                    string sql = @"
    SELECT 
        Id, 
        NomEquipe, 
        CategorieAge, 
        -- CORRECTION CLÉ : Assurez-vous d'utiliser DateCreation, et NON AnneeCreation
        DateCreation, 
        NbJoueursMax, 
        EntraineurId 
    FROM Equipes 
    WHERE Id=@id";

                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@id", id);

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                EquipeInfo.Id = reader.GetInt32(0);
                                EquipeInfo.NomEquipe = reader.GetString(1);

                                int catIndex = reader.GetOrdinal("CategorieAge");
                                EquipeInfo.CategorieAge = reader.IsDBNull(catIndex) ? "" : reader.GetString(catIndex);

                                int dateIndex = reader.GetOrdinal("DateCreation");
                                EquipeInfo.DateCreation = reader.IsDBNull(dateIndex) ? "" : reader.GetDateTime(dateIndex).ToString("yyyy-MM-dd");

                                int nbJoueursIndex = reader.GetOrdinal("NbJoueursMax");
                                EquipeInfo.NbJoueursMax = reader.IsDBNull(nbJoueursIndex) ? 0 : reader.GetInt32(nbJoueursIndex);

                                int entraineurIdIndex = reader.GetOrdinal("EntraineurId");
                                EquipeInfo.EntraineurId = reader.IsDBNull(entraineurIdIndex) ? 0 : reader.GetInt32(entraineurIdIndex);
                            }
                            else
                            {
                                errorMessage = "Aucune équipe trouvée avec cet ID.";
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                errorMessage = "Erreur SQL lors du chargement des données de l'équipe : " + ex.Message;
            }
        }

        // --- Méthode POST : Soumission de la modification ---
        public IActionResult OnPost()
        {
            // ... (Le code de la méthode OnPost() commence ici)

            ChargerEntraineurs();

            if (EquipeInfo.NomEquipe.Length == 0)
            {
                errorMessage = "Le nom de l'équipe est requis.";
                return Page();
            }

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string sql = @"
                        UPDATE Equipes
                        SET 
                            NomEquipe = @NomEquipe, 
                            CategorieAge = @CategorieAge, 
                            DateCreation = @DateCreation, 
                            NbJoueursMax = @NbJoueursMax,
                            EntraineurId = @EntraineurId
                        WHERE Id = @Id";

                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@NomEquipe", EquipeInfo.NomEquipe ?? (object)DBNull.Value);
                        command.Parameters.AddWithValue("@CategorieAge", EquipeInfo.CategorieAge ?? (object)DBNull.Value);
                        command.Parameters.AddWithValue("@DateCreation", EquipeInfo.DateCreation ?? (object)DBNull.Value);
                        command.Parameters.AddWithValue("@NbJoueursMax", EquipeInfo.NbJoueursMax);

                        if (EquipeInfo.EntraineurId == 0)
                        {
                            command.Parameters.AddWithValue("@EntraineurId", DBNull.Value);
                        }
                        else
                        {
                            command.Parameters.AddWithValue("@EntraineurId", EquipeInfo.EntraineurId);
                        }

                        command.Parameters.AddWithValue("@Id", EquipeInfo.Id);

                        command.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                errorMessage = "Erreur SQL lors de la modification de l'équipe : " + ex.Message;
                return Page();
            }

            successMessage = "L'équipe a été modifiée avec succès.";
            return RedirectToPage("/Equipes/Index");
        }

        // --- Méthode privée pour charger la liste des entraîneurs ---
        private void ChargerEntraineurs()
        {
            // ... (Le code de la méthode ChargerEntraineurs() commence ici)

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string sql = "SELECT Id, CONCAT(Prenom, ' ', Nom) AS NomComplet FROM Entraineurs ORDER BY NomComplet";

                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                EntraineurOption entraineur = new EntraineurOption();
                                entraineur.Id = reader.GetInt32(0);
                                entraineur.NomComplet = reader.GetString(1);
                                Entraineurs.Add(entraineur);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erreur lors du chargement des entraîneurs : " + ex.Message);
            }
        }
    }
}