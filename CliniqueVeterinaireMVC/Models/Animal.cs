using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace CliniqueVeterinaireMVC.Models
{

    public class Animal
    {
        // Les 4 valeurs permises pour le suivi (utilisées par la liste déroulante)
        public static readonly string[] ValeursSuivi = { "Nouveau", "Régulier", "En traitement", "Inactif" };

        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Le nom est obligatoire.")]
        [StringLength(50, ErrorMessage = "Le nom ne peut pas dépasser 50 caractères.")]
        [Display(Name = "Nom de l'animal")]
        public string Nom { get; set; } = string.Empty;

        [Required(ErrorMessage = "Le numéro de dossier est obligatoire.")]
        [StringLength(30, ErrorMessage = "Le numéro de dossier ne peut pas dépasser 30 caractères.")]
        [Display(Name = "Numéro de dossier")]
        public string NumeroDossier { get; set; } = string.Empty;

        [Required(ErrorMessage = "Le suivi est obligatoire.")]
        [Display(Name = "Suivi")]
        public string Suivi { get; set; } = string.Empty;

        [Range(0, 30, ErrorMessage = "L'âge doit être entre 0 et 30 ans.")]
        [Display(Name = "Âge (ans)")]
        public int Age { get; set; }

        [Required(ErrorMessage = "La date de naissance est obligatoire.")]
        [DataType(DataType.Date)]
        [Display(Name = "Date de naissance")]
        public DateTime DateNaissance { get; set; }

        // Clé étrangère vers la table Proprietaires
        [Required(ErrorMessage = "Choisissez un propriétaire.")]
        [Display(Name = "Propriétaire")]
        public int ProprietaireId { get; set; }

        // Propriété de navigation (pas validée : seul ProprietaireId est envoyé par le formulaire)
        [ValidateNever]
        public Proprietaire? Proprietaire { get; set; }
    }
}
