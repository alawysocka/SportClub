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

namespace SportClub.Controllers
{
    [Authorize(Roles = "Manager")]
    public class MedicalConsentsController : Controller
    {
        private readonly SportClubContext _context;

        public MedicalConsentsController(SportClubContext context)
        {
            _context = context;
        }

        // GET: MedicalConsents
        public async Task<IActionResult> Index()
        {
            var sportClubContext = _context.MedicalConsents.Include(m => m.Athlete);
            return View(await sportClubContext.ToListAsync());
        }

        // GET: MedicalConsents/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var medicalConsent = await _context.MedicalConsents
                .Include(m => m.Athlete)
                .FirstOrDefaultAsync(m => m.ID == id);
            if (medicalConsent == null)
            {
                return NotFound();
            }

            return View(medicalConsent);
        }

        // GET: MedicalConsents/Create
        public IActionResult Create()
        {
            ViewData["AthleteID"] = new SelectList(_context.Athletes, "ID", "Email");
            return View();
        }

        // POST: MedicalConsents/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("ID,ValidityDate,EntryDate,Scan,AthleteID")] MedicalConsent medicalConsent)
        {
            if (ModelState.IsValid)
            {
                _context.Add(medicalConsent);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["AthleteID"] = new SelectList(_context.Athletes, "ID", "Email", medicalConsent.AthleteID);
            return View(medicalConsent);
        }

        // GET: MedicalConsents/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var medicalConsent = await _context.MedicalConsents.FindAsync(id);
            if (medicalConsent == null)
            {
                return NotFound();
            }
            ViewData["AthleteID"] = new SelectList(_context.Athletes, "ID", "Email", medicalConsent.AthleteID);
            return View(medicalConsent);
        }

        // POST: MedicalConsents/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("ID,ValidityDate,EntryDate,Scan,AthleteID")] MedicalConsent medicalConsent)
        {
            if (id != medicalConsent.ID)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(medicalConsent);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!MedicalConsentExists(medicalConsent.ID))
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
            ViewData["AthleteID"] = new SelectList(_context.Athletes, "ID", "Email", medicalConsent.AthleteID);
            return View(medicalConsent);
        }

        // GET: MedicalConsents/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var medicalConsent = await _context.MedicalConsents
                .Include(m => m.Athlete)
                .FirstOrDefaultAsync(m => m.ID == id);
            if (medicalConsent == null)
            {
                return NotFound();
            }

            return View(medicalConsent);
        }

        // POST: MedicalConsents/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var medicalConsent = await _context.MedicalConsents.FindAsync(id);
            if (medicalConsent != null)
            {
                _context.MedicalConsents.Remove(medicalConsent);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool MedicalConsentExists(int id)
        {
            return _context.MedicalConsents.Any(e => e.ID == id);
        }
    }
}
