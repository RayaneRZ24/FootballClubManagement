// Fichier : Pages/Equipes/Details.cshtml.cs
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Data.SqlClient;
using System.Collections.Generic;
using System;
using Microsoft.AspNetCore.Mvc;

namespace GestionClub.Pages.Equipes
{
    public class DetailsModel : PageModel
    {
        public EquipeInfo EquipeDetails { get; set; } = new EquipeInfo();
        public List<JoueurDetails> ListeJoueurs { get; set; } = new List<JoueurDetails>();

        public string errorMessage = "";
        public string successMessage = "";

        private readonly string connectionString = "Data Source=localhost\\SQLEXPRESS;Initial Catalog=GestionClub;Integrated Security=True;Encrypt=False";

        public void OnGet()
        {
            string idParam = Request.Query["id"];
            if (string.IsNullOrEmpty(idParam))
            {
                errorMessage = "ID de l'équipe manquant.";
                Response.Redirect("/Equipes/Index");
                return;
            }

            int id = int.Parse(idParam);

            // 1. Charger les détails de l'équipe et de l'entraîneur
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    string sqlEquipe = @"
                        SELECT 
                            E.Id, 
                            E.NomEquipe, 
                            E.CategorieAge, 
                            E.DateCreation,   
                            E.NbJoueursMax, 
                            T.Prenom + ' ' + T.Nom AS NomEntraineur 
                        FROM Equipes AS E
                        LEFT JOIN Entraineurs AS T ON E.EntraineurId = T.Id
                        WHERE E.Id=@id";

                    using (SqlCommand command = new SqlCommand(sqlEquipe, connection))
                    {
                        command.Parameters.AddWithValue("@id", id);

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                EquipeDetails.Id = reader.GetInt32(0);
                                EquipeDetails.NomEquipe = reader.GetString(1);

                                int catIndex = reader.GetOrdinal("CategorieAge");
                                EquipeDetails.CategorieAge = reader.IsDBNull(catIndex) ? "N/A" : reader.GetString(catIndex);

                                // <<< LIGNE AJOUTÉE/CORRIGÉE >>>
                                // *************************************************************
                                // LECTURE DU NOMBRE MAXIMUM DE JOUEURS
                                int nbMaxIndex = reader.GetOrdinal("NbJoueursMax");
                                EquipeDetails.NbJoueursMax = reader.IsDBNull(nbMaxIndex) ? 0 : reader.GetInt32(nbMaxIndex);
                                // *************************************************************

                                // --- LECTURE ET FORMATAGE DE DATE DE CRÉATION (Correction) ---
                                int dateIndex = reader.GetOrdinal("DateCreation");
                                if (!reader.IsDBNull(dateIndex))
                                {
                                    EquipeDetails.DateCreation = reader.GetDateTime(dateIndex).ToString("dd/MM/yyyy");
                                }
                                else
                                {
                                    EquipeDetails.DateCreation = "N/A";
                                }
                                // -------------------------------------------------------------

                                int nomEntraineurIndex = reader.GetOrdinal("NomEntraineur");
                                EquipeDetails.EntraineurPrincipal = reader.IsDBNull(nomEntraineurIndex) ? "Non Assigné" : reader.GetString(nomEntraineurIndex);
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
                errorMessage = "Erreur SQL lors du chargement des détails de l'équipe : " + ex.Message;
                return;
            }

            // Si l'équipe est trouvée, charger la liste des joueurs
            if (EquipeDetails.Id > 0)
            {
                ChargerJoueurs(EquipeDetails.Id);
            }
        }

        private void ChargerJoueurs(int equipeId)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    // CORRECTION SQL : Utilisation de NumeroMaillot (nom réel de la colonne)
                    string sqlJoueurs = @"
                        SELECT 
                            Id, 
                            Nom, 
                            Prenom, 
                            DateNaissance, 
                            NumeroMaillot 
                        FROM Joueurs 
                        WHERE EquipeId=@equipeId 
                        ORDER BY Nom";

                    using (SqlCommand command = new SqlCommand(sqlJoueurs, connection))
                    {
                        command.Parameters.AddWithValue("@equipeId", equipeId);

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                JoueurDetails joueur = new JoueurDetails();

                                joueur.Id = reader.GetInt32(0);
                                joueur.Nom = reader.GetString(1);
                                joueur.Prenom = reader.GetString(2);

                                int dateIndex = reader.GetOrdinal("DateNaissance");
                                joueur.DateNaissance = reader.IsDBNull(dateIndex) ? "N/A" : reader.GetDateTime(dateIndex).ToShortDateString();

                                // Lecture de la colonne 'NumeroMaillot'
                                int maillotIndex = reader.GetOrdinal("NumeroMaillot");
                                // NumeroMaillot est un entier, nous le convertissons en chaîne pour le modèle.
                                joueur.NumeroMaillot = reader.IsDBNull(maillotIndex) ? "N/A" : reader.GetInt32(maillotIndex).ToString();
                                ListeJoueurs.Add(joueur);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                errorMessage += "Erreur SQL lors du chargement des joueurs : " + ex.Message;
            }
        }
    }

    // NOTE : Assurez-vous que la classe EquipeInfo contient bien la propriété int NbJoueursMax { get; set; }
    // pour que le code ci-dessus compile correctement.
}