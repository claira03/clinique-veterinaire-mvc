using CliniqueVeterinaireMVC.Models;
using Microsoft.EntityFrameworkCore;

namespace CliniqueVeterinaireMVC.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<Animal> Animaux { get; set; }
        public DbSet<Proprietaire> Proprietaires { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Relation un-à-plusieurs : un Animal appartient à un Proprietaire
            // Restrict : on ne peut pas supprimer un propriétaire qui a encore des animaux
            modelBuilder.Entity<Animal>()
                .HasOne(a => a.Proprietaire)
                .WithMany(p => p.Animaux)
                .HasForeignKey(a => a.ProprietaireId)
                .OnDelete(DeleteBehavior.Restrict);

            // Enregistrements de test (créés par les migrations)
            modelBuilder.Entity<Proprietaire>().HasData(
                new Proprietaire { Id = 1, Nom = "Marie Thériault" },
                new Proprietaire { Id = 2, Nom = "Jean-Paul Robichaud" },
                new Proprietaire { Id = 3, Nom = "Sophie Landry" },
                new Proprietaire { Id = 4, Nom = "Marc Doucet" }
            );

            modelBuilder.Entity<Animal>().HasData(
                new Animal { Id = 1, Nom = "Max", NumeroDossier = "DOS-0001", Suivi = "Régulier", Age = 5, DateNaissance = new DateTime(2021, 3, 14), ProprietaireId = 1 },
                new Animal { Id = 2, Nom = "Luna", NumeroDossier = "DOS-0002", Suivi = "Nouveau", Age = 1, DateNaissance = new DateTime(2025, 6, 2), ProprietaireId = 2 },
                new Animal { Id = 3, Nom = "Rocky", NumeroDossier = "DOS-0003", Suivi = "En traitement", Age = 9, DateNaissance = new DateTime(2017, 9, 21), ProprietaireId = 3 },
                new Animal { Id = 4, Nom = "Mimi", NumeroDossier = "DOS-0004", Suivi = "Inactif", Age = 14, DateNaissance = new DateTime(2012, 1, 8), ProprietaireId = 1 },
                new Animal { Id = 5, Nom = "Caramel", NumeroDossier = "DOS-0005", Suivi = "Régulier", Age = 3, DateNaissance = new DateTime(2023, 4, 30), ProprietaireId = 4 }
            );
        }
    }
}
