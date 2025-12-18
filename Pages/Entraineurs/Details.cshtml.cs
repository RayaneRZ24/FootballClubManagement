using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Data.SqlClient;
using System.Data;
using System.Collections.Generic;
using System;
using GestionClub.Pages.Equipes; // Assurez-vous que StaffInfo est défini ici ou importé correctement

namespace GestionClub.Pages.Entraineurs
{
    public class DetailsModel : PageModel
    {
        // VOTRE CHAÎNE DE CONNEXION CORRECTE
        private readonly string connectionString = "Data Source=localhost\\SQLEXPRESS;Initial Catalog=GestionClub;Integrated Security=True;Encrypt=False";

        public EntraineurInfo EntraineurDetails { get; set; } = new EntraineurInfo();
        public string ErrorMessage { get; set; } = "";

        // ==========================================================
        // 1. MODÈLE DE DONNÉES (MODIFIÉ)
        // ==========================================================
        public class EntraineurInfo
        {
            public int Id { get; set; }
            public string Nom { get; set; } = "";
            public string Prenom { get; set; } = "";
            public string Telephone { get; set; } = "";
            public string Email { get; set; } = "";

            // NOUVEAU : Propriétés pour l'équipe entraînée
            public string NomEquipePrincipale { get; set; } = "Non Assigné";
            public int? EquipePrincipaleId { get; set; }

            public List<StaffInfo> MembresStaff { get; set; } = new List<StaffInfo>(); // La clé pour le Staff
        }

        // NOTE: La classe StaffInfo doit exister dans ce namespace ou être importée.

        public void OnGet(int? id)
        {
            if (id == null)
            {
                ErrorMessage = "ID d'entraîneur manquant.";
                return;
            }

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    // Requête 1 MODIFIÉE : Récupération des détails de l'entraîneur + l'équipe principale
                    // Jointure basée sur T.EntraineurId = E.Id pour trouver l'équipe dirigée.
                    string sqlEntraineur = @"
                        SELECT 
                            E.Id, E.Nom, E.Prenom, E.Telephone, E.Email, 
                            T.NomEquipe AS NomEquipe, T.Id AS EquipeId 
                        FROM Entraineurs AS E
                        LEFT JOIN Equipes AS T ON T.EntraineurId = E.Id
                        WHERE E.Id=@Id";

                    using (SqlCommand command = new SqlCommand(sqlEntraineur, connection))
                    {
                        command.Parameters.AddWithValue("@Id", id);

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                EntraineurDetails.Id = reader.GetInt32(0);
                                EntraineurDetails.Nom = reader.GetString(1);
                                EntraineurDetails.Prenom = reader.GetString(2);

                                EntraineurDetails.Telephone = reader.IsDBNull(3) ? "N/A" : reader.GetString(3);
                                EntraineurDetails.Email = reader.IsDBNull(4) ? "N/A" : reader.GetString(4);

                                // NOUVEAU : Lecture des données de l'équipe (Index 5 et 6)
                                if (!reader.IsDBNull(5))
                                {
                                    // Index 5 = NomEquipe
                                    EntraineurDetails.NomEquipePrincipale = reader.GetString(5);
                                    // Index 6 = EquipeId
                                    EntraineurDetails.EquipePrincipaleId = reader.GetInt32(6);
                                }
                                else
                                {
                                    EntraineurDetails.NomEquipePrincipale = "Non Assigné";
                                    EntraineurDetails.EquipePrincipaleId = null;
                                }
                            }
                            else
                            {
                                ErrorMessage = $"Aucun entraîneur trouvé avec l'ID : {id}";
                                return;
                            }
                        }
                    }

                    // Requête 2 : Récupération des membres du Staff associés (inchangée)
                    string sqlStaff = "SELECT Id, Nom, Prenom, Role, Telephone, Email FROM Staff WHERE EntraineurId=@EntraineurId";
                    using (SqlCommand commandStaff = new SqlCommand(sqlStaff, connection))
                    {
                        commandStaff.Parameters.AddWithValue("@EntraineurId", id);

                        using (SqlDataReader reader = commandStaff.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                // NOTE: La classe StaffInfo doit être définie ou importée correctement
                                // Si StaffInfo est définie dans un autre fichier ou namespace, assurez-vous de l'accessibilité.
                                StaffInfo staff = new StaffInfo();
                                staff.Id = reader.GetInt32(0);
                                staff.Nom = reader.GetString(1);
                                staff.Prenom = reader.GetString(2);
                                staff.Role = reader.GetString(3);
                                staff.Telephone = reader.IsDBNull(4) ? "N/A" : reader.GetString(4);
                                staff.Email = reader.IsDBNull(5) ? "N/A" : reader.GetString(5);
                                // staff.EntraineurId = (int)id; // EntraineurId n'est pas sélectionné ici mais peut être utile

                                EntraineurDetails.MembresStaff.Add(staff);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = "Erreur de base de données : " + ex.Message;
                // Loggez ex.ToString() pour un meilleur debug en environnement de développement
            }
        }
    }
}