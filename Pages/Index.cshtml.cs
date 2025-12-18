using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Data.SqlClient;
using System.Data;

namespace GestionClub.Pages
{
    public class IndexModel : PageModel
    {
        // VOTRE CHAÎNE DE CONNEXION CORRECTE
        private readonly string connectionString = "Data Source=localhost\\SQLEXPRESS;Initial Catalog=GestionClub;Integrated Security=True;Encrypt=False";

        public int TotalEquipes { get; set; }
        public int TotalJoueurs { get; set; }
        public int TotalEntraineurs { get; set; } // Total dans la table Entraineurs
        public int TotalStaff { get; set; } // NOUVEAU: Pour le staff technique
        public string errorMessage { get; set; } = "";

        public void OnGet()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    // 1. Total Équipes
                    string sqlEquipes = "SELECT COUNT(*) FROM Equipes";
                    using (SqlCommand command = new SqlCommand(sqlEquipes, connection))
                    {
                        TotalEquipes = (int)command.ExecuteScalar();
                    }

                    // 2. Total Joueurs
                    string sqlJoueurs = "SELECT COUNT(*) FROM Joueurs";
                    using (SqlCommand command = new SqlCommand(sqlJoueurs, connection))
                    {
                        TotalJoueurs = (int)command.ExecuteScalar();
                    }

                    // 3. Total Entraîneurs (Nous utilisons TotalEntraineurs maintenant, l'ancien était TotalEntraineursAssignes)
                    string sqlEntraineurs = "SELECT COUNT(*) FROM Entraineurs";
                    using (SqlCommand command = new SqlCommand(sqlEntraineurs, connection))
                    {
                        TotalEntraineurs = (int)command.ExecuteScalar();
                    }

                    // 4. NOUVEAU: Total Staff Technique (adjoints, préparateurs, etc.)
                    string sqlStaff = "SELECT COUNT(*) FROM Staff";
                    using (SqlCommand command = new SqlCommand(sqlStaff, connection))
                    {
                        TotalStaff = (int)command.ExecuteScalar();
                    }
                }
            }
            catch (Exception ex)
            {
                errorMessage = "Erreur de connexion à la base de données : " + ex.Message;
            }
        }
    }
}