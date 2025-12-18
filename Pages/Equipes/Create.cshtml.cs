using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Data.SqlClient;
using System;
using System.Collections.Generic;
using GestionClub.Pages.Equipes; // Assurez-vous d'avoir le bon namespace pour vos modèles

// Assurez-vous d'avoir défini les modèles EquipeInfo, EntraineurOption, etc., 
// dans le fichier EquipesModels.cs, dans ce même namespace.

namespace GestionClub.Pages.Equipes
{
    public class CreateModel : PageModel
    {
        // Propriété liée au formulaire (Correction des erreurs CS0120)
        [BindProperty]
        public EquipeInfo EquipeInfo { get; set; } = new EquipeInfo();

        public string errorMessage = "";
        public string successMessage = "";

        private readonly string connectionString = "Data Source=localhost\\SQLEXPRESS;Initial Catalog=GestionClub;Integrated Security=True;Encrypt=False";

        // Méthode pour charger la liste des entraîneurs (Correction de l'erreur CS0103)
        private void ChargerEntraineurs()
        {
            EquipeInfo.ListeEntraineurs = new List<EntraineurOption>();
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    // Récupérer tous les entraîneurs
                    string sqlEntraineurs = "SELECT Id, Prenom, Nom FROM Entraineurs ORDER BY Nom";

                    using (SqlCommand command = new SqlCommand(sqlEntraineurs, connection))
                    {
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                EquipeInfo.ListeEntraineurs.Add(new EntraineurOption
                                {
                                    Id = reader.GetInt32(0),
                                    NomComplet = $"{reader.GetString(1)} {reader.GetString(2)}" // Prénom Nom
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // En cas d'erreur de connexion/requête pour les entraîneurs
                errorMessage = "Erreur de chargement de la liste des entraîneurs : " + ex.Message;
            }
        }

        // --- Méthode GET (Charger le formulaire) ---
        public void OnGet()
        {
            // Charge la liste déroulante dès l'ouverture de la page
            ChargerEntraineurs();
        }

        // --- Méthode POST (Soumission du formulaire) ---
        public void OnPost()
        {
            // Vérification de base (NomEquipe est le minimum requis)
            if (EquipeInfo.NomEquipe.Length == 0)
            {
                errorMessage = "Le nom de l'équipe ne peut pas être vide.";
                ChargerEntraineurs(); // Recharger la liste pour ne pas la perdre
                return;
            }

            // Recharger la liste des entraîneurs pour ne pas la perdre en cas d'erreur
            ChargerEntraineurs();

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    // Requête d'insertion, incluant toutes les colonnes requises
                    string sql = @"
                        INSERT INTO Equipes 
                        (NomEquipe, CategorieAge, EntraineurId, DateCreation, NbJoueursMax) 
                        VALUES 
                        (@NomEquipe, @CategorieAge, @EntraineurId, @DateCreation, @NbJoueursMax)";

                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@NomEquipe", EquipeInfo.NomEquipe);
                        command.Parameters.AddWithValue("@CategorieAge", EquipeInfo.CategorieAge);

                        // L'ID de l'Entraîneur est pris directement depuis le SELECT
                        command.Parameters.AddWithValue("@EntraineurId", EquipeInfo.EntraineurId);

                        // Utiliser la date du jour pour DateCreation
                        command.Parameters.AddWithValue("@DateCreation", DateTime.Now);

                        // Utiliser NbJoueursMax (avec une valeur par défaut de 25 si non saisi)
                        command.Parameters.AddWithValue("@NbJoueursMax", EquipeInfo.NbJoueursMax > 0 ? EquipeInfo.NbJoueursMax : 25);

                        command.ExecuteNonQuery();
                    }
                }

                // Redirection en cas de succès
                successMessage = "Nouvelle équipe ajoutée avec succès !";
                Response.Redirect("/Equipes/Index");
                return;
            }
            catch (Exception ex)
            {
                errorMessage = "Erreur SQL lors de la création de l'équipe : " + ex.Message;
            }
        }
    }
}