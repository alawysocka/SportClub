using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SportClub.Data;
using SportClub.Models;

namespace SportClub.Controllers
{
    public class FeesController : Controller
    {
        private readonly SportClubContext _context;

        public FeesController(SportClubContext context)
        {
            _context = context;
        }

        // GET: Fees
        public async Task<IActionResult> Index(string sortOrder, string monthFilter, string searchString)
        {
            ViewData["CurrentSort"] = sortOrder;
            ViewData["MonthSortParam"] = String.IsNullOrEmpty(sortOrder) ? "month_desc" : "";
            ViewData["NameSortParam"] = sortOrder == "name" ? "name_desc" : "name";

            // ================== POCZĄTEK KLUCZOWEJ ZMIANY ==================

            // Jeśli filtr miesiąca nie został podany (np. przy pierwszym wejściu na stronę),
            // ustaw go domyślnie na bieżący miesiąc.
            if (String.IsNullOrEmpty(monthFilter))
            {
                monthFilter = DateTime.Now.ToString("yyyy-MM");
            }

            // =================== KONIEC KLUCZOWEJ ZMIANY ===================

            ViewData["CurrentMonthFilter"] = monthFilter;
            ViewData["CurrentNameFilter"] = searchString;

            var fees = from f in _context.Fees.Include(f => f.Athlete)
                       select f;

            // Filtrowanie po miesiącu (teraz zawsze będzie miało wartość)
            if (!String.IsNullOrEmpty(monthFilter))
            {
                if (DateTime.TryParse(monthFilter, out var selectedMonth))
                {
                    fees = fees.Where(f => f.Month.Year == selectedMonth.Year && f.Month.Month == selectedMonth.Month);
                }
            }

            // Reszta metody pozostaje bez zmian
            if (!String.IsNullOrEmpty(searchString))
            {
                fees = fees.Where(f => f.Athlete.LastName.Contains(searchString)
                                   || f.Athlete.FirstName.Contains(searchString));
            }

            switch (sortOrder)
            {
                case "month_desc":
                    fees = fees.OrderByDescending(f => f.Month);
                    break;
                case "name":
                    fees = fees.OrderBy(f => f.Athlete.LastName);
                    break;
                case "name_desc":
                    fees = fees.OrderByDescending(f => f.Athlete.LastName);
                    break;
                default:
                    fees = fees.OrderBy(f => f.Month);
                    break;
            }

            return View(await fees.AsNoTracking().ToListAsync());
        }

        // POST: Fees/GenerateFees
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> GenerateFees(string monthToGenerate)
        {
            if (!DateTime.TryParse(monthToGenerate, out var month))
            {
                return RedirectToAction(nameof(Index));
            }

            var firstDayOfMonth = new DateTime(month.Year, month.Month, 1);

            var athletesToCharge = await _context.Athletes
                .Where(a => a.FeeAmount.HasValue && a.FeeAmount > 0)
                .ToListAsync();

            var athleteIdsWithFee = await _context.Fees
                .Where(f => f.Month == firstDayOfMonth)
                .Select(f => f.AthleteID)
                .ToListAsync();
            var athletesWithFee = athleteIdsWithFee.ToHashSet();

            foreach (var athlete in athletesToCharge)
            {
                if (!athletesWithFee.Contains(athlete.ID))
                {
                    var newFee = new Fee
                    {
                        AthleteID = athlete.ID,
                        Month = firstDayOfMonth,
                        Status = false,
                        Amount = athlete.FeeAmount.Value,
                        DateOfPayment = null
                    };
                    _context.Fees.Add(newFee);
                }
            }

            await _context.SaveChangesAsync();

            return RedirectToAction("Index", new { monthFilter = month.ToString("yyyy-MM") });
        }

        // GET: Fees/Create
        public IActionResult Create()
        {
            ViewData["AthleteID"] = new SelectList(_context.Athletes, "ID", "FullName");
            return View();
        }

        // POST: Fees/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Month,Status,DateOfPayment,Amount,AthleteID")] Fee fee)
        {

            fee.Month = new DateTime(fee.Month.Year, fee.Month.Month, 1);

            //Sprawdzamy, czy składka dla tego zawodnika w tym miesiącu już istnieje
            bool feeExists = await _context.Fees.AnyAsync(f =>
                f.AthleteID == fee.AthleteID &&
                f.Month == fee.Month);

            if (feeExists)
            {
                // Jeśli składka istnieje, dodajemy błąd do modelu i wracamy do formularza
                ModelState.AddModelError("Month", "Składka dla tego zawodnika w wybranym miesiącu już istnieje.");
            }

            if (ModelState.IsValid)
            {
                _context.Add(fee);
                await _context.SaveChangesAsync();
                // Po utworzeniu przekierowujemy na listę z filtrem ustawionym na dodany miesiąc
                return RedirectToAction(nameof(Index), new { monthFilter = fee.Month.ToString("yyyy-MM") });
            }

            // Jeśli model jest nieprawidłowy, ponownie ładujemy listę zawodników i zwracamy widok
            ViewData["AthleteID"] = new SelectList(_context.Athletes, "ID", "FullName", fee.AthleteID);
            return View(fee);
        }

        // GET: Fees/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            // Dołączamy dane zawodnika, aby wyświetlić jego imię i nazwisko
            var fee = await _context.Fees.Include(f => f.Athlete).FirstOrDefaultAsync(f => f.ID == id);

            if (fee == null)
            {
                return NotFound();
            }
            return View(fee);
        }

        // POST: Fees/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("ID,Status,DateOfPayment,Amount")] Fee formData)
        {
            if (id != formData.ID)
            {
                return NotFound();
            }

            var feeToUpdate = await _context.Fees.FindAsync(id);

            if (feeToUpdate == null)
            {
                return NotFound("Nie znaleziono składki do zaktualizowania.");
            }

            if (await TryUpdateModelAsync<Fee>(
                feeToUpdate,
                "", 
                f => f.Status, f => f.DateOfPayment, f => f.Amount))
            {
                try
                {
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!FeeExists(feeToUpdate.ID))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index), new { monthFilter = feeToUpdate.Month.ToString("yyyy-MM") });
            }

            feeToUpdate.Athlete = await _context.Athletes.FindAsync(feeToUpdate.AthleteID);
            return View(feeToUpdate);
        }

        private bool FeeExists(int id)
        {
            return _context.Fees.Any(e => e.ID == id);
        }
    }
}