// Fichier : Pages/Joueurs/Index.cshtml.cs
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Data.SqlClient;
using System.Collections.Generic;
using System;

namespace GestionClub.Pages.Joueurs
{
    // ==========================================================
    // 1. MODÈLE DE DONNÉES (l'équivalent d'un fichier Models/JoueurInfo.cs)
    // ==========================================================
    public class JoueurInfo
    {
        public int Id { get; set; }
        public string Nom { get; set; } = "";
        public string Prenom { get; set; } = "";
        public string DateNaissance { get; set; } = ""; // Pour l'affichage formaté
        public int? NumeroMaillot { get; set; } // Le ? permet la valeur NULL
        public int EquipeId { get; set; }

        // Propriété pour stocker le nom de l'équipe (lecture via jointure SQL)
        public string NomEquipe { get; set; } = "";
    }

    // ==========================================================
    // 2. MODÈLE DE PAGE (Logique de lecture)
    // ==========================================================
    public class IndexModel : PageModel
    {
        public List<JoueurInfo> ListeJoueurs { get; set; } = new List<JoueurInfo>();
        public string errorMessage = "";

        // ATTENTION : Vérifiez le Data Source et l'Initial Catalog
        private readonly string connectionString = "Data Source=localhost\\SQLEXPRESS;Initial Catalog=GestionClub;Integrated Security=True;Encrypt=False";

        public void OnGet()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    // Requête SQL avec JOINTURE (INNER JOIN) : 
                    // Elle sélectionne les colonnes de Joueurs (j) et le nom de l'équipe (e)
                    string sql = @"
                        SELECT j.Id, j.Nom, j.Prenom, j.DateNaissance, j.NumeroMaillot, j.EquipeId, e.NomEquipe 
                        FROM Joueurs j
                        INNER JOIN Equipes e ON j.EquipeId = e.Id
                        ORDER BY e.NomEquipe, j.Nom, j.Prenom";

                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                JoueurInfo joueur = new JoueurInfo();
                                joueur.Id = reader.GetInt32(0);
                                joueur.Nom = reader.GetString(1);
                                joueur.Prenom = reader.GetString(2);

                                // Gérer les valeurs NULL pour DateNaissance
                                if (!reader.IsDBNull(3))
                                {
                                    joueur.DateNaissance = reader.GetDateTime(3).ToString("dd/MM/yyyy");
                                }

                                // Gérer les valeurs NULL pour NumeroMaillot
                                if (!reader.IsDBNull(4))
                                {
                                    joueur.NumeroMaillot = reader.GetInt32(4);
                                }

                                joueur.EquipeId = reader.GetInt32(5);
                                joueur.NomEquipe = reader.GetString(6); // Récupère le nom de l'équipe

                                ListeJoueurs.Add(joueur);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                errorMessage = "Erreur SQL lors du chargement des joueurs. Assurez-vous que la table 'Joueurs' existe. Message: " + ex.Message;
                Console.WriteLine(errorMessage);
            }
        }
    }
}