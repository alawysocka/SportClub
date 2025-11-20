using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using SportClub.Data;
using SportClub.Models;


namespace SportClub.Controllers
{
    [Authorize(Roles = "Manager")]
    public class AthletesController : Controller
    {
        private readonly SportClubContext _context;

        public AthletesController(SportClubContext context)
        {
            _context = context;
        }

        // GET: Athletes
        public async Task<IActionResult> Index(string sortOrder, string searchString)
        {
            ViewData["NameSortParam"] = String.IsNullOrEmpty(sortOrder) ? "name_desc" : "";
            ViewData["GroupSortParam"] = sortOrder == "Group" ? "group_desc" : "Group";
            ViewData["DateSortParam"] = sortOrder == "Date" ? "date_desc" : "Date";
            ViewData["CurrentFilter"] = searchString;
            var athletes = _context.Athletes
                .Include(a => a.TrainingGroup)
                    .ThenInclude(g => g.Coach)
                .AsQueryable();

            if (!String.IsNullOrEmpty(searchString))
            {
                athletes = athletes.Where(a => a.LastName.Contains(searchString) || a.FirstName.Contains(searchString));
            }

            switch (sortOrder)
            {
                case "name_desc":
                    athletes = athletes.OrderByDescending(a => a.LastName);
                    break;

                case "Group":
                    athletes = athletes.OrderBy(a => a.TrainingGroup.Name);
                    break;

                case "group_desc":
                    athletes = athletes.OrderByDescending(a => a.TrainingGroup.Name);
                    break;

                case "Date":
                    athletes = athletes.OrderBy(a => a.DateOfBirth);
                    break;

                case "date_desc":
                    athletes = athletes.OrderByDescending(a => a.DateOfBirth);
                    break;

                default:
                    athletes = athletes.OrderBy(a => a.LastName);
                    break;
            }

            return View(await athletes.AsNoTracking().ToListAsync());

        }

        // GET: Athletes/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var athlete = await _context.Athletes
                .Include(t => t.TrainingGroup)
                    .ThenInclude(c => c.Coach)
                .Include(p => p.Presences)
                    .ThenInclude(s => s.Practice)
                        .ThenInclude(c => c.Coach)
                .Include(f => f.Fees)
                .Include(m => m.MedicalConsents)
                .AsNoTracking()
                .FirstOrDefaultAsync(m => m.ID == id);

            if (athlete == null)
            {
                return NotFound();
            }

            return View(athlete);
        }

        // GET: Athletes/Create
        public IActionResult Create()
        {
            ViewData["TrainingGroupID"] = new SelectList(_context.TrainingGroups, "ID", "Name");
            return View();
        }

        // POST: Athletes/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("FirstName,LastName,DateOfBirth,LicenseNumber,Email,Gender,FeeAmount,TrainingGroupID")] Athlete athlete)
        {

            Console.WriteLine("CREATE POST METHOD CALLED");
            try
            {
                if (ModelState.IsValid)
                {
                    _context.Add(athlete);
                    await _context.SaveChangesAsync();
                    return RedirectToAction(nameof(Index));
                }
                else
                {
                    Console.WriteLine("ModelState is NOT valid");
                }
            }
            catch (DbUpdateException /* ex */)
            {
                Console.WriteLine("ModelState exeption");
                //Log the error (uncomment ex variable name and write a log.
                ModelState.AddModelError("", "Unable to save changes. " +
                    "Try again, and if the problem persists " +
                    "see your system administrator.");

            }

            // to bylo do debugowania
            foreach (var modelState in ModelState)
            {
                foreach (var error in modelState.Value.Errors)
                {
                    Console.WriteLine($"ModelState error in field '{modelState.Key}': {error.ErrorMessage}");
                }
            }
            ViewData["TrainingGroupID"] = new SelectList(_context.TrainingGroups, "ID", "Name", athlete.TrainingGroupID);
            return View(athlete);
        }

        // GET: Athletes/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var athlete = await _context.Athletes.FindAsync(id);
            if (athlete == null)
            {
                return NotFound();
            }
            ViewData["TrainingGroupID"] = new SelectList(_context.TrainingGroups, "ID", "Name", athlete.TrainingGroupID);
            return View(athlete);
        }

        // POST: Athletes/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost, ActionName("Edit")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditPost(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var athleteToUpdate = await _context.Athletes
                .FirstOrDefaultAsync(a => a.ID == id);

            if (athleteToUpdate == null)
            {
                return NotFound();
            }

            if (await TryUpdateModelAsync<Athlete>(
                athleteToUpdate,
                "",
                a => a.FirstName,
                a => a.LastName,
                a => a.DateOfBirth,
                a => a.LicenseNumber,
                a => a.Email,
                a => a.Gender,
                a => a.FeeAmount,
                a => a.TrainingGroupID))
            {
                try
                {
                    await _context.SaveChangesAsync();
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateException)
                {
                    ModelState.AddModelError("", "Nie udało się zapisać zmian. Spróbuj ponownie lub skontaktuj się z administratorem.");
                }
            }
            // to bylo do debugowania
            foreach (var modelState in ModelState)
            {
                foreach (var error in modelState.Value.Errors)
                {
                    Console.WriteLine($"ModelState error in field '{modelState.Key}': {error.ErrorMessage}");
                }
            }

            // Jeśli się nie uda, ponownie ustaw listę rozwijaną
            ViewData["TrainingGroupID"] = new SelectList(_context.TrainingGroups, "ID", "Name", athleteToUpdate.TrainingGroupID);
            return View(athleteToUpdate);
        }

        // GET: Athletes/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var athlete = await _context.Athletes
                .FirstOrDefaultAsync(m => m.ID == id);
            if (athlete == null)
            {
                return NotFound();
            }

            return View(athlete);
        }

        // POST: Athletes/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var athlete = await _context.Athletes.FindAsync(id);
            if (athlete != null)
            {
                // LOGIKA SOFT DELETE: Zamiast usuwać, ustawiamy jako nieaktywny
                athlete.IsActive = false;
                _context.Update(athlete);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        private bool AthleteExists(int id)
        {
            return _context.Athletes.Any(e => e.ID == id);
        }
    }
}
