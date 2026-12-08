using CliniqueVeterinaireMVC.Data;
using CliniqueVeterinaireMVC.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace CliniqueVeterinaireMVC.Controllers
{
    public class AnimalController : Controller
    {
        private readonly ApplicationDbContext _db;

        public AnimalController(ApplicationDbContext db)
        {
            _db = db;
        }

        // GET: /Animal
        public IActionResult Index()
        {
            // Include charge aussi le propriétaire de chaque animal (pour afficher son nom)
            List<Animal> animaux = _db.Animaux
                .Include(a => a.Proprietaire)
                .OrderBy(a => a.Nom)
                .ToList();
            return View(animaux);
        }

        // GET: /Animal/Create
        public IActionResult Create()
        {
            RemplirListesDeroulantes();
            return View(new Animal { DateNaissance = DateTime.Today });
        }

        // POST: /Animal/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Animal animal)
        {
            ValiderRegles(animal);

            if (ModelState.IsValid)
            {
                _db.Animaux.Add(animal);
                _db.SaveChanges();
                TempData["success"] = $"L'animal « {animal.Nom} » a été ajouté avec succès.";
                return RedirectToAction(nameof(Index));
            }

            RemplirListesDeroulantes();
            return View(animal);
        }

        // GET: /Animal/Edit/5
        public IActionResult Edit(int? id)
        {
            if (id == null || id == 0)
            {
                return NotFound();
            }

            Animal? animal = _db.Animaux.Find(id);
            if (animal == null)
            {
                return NotFound();
            }

            RemplirListesDeroulantes();
            return View(animal);
        }

        // POST: /Animal/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Animal animal)
        {
            ValiderRegles(animal);

            if (ModelState.IsValid)
            {
                _db.Animaux.Update(animal);
                _db.SaveChanges();
                TempData["success"] = $"L'animal « {animal.Nom} » a été modifié avec succès.";
                return RedirectToAction(nameof(Index));
            }

            RemplirListesDeroulantes();
            return View(animal);
        }

        // GET: /Animal/Delete/5 (page de confirmation)
        public IActionResult Delete(int? id)
        {
            if (id == null || id == 0)
            {
                return NotFound();
            }

            Animal? animal = _db.Animaux
                .Include(a => a.Proprietaire)
                .FirstOrDefault(a => a.Id == id);
            if (animal == null)
            {
                return NotFound();
            }

            return View(animal);
        }

        // POST: /Animal/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeletePost(int? id)
        {
            Animal? animal = _db.Animaux.Find(id);
            if (animal == null)
            {
                TempData["error"] = "Cet animal n'existe plus.";
                return RedirectToAction(nameof(Index));
            }

            _db.Animaux.Remove(animal);
            _db.SaveChanges();
            TempData["success"] = $"L'animal « {animal.Nom} » a été supprimé avec succès.";
            return RedirectToAction(nameof(Index));
        }

        // Règles de validation côté serveur qui ne sont pas des annotations
        private void ValiderRegles(Animal animal)
        {
            // Règle personnalisée : la date de naissance ne peut pas être dans le futur
            if (animal.DateNaissance.Date > DateTime.Today)
            {
                ModelState.AddModelError(nameof(Animal.DateNaissance),
                    "La date de naissance ne peut pas être dans le futur.");
            }

            // Le suivi doit être une des 4 valeurs permises
            if (!string.IsNullOrEmpty(animal.Suivi) && !Animal.ValeursSuivi.Contains(animal.Suivi))
            {
                ModelState.AddModelError(nameof(Animal.Suivi), "Choisissez un suivi dans la liste.");
            }

            // Le numéro de dossier doit être unique
            if (_db.Animaux.Any(a => a.NumeroDossier == animal.NumeroDossier && a.Id != animal.Id))
            {
                ModelState.AddModelError(nameof(Animal.NumeroDossier), "Ce numéro de dossier existe déjà.");
            }
        }

        // Prépare les deux listes déroulantes (Suivi et Propriétaire) pour les vues Create et Edit
        private void RemplirListesDeroulantes()
        {
            ViewBag.ListeSuivi = new SelectList(Animal.ValeursSuivi);
            ViewBag.ListeProprietaires = new SelectList(
                _db.Proprietaires.OrderBy(p => p.Nom).ToList(), "Id", "Nom");
        }
    }
}
