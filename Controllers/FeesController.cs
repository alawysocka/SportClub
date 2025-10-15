using System;
using System.Collections.Generic;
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
            ViewData["CurrentMonthFilter"] = monthFilter;
            ViewData["CurrentNameFilter"] = searchString;

            var fees = from f in _context.Fees.Include(f => f.Athlete)
                       select f;

            if (!String.IsNullOrEmpty(monthFilter))
            {
                if (DateTime.TryParse(monthFilter, out var selectedMonth))
                {
                    fees = fees.Where(f => f.Month.Year == selectedMonth.Year && f.Month.Month == selectedMonth.Month);
                }
            }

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

        // GET: Fees/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var fee = await _context.Fees
                .Include(f => f.Athlete)
                .FirstOrDefaultAsync(m => m.ID == id);
            if (fee == null)
            {
                return NotFound();
            }

            return View(fee);
        }

        // GET: Fees/Create
        public IActionResult Create()
        {
            ViewData["AthleteID"] = new SelectList(_context.Athletes, "ID", "Email");
            return View();
        }

        // POST: Fees/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("ID,Month,Status,DateOfPayment,Amount,AthleteID")] Fee fee)
        {
            if (ModelState.IsValid)
            {
                _context.Add(fee);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["AthleteID"] = new SelectList(_context.Athletes, "ID", "Email", fee.AthleteID);
            return View(fee);
        }

        // GET: Fees/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var fee = await _context.Fees.FindAsync(id);
            if (fee == null)
            {
                return NotFound();
            }
            ViewData["AthleteID"] = new SelectList(_context.Athletes, "ID", "Email", fee.AthleteID);
            return View(fee);
        }

        // POST: Fees/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("ID,Month,Status,DateOfPayment,Amount,AthleteID")] Fee fee)
        {
            if (id != fee.ID)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(fee);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!FeeExists(fee.ID))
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
            ViewData["AthleteID"] = new SelectList(_context.Athletes, "ID", "Email", fee.AthleteID);
            return View(fee);
        }

        // GET: Fees/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var fee = await _context.Fees
                .Include(f => f.Athlete)
                .FirstOrDefaultAsync(m => m.ID == id);
            if (fee == null)
            {
                return NotFound();
            }

            return View(fee);
        }

        // POST: Fees/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var fee = await _context.Fees.FindAsync(id);
            if (fee != null)
            {
                _context.Fees.Remove(fee);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool FeeExists(int id)
        {
            return _context.Fees.Any(e => e.ID == id);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> GenerateFees(string monthToGenerate)
        {
            if (!DateTime.TryParse(monthToGenerate, out var month))
            {
                return RedirectToAction(nameof(Index));
            }

            var firstDayOfMonth = new DateTime(month.Year, month.Month, 1);

            // 1. Pobierz tylko tych zawodników, którzy mają przypisaną kwotę składki (nie są zwolnieni)
            var athletesToCharge = await _context.Athletes
                .Where(a => a.FeeAmount.HasValue && a.FeeAmount > 0)
                .ToListAsync();

            // 2. Sprawdź, którzy z nich już mają składkę w tym miesiącu
            var athleteIdsWithFee = await _context.Fees
                .Where(f => f.Month == firstDayOfMonth)
                .Select(f => f.AthleteID)
                .ToListAsync(); // <-- Najpierw asynchronicznie pobierz listę ID

            // A następnie synchronicznie stwórz z niej HashSet
            var athletesWithFee = athleteIdsWithFee.ToHashSet();

            foreach (var athlete in athletesToCharge)
            {
                // Generuj tylko jeśli zawodnik nie ma jeszcze składki i ma przypisaną kwotę
                if (!athletesWithFee.Contains(athlete.ID))
                {
                    var newFee = new Fee
                    {
                        AthleteID = athlete.ID,
                        Month = firstDayOfMonth,
                        Status = false, // Zawsze "nieopłacona" na starcie
                        Amount = athlete.FeeAmount.Value, // 3. Użyj indywidualnej kwoty składki zawodnika
                        DateOfPayment = null
                    };
                    _context.Fees.Add(newFee);
                }
            }

            await _context.SaveChangesAsync();

            return RedirectToAction("Index", new { monthFilter = month.ToString("yyyy-MM") });
        }

    }
}
