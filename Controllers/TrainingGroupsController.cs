using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SportClub.Data;
using SportClub.Models;
using SportClub.Models.ViewModels;


namespace SportClub.Controllers
{
    [Authorize(Roles = "Manager")]
    public class TrainingGroupsController : Controller
    {
        private readonly SportClubContext _context;

        public TrainingGroupsController(SportClubContext context)
        {
            _context = context;
        }

        // GET: TrainingGroups
        public async Task<IActionResult> Index()
        {
            var sportClubContext = _context.TrainingGroups.Include(t => t.Coach);
            return View(await sportClubContext.ToListAsync());
        }

        // GET: TrainingGroups/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var trainingGroup = await _context.TrainingGroups
       .Include(t => t.Coach)
       .Include(a => a.Athletes)
       .FirstOrDefaultAsync(m => m.ID == id);
            if (trainingGroup == null)
            {
                return NotFound();
            }
            return View(trainingGroup);
        }

        // GET: TrainingGroups/Create
        public IActionResult Create()
        {
            ViewData["CoachID"] = new SelectList(_context.Coaches, "ID", "Email");
            return View();
        }

        // POST: TrainingGroups/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("ID,Name,CoachID")] TrainingGroup trainingGroup)
        {
            if (ModelState.IsValid)
            {
                _context.Add(trainingGroup);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["CoachID"] = new SelectList(_context.Coaches, "ID", "Email", trainingGroup.CoachID);
            return View(trainingGroup);
        }

        // GET: TrainingGroups/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var trainingGroup = await _context.TrainingGroups.FindAsync(id);
            if (trainingGroup == null)
            {
                return NotFound();
            }
            ViewData["CoachID"] = new SelectList(_context.Coaches, "ID", "Email", trainingGroup.CoachID);
            return View(trainingGroup);
        }

        // POST: TrainingGroups/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("ID,Name,CoachID")] TrainingGroup trainingGroup)
        {
            if (id != trainingGroup.ID)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(trainingGroup);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!TrainingGroupExists(trainingGroup.ID))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["CoachID"] = new SelectList(_context.Coaches, "ID", "Email", trainingGroup.CoachID);
            return View(trainingGroup);
        }

        // GET: TrainingGroups/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var trainingGroup = await _context.TrainingGroups
                .Include(t => t.Coach)
                .FirstOrDefaultAsync(m => m.ID == id);
            if (trainingGroup == null)
            {
                return NotFound();
            }

            return View(trainingGroup);
        }

        // POST: TrainingGroups/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            // Sprawdzamy, czy w tej grupie wciąż są jacyś AKTYWNI zawodnicy
            bool hasActiveAthletes = await _context.Athletes.AnyAsync(a => a.TrainingGroupID == id);

            if (hasActiveAthletes)
            {
                // 2. Jeśli tak - blokujemy operację i pokazujemy błąd
                ModelState.AddModelError(string.Empty, "Nie można zarchiwizować grupy, która wciąż ma przypisanych aktywnych zawodników. Przenieś zawodników do innych grup przed próbą usunięcia.");

                // Musimy ponownie załadować dane dla widoku
                var groupForErrorView = await _context.TrainingGroups.Include(t => t.Coach).FirstOrDefaultAsync(m => m.ID == id);

                // Zmień tekst przycisku "Delete", aby pasował do logiki archiwizacji
                ViewData["ActionName"] = "Archiwizuj";
                return View(groupForErrorView); // Wróć do strony potwierdzenia z błędem
            }

            // Jeśli nie ma aktywnych zawodników - kontynuuj z "miękkim usunięciem"
            var trainingGroup = await _context.TrainingGroups.FindAsync(id);
            if (trainingGroup != null)
            { 
                trainingGroup.IsActive = false;
                _context.Update(trainingGroup);
                await _context.SaveChangesAsync();
            }
    
            return RedirectToAction(nameof(Index));
        }

        // GET: TrainingGroups/EditAthletes/5
        public async Task<IActionResult> EditAthletes(int id)
        {
            var group = await _context.TrainingGroups
                .Include(g => g.Athletes)
                .FirstOrDefaultAsync(g => g.ID == id);

            if (group == null)
            {
                return NotFound();
            }

            var allAthletes = await _context.Athletes.ToListAsync();

            var model = new EditGroupAthletesViewModel
            {
                GroupID = group.ID,
                GroupName = group.Name,
                Athletes = allAthletes.Select(a => new AthleteSelection
                {
                    AthleteID = a.ID,
                    FullName = a.FirstName + " " + a.LastName,
                    IsSelected = a.TrainingGroupID == group.ID
                }).ToList()
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditAthletes(EditGroupAthletesViewModel model)
        {
            var group = await _context.TrainingGroups.FindAsync(model.GroupID);
            if (group == null) return NotFound();

            var confirmationModel = new ConfirmGroupChangesViewModel
            {
                OriginalGroupID = group.ID,
                OriginalGroupName = group.Name
            };

            var selectedAthleteIds = model.Athletes.Where(a => a.IsSelected).Select(a => a.AthleteID).ToHashSet();
            var currentAthleteIds = await _context.Athletes
                .Where(a => a.TrainingGroupID == group.ID)
                .Select(a => a.ID)
                .ToListAsync();

            var idsToAdd = selectedAthleteIds.Except(currentAthleteIds);
            confirmationModel.AddedAthletes = await _context.Athletes.Where(a => idsToAdd.Contains(a.ID)).ToListAsync();

            var idsToRemove = currentAthleteIds.Except(selectedAthleteIds);
            var athletesToRemove = await _context.Athletes.Where(a => idsToRemove.Contains(a.ID)).ToListAsync();
            confirmationModel.ReassignedAthletes = athletesToRemove.Select(a => new AthleteReassignment
            {
                AthleteID = a.ID,
                FullName = a.FullName
            }).ToList();

            if (!confirmationModel.AddedAthletes.Any() && !confirmationModel.ReassignedAthletes.Any())
            {
                return RedirectToAction("Details", new { id = group.ID });
            }

            var availableGroups = await _context.TrainingGroups
                .Where(g => g.ID != group.ID)
                .OrderBy(g => g.Name)
                .ToListAsync();
            confirmationModel.AvailableGroups = new SelectList(availableGroups, "ID", "Name");

            return View("ConfirmChanges", confirmationModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SaveChanges(ConfirmGroupChangesViewModel model)
        {
            var addedAthleteIds = new List<int>();
            if (Request.Form.TryGetValue("addedAthleteIds", out var addedIdsValues))
            {
                addedAthleteIds = addedIdsValues.Select(int.Parse).ToList();
            }

            if (!ModelState.IsValid)
            {
                var group = await _context.TrainingGroups.FindAsync(model.OriginalGroupID);
                if (group != null)
                {
                    model.OriginalGroupName = group.Name;
                }

                var availableGroups = await _context.TrainingGroups
                    .Where(g => g.ID != model.OriginalGroupID)
                    .OrderBy(g => g.Name)
                    .ToListAsync();
                model.AvailableGroups = new SelectList(availableGroups, "ID", "Name");

                model.AddedAthletes = await _context.Athletes
                                          .Where(a => addedAthleteIds.Contains(a.ID))
                                          .ToListAsync();

                return View("ConfirmChanges", model);

            }

            var reassignedAthleteIds = model.ReassignedAthletes.Select(r => r.AthleteID).ToList();
            var athletesToReassign = await _context.Athletes.Where(a => reassignedAthleteIds.Contains(a.ID)).ToListAsync();
            foreach (var reassignment in model.ReassignedAthletes)
            {
                var athlete = athletesToReassign.First(a => a.ID == reassignment.AthleteID);
                athlete.TrainingGroupID = reassignment.NewTrainingGroupID;
            }

            if (addedAthleteIds.Any())
            {
                var athletesToAdd = await _context.Athletes.Where(a => addedAthleteIds.Contains(a.ID)).ToListAsync();
                foreach (var athlete in athletesToAdd)
                {
                    athlete.TrainingGroupID = model.OriginalGroupID;
                }
            }

            await _context.SaveChangesAsync();

            return RedirectToAction("Details", new { id = model.OriginalGroupID });
        }



        private bool TrainingGroupExists(int id)
        {
            return _context.TrainingGroups.Any(e => e.ID == id);
        }
    }
}
