using System.ComponentModel.DataAnnotations;

namespace CliniqueVeterinaireMVC.Models
{
    public class Proprietaire
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Le nom du propriétaire est obligatoire.")]
        [StringLength(50)]
        [Display(Name = "Propriétaire")]
        public string Nom { get; set; } = string.Empty;

        // Propriété de navigation : un propriétaire a plusieurs animaux (relation un-à-plusieurs)
        public ICollection<Animal> Animaux { get; set; } = new List<Animal>();
    }
}
