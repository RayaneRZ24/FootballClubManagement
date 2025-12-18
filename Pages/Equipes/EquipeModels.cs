// Fichier : Pages/Equipes/EquipesModels.cs

 using System;
 using System.Collections.Generic;
 using System.ComponentModel.DataAnnotations;

namespace GestionClub.Pages.Equipes
{
    // Modèle d'équipe (utilisé partout)
    public class EquipeInfo
    {
        public int Id { get; set; }
        public string NomEquipe { get; set; } = "";
        public string CategorieAge { get; set; } = "";
        public string EntraineurPrincipal { get; set; } = "";
        public int EntraineurId { get; set; } = 0;
        public List<EntraineurOption> ListeEntraineurs { get; set; } = new List<EntraineurOption>();

        // CORRECTIONS CLÉS (requis par la BDD et le code)
        public string DateCreation { get; set; } = "";
        public int NbJoueursMax { get; set; } = 0;
    }

    // Modèle pour le menu déroulant des entraîneurs
    public class EntraineurOption
    {
        public int Id { get; set; }
        public string NomComplet { get; set; } = "";
    }

    // Modèle pour la liste des joueurs
    public class JoueurDetails
    {
        public int Id { get; set; }
        public string Nom { get; set; } = "";
        public string Prenom { get; set; } = "";
        public string DateNaissance { get; set; } = "";
        public string NumeroMaillot { get; internal set; }
    }


    public class EquipeDemographie
    {
        public int EquipeId { get; set; }
        public string NomEquipe { get; set; } = "";
        public string CategorieAge { get; set; } = "";
        public int NbJoueursActifs { get; set; }
        public double AgeMoyen { get; set; } // Âge moyen

        // Projections
        public int ProjQuittentAnnee1 { get; set; } // Quittent la catégorie dans 1 an
        public int ProjQuittentAnnee3 { get; set; } // Quittent la catégorie dans 3 ans
        public string IndiceStabilite { get; set; } = ""; // Stabilité de l'équipe
    }



   

    // -------------------------------------------------------------
    // CLASSES DU MODULE TRAINING (À AJOUTER ICI)
    // -------------------------------------------------------------

    // Modèle principal de la séance d'entraînement
    public class TrainingInfo
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Le titre est requis.")]
        public string Titre { get; set; } = "";

        [Required(ErrorMessage = "La date est requise.")]
        public DateTime DateSeance { get; set; }

        [Required(ErrorMessage = "L'heure de début est requise.")]
        public string HeureDebut { get; set; } = "";

        [Required(ErrorMessage = "L'heure de fin est requise.")]
        public string HeureFin { get; set; } = "";

        public string Lieu { get; set; } = "";
        public string Theme { get; set; } = "";
        public string NotesSeance { get; set; } = "";
        public int EvaluationPerformance { get; set; } = 0;

        public int EquipeId { get; set; }
        public int EntraineurId { get; set; }

        public string NomEquipe { get; set; } = "";
        public string NomEntraineur { get; set; } = "";

        // Les listes utilisent vos modèles EntraineurOption et le nouveau EquipeOption
        public List<EquipeOption> ListeEquipes { get; set; } = new List<EquipeOption>();
        public List<EntraineurOption> ListeEntraineurs { get; set; } = new List<EntraineurOption>();
    }

    // Modèle pour le menu déroulant des équipes
    public class EquipeOption
    {
        public int Id { get; set; }
        public string NomEquipe { get; set; } = "";
    }

    // Fichier : Pages/Equipes/EquipesModels.cs (à ajouter à l'intérieur du namespace)

    public class JoueurPresence
    {
        public int Id { get; set; } // JoueurId
        public string NomComplet { get; set; } = "";
        public string StatutPresence { get; set; } = "Non Enregistré"; // 'Présent', 'Absent', 'Blessé'
        public int EquipeId { get; set; }
    }

    // Fichier : Pages/Equipes/EquipesModels.cs (Ajout)

    public class StaffInfo
    {
        public int Id { get; set; }
        public int EntraineurId { get; set; }

        [Required]
        public string Nom { get; set; } = "";

        [Required]
        public string Prenom { get; set; } = "";

        [Required]
        public string Role { get; set; } = ""; // Ex: Adjoint, Préparateur Physique

        public string Telephone { get; set; } = "";

        public string Email { get; set; } = "";
    }
}