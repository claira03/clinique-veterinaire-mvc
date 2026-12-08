# Clinique vétérinaire (ASP.NET Core MVC)

Application web de gestion des dossiers d'une clinique vétérinaire : consulter, ajouter, modifier et supprimer des animaux, chacun relié à son propriétaire.
Projet d'équipe réalisé dans le cadre d'un cours de programmation web (CCNB).

## Fonctionnalités

- **CRUD complet** sur les animaux (liste, ajout, modification, suppression avec page de confirmation)
- Relation **un-à-plusieurs** Propriétaire → Animaux avec clé étrangère (suppression restreinte)
- **Validation** côté client et côté serveur :
  - annotations (`[Required]`, `[StringLength]`, `[Range]`)
  - règles personnalisées : date de naissance pas dans le futur, numéro de dossier unique, suivi choisi dans une liste fermée
- Listes déroulantes pour le suivi et le propriétaire
- Lignes du tableau colorées selon le suivi (Nouveau, Régulier, En traitement, Inactif), avec légende
- Notifications de succès et d'erreur avec Toastr (`TempData`)
- Protection CSRF (`[ValidateAntiForgeryToken]`)
- Interface responsive avec Bootstrap et Bootstrap Icons

## Technologies

C#, ASP.NET Core MVC (.NET 10), Entity Framework Core (migrations, données de départ), SQL Server Express, Razor, Bootstrap, Toastr

## Architecture

| Dossier | Rôle |
|---|---|
| `Models/` | Entités `Animal` et `Proprietaire` avec leurs règles de validation |
| `Data/` | `ApplicationDbContext` : relation, clé étrangère et données de test |
| `Migrations/` | Création des tables et de la relation avec EF Core |
| `Controllers/` | `AnimalController` : actions CRUD et validation serveur |
| `Views/` | Vues Razor et vues partielles (formulaire, notifications) |

## Lancer le projet

1. Installer SQL Server Express (instance `.\SQLEXPRESS`), ou modifier `DefaultConnection` dans `appsettings.json`.
2. Ouvrir `CliniqueVeterinaireMVC.sln` dans Visual Studio.
3. Dans la **Console du Gestionnaire de package**, créer la base :
   ```
   Update-Database
   ```
4. Appuyer sur **F5**.

## Équipe

- Claira Cyntiche Nguemete
- Jessica
