// Fichier : Pages/Rapports/Demographie.cshtml.cs
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Data.SqlClient;
using System.Collections.Generic;
using System;
using System.Linq;
using GestionClub.Pages.Equipes;
// Assurez-vous d'avoir le bon using pour vos modèles ici

namespace GestionClub.Pages.Rapports
{
    public class DemographieModel : PageModel
    {
        public List<EquipeDemographie> RapportDemographique { get; set; } = new List<EquipeDemographie>();
        public string ErrorMessage = "";
        private readonly string connectionString = "Data Source=localhost\\SQLEXPRESS;Initial Catalog=GestionClub;Integrated Security=True;Encrypt=False";
        // Dans Pages/Rapports/Demographie.cshtml.cs

        public void OnGet()
        {
            // --- CORRECTION CLÉ : Déclarer les dictionnaires ICI (accessible globalement) ---
            Dictionary<int, List<DateTime>> joueursParEquipe = new Dictionary<int, List<DateTime>>();
            Dictionary<int, EquipeDemographie> detailsEquipes = new Dictionary<int, EquipeDemographie>();

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    // --- 1. Récupérer les données brutes (DateNaissance et détails Equipe) ---
                    string sqlJoueurs = @"
                SELECT 
                    J.EquipeId, J.DateNaissance, E.NomEquipe, E.CategorieAge
                FROM Joueurs J
                JOIN Equipes E ON J.EquipeId = E.Id
                WHERE J.EquipeId IS NOT NULL";

                    using (SqlCommand command = new SqlCommand(sqlJoueurs, connection))
                    {
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                int equipeId = reader.GetInt32(0);
                                DateTime dateNaissance = reader.GetDateTime(1);
                                string nomEquipe = reader.GetString(2);
                                string categorieAge = reader.GetString(3);

                                // Remplissage des dictionnaires
                                if (!joueursParEquipe.ContainsKey(equipeId))
                                {
                                    joueursParEquipe[equipeId] = new List<DateTime>();
                                    detailsEquipes[equipeId] = new EquipeDemographie
                                    {
                                        EquipeId = equipeId,
                                        NomEquipe = nomEquipe,
                                        CategorieAge = categorieAge
                                    };
                                }
                                joueursParEquipe[equipeId].Add(dateNaissance);
                            }
                        }
                    }
                } // Fin du using (connection)

                // --- Le code qui causait les erreurs est maintenant accessible ici ---
                CalculerRapport(joueursParEquipe, detailsEquipes);
                RapportDemographique = detailsEquipes.Values.ToList();
            }
            catch (Exception ex)
            {
                ErrorMessage = "Erreur lors du chargement du rapport démographique : " + ex.Message;
            }
        }
        // ... suite des méthodes ...

        // Méthode de Calcul et d'Analyse
        private void CalculerRapport(Dictionary<int, List<DateTime>> joueursParEquipe, Dictionary<int, EquipeDemographie> detailsEquipes)
        {
            DateTime aujourdHui = DateTime.Today;

            foreach (var kvp in joueursParEquipe)
            {
                int equipeId = kvp.Key;
                List<DateTime> datesNaissance = kvp.Value;

                if (!detailsEquipes.ContainsKey(equipeId)) continue;

                EquipeDemographie rapport = detailsEquipes[equipeId];
                double totalAge = 0;
                int joueursQuittentAnnee3 = 0;

                rapport.NbJoueursActifs = datesNaissance.Count;

                foreach (DateTime dn in datesNaissance)
                {
                    int age = aujourdHui.Year - dn.Year;
                    if (dn.Date > aujourdHui.AddYears(-age)) age--;
                    totalAge += age;

                    int ageTroisAns = age + 3;
                    if (ageTroisAns >= 18) // On utilise 18 ans comme limite d'âge de sortie de la catégorie "jeune" (à adapter)
                    {
                        joueursQuittentAnnee3++;
                    }
                }

                rapport.AgeMoyen = (rapport.NbJoueursActifs > 0) ? Math.Round(totalAge / rapport.NbJoueursActifs, 1) : 0;
                rapport.ProjQuittentAnnee3 = joueursQuittentAnnee3;

                // Indice de Stabilité
                double tauxDepart = (rapport.NbJoueursActifs > 0) ? (double)joueursQuittentAnnee3 / rapport.NbJoueursActifs : 0;

                if (tauxDepart > 0.40) rapport.IndiceStabilite = "Fragile";
                else if (tauxDepart > 0.20) rapport.IndiceStabilite = "Moyen";
                else rapport.IndiceStabilite = "Stable";
            }
        }
    }
}